#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace LevelDraft
{
    /// <summary>
    /// Level Draft level.json -> Unity scene. No extra packages.
    /// Menu: Tools > Level Draft > Import or Update level.json...   (safe update, keeps your work)
    ///       Tools > Level Draft > Re-import from Scratch...         (deletes the level object and builds it again)
    ///
    /// Prefabs: objects with the same type, size, color and settings share ONE prefab
    ///   (Assets/LevelDraft/Prefabs/&lt;Type&gt;/&lt;Type&gt; WxDxH.prefab). Walls share one unit-cube prefab per material.
    ///   Existing prefab files are never overwritten: edit a prefab (model, material, components) and it stays.
    /// Update: the level is found again by its Level Draft id. Positions, the hierarchy and names follow Level Draft;
    ///   components you added, objects you added under the level, and prefab edits are kept. A material you recolored
    ///   in Unity keeps your color. Items deleted in Level Draft are moved (disabled) to "_Removed in Level Draft".
    /// Groups marked "Export to Unity as one prefab" become a prefab file regenerated on each import.
    /// Axes: Level Draft x right, y DOWN (top view) -> Unity x = x, z = -y; 1 m = 1 unit; r (degrees, clockwise) = Y rotation.
    /// </summary>
    public static class LevelDraftImporter
    {
        [Serializable] class FloorD { public string id; public string name; public string path; public float elev; public float height; }
        [Serializable] class GroupD { public string id; public string name; public string path; public string floor; public string parent; public bool prefab; public string component; public string componentName; public float[] pose; }
        [Serializable] class TypeD { public string id; public string name; public string color; public string style; public bool collide; }
        [Serializable] class PieceD { public float x; public float y; public float len; public float @base; public float top; }
        [Serializable] class WallD { public string id; public string name; public string path; public string group; public string color; public string material; public string prefab; public string floor; public float elev; public float r; public float thickness; public PieceD[] pieces; }
        [Serializable] class RoomD { public string id; public string name; public string path; public string group; public string material; public string role; public string roleTag; public float height; public string floor; public float elev; public string label; public string color; public float[] pts; public int[] tris; }
        [Serializable] class ObjD
        {
            public string id; public string name; public string path; public string prefab; public string type; public string typeName; public string shape; public string label; public string floor;
            public float elev; public float x; public float y; public float w; public float d; public float h; public float r; public string color; public string material; public string role; public string roleTag;
            public bool collide; public string group; public string wall; public float sill; public PartD[] parts; public string link;
        }
        [Serializable] class PartD { public string material; public string k; public float x; public float y; public float z; public float w; public float d; public float h; public float r; public string axis; public string color; public bool walk; }
        [Serializable] class DocD { public string format; public string name; public string levelId; public string[] folders; public string wallColor; public FloorD[] floors; public GroupD[] groups; public TypeD[] types; public WallD[] walls; public RoomD[] rooms; public ObjD[] objects; }

        const string Dir = "Assets/LevelDraft";
        const string Removed = "_Removed in Level Draft";
        const StaticEditorFlags Solid = StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic;
        static readonly HashSet<string> NotStatic = new HashSet<string> { "door", "window", "spawn", "marker", "pickup", "text" };

        [MenuItem("Tools/Level Draft/Import or Update level.json...")]
        static void Pick() => PickAnd(false);

        [MenuItem("Tools/Level Draft/Re-import from Scratch...")]
        static void PickReset() => PickAnd(true);

        static void PickAnd(bool reset)
        {
            var start = Directory.Exists(Dir) ? Dir : Application.dataPath;
            var p = EditorUtility.OpenFilePanel("Level Draft level.json", start, "json");
            if (string.IsNullOrEmpty(p)) return;
            if (reset && !EditorUtility.DisplayDialog("Level Draft", "Delete this level's object in the scene and build it again?\nYour changes inside it are lost (prefab and material files are kept).", "Re-import", "Cancel")) return;
            Import(p, reset);
        }

        public static GameObject Import(string path, bool reset = false)
        {
            var doc = JsonUtility.FromJson<DocD>(File.ReadAllText(path));
            if (doc == null || doc.format != "leveldraft-export") throw new Exception("Not a Level Draft export (level.json).");
            var levelName = string.IsNullOrEmpty(doc.name) ? "Level" : doc.name;
            var levelKey = string.IsNullOrEmpty(doc.levelId) ? levelName : doc.levelId;
            Mats.Clear();

            // ───── seviye kökü: aynı Level Draft seviyesi sahnede varsa güncellenir
            GameObject root = null;
            foreach (var c in Resources.FindObjectsOfTypeAll<LevelDraftObject>())
                if (c.shape == "level" && c.id == levelKey && !EditorUtility.IsPersistent(c)) { root = c.gameObject; break; }
            if (root != null && reset) { Undo.DestroyObjectImmediate(root); root = null; }
            bool update = root != null;
            if (update) Undo.RegisterFullObjectHierarchyUndo(root, "Level Draft update");
            else
            {
                root = new GameObject(levelName);
                Undo.RegisterCreatedObjectUndo(root, "Level Draft import");
                Tag(root, levelKey, "level", "level", levelName);
            }
            root.name = levelName;

            // grup prefab'ları güncellenirken önce açılır (içleri değişecek), sonunda yeniden kaydedilir
            foreach (var c in root.GetComponentsInChildren<LevelDraftObject>(true))
                if (c.shape == "group" && PrefabUtility.IsOutermostPrefabInstanceRoot(c.gameObject))
                    PrefabUtility.UnpackPrefabInstance(c.gameObject, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

            // önceki sürümün "optimize" aktarımından kalan birleşik parçalar temizlenir (artık her şey prefab'lı ve ayrı)
            foreach (var c in root.GetComponentsInChildren<LevelDraftObject>(true))
                if (c != null && c.shape == "merged") Undo.DestroyObjectImmediate(c.gameObject);

            // bileşen kopyalarının kökleri: öğeler dünya konumuyla kurulacağı için önce sıfıra alınır, sonunda pose'a oturtulur
            if (doc.groups != null)
                foreach (var g in doc.groups)
                    if (!string.IsNullOrEmpty(g.component))
                    {
                        var gn = root.transform.Find(g.path);
                        if (gn != null) { gn.localPosition = Vector3.zero; gn.localRotation = Quaternion.identity; }
                    }

            // önceki aktarımdan gelen öğeler (kimliğe göre)
            var existing = new Dictionary<string, GameObject>();
            foreach (var c in root.GetComponentsInChildren<LevelDraftObject>(true))
                if (c.gameObject != root && c.shape != "group" && !string.IsNullOrEmpty(c.id) && !existing.ContainsKey(c.id)) existing[c.id] = c.gameObject;
            var seen = new HashSet<string>();
            int created = 0, updated = 0, replaced = 0, removed = 0;

            // ───── hiyerarşi: level.json'daki path ("Kat/Grup/Alt grup" ya da "Kat/Walls"); Level Draft'taki Katmanlar paneliyle aynı
            var floorPath = new Dictionary<string, string>();
            if (doc.floors != null) foreach (var f in doc.floors) floorPath[f.id] = string.IsNullOrEmpty(f.path) ? f.name : f.path;
            var groupsByPath = new Dictionary<string, GroupD>();
            if (doc.groups != null) foreach (var g in doc.groups) groupsByPath[g.path] = g;
            var nodes = new Dictionary<string, Transform>();
            Transform PathOf(string key)
            {
                if (nodes.TryGetValue(key, out var t)) return t;
                int i = key.LastIndexOf('/');
                var parent = i < 0 ? root.transform : PathOf(key.Substring(0, i));
                var nm = key.Substring(i + 1);
                Transform found = null;
                for (int k = 0; k < parent.childCount; k++)
                {
                    var ch = parent.GetChild(k);
                    var ld = ch.GetComponent<LevelDraftObject>();
                    if (ch.name == nm && (ld == null || ld.shape == "group")) { found = ch; break; }
                }
                if (found == null)
                {
                    var go = new GameObject(nm);
                    Undo.RegisterCreatedObjectUndo(go, "Level Draft import");
                    go.transform.SetParent(parent, false);
                    found = go.transform;
                }
                if (groupsByPath.TryGetValue(key, out var gd))
                {
                    var ld = Get<LevelDraftObject>(found.gameObject);
                    ld.id = gd.id; ld.type = "group"; ld.shape = "group"; ld.label = gd.name;
                }
                nodes[key] = found;
                return found;
            }
            string Where(string p, string floor) => !string.IsNullOrEmpty(p) ? p : (floorPath.TryGetValue(floor ?? "", out var fp) ? fp : "Level");
            if (doc.floors != null) foreach (var f in doc.floors) PathOf(floorPath[f.id]);
            // katlar ve odalar Level Draft'taki bağlantı sırasıyla (Oda 1 > Koridor > Oda 2); güncellemede de sıra yenilenir
            if (doc.folders != null)
            {
                var rank = new Dictionary<Transform, int>();
                foreach (var fp in doc.folders)
                {
                    var t = PathOf(fp); var par = t.parent;
                    rank.TryGetValue(par, out var i); t.SetSiblingIndex(i); rank[par] = i + 1;
                }
            }
            if (doc.groups != null) { var gs = new List<GroupD>(doc.groups); gs.Sort((a, b) => string.CompareOrdinal(a.path, b.path)); foreach (var g in gs) PathOf(g.path); }

            var wallMat = Mat("Walls", doc.wallColor, 1f);
            Material MatFor(string material, string prefix, string hex) =>
                !string.IsNullOrEmpty(material) ? Mat("Palette_" + SafeName(material), hex, 1f)
                : string.IsNullOrEmpty(hex) || hex == doc.wallColor && prefix == "Wall_" ? wallMat : Mat(prefix + hex.TrimStart('#'), hex, 1f);

            // ───── duvarlar: kapı/pencere boşlukları parçalara bölünmüş gelir. Bütün duvarlar TEK prefab'ın (Walls/Wall: birim küp) örneği;
            //       varsayılan renkten farklı duvarın yalnız malzemesi örnekte değişir (prefab'ın kendi malzemesi korunur)
            foreach (var w in doc.walls)
            {
                seen.Add(w.id);
                if (existing.TryGetValue(w.id, out var old)) { Undo.DestroyObjectImmediate(old); updated++; } else created++;
                var wparent = PathOf(Where(w.path, w.floor));
                var cube = WallPrefab("Walls/Wall", wallMat);
                bool custom = !string.IsNullOrEmpty(w.material) || (!string.IsNullOrEmpty(w.color) && !string.Equals(w.color, doc.wallColor, StringComparison.OrdinalIgnoreCase));
                var wm = custom ? MatFor(w.material, "Wall_", w.color) : null;
                GameObject wg = null;
                if (w.pieces.Length != 1) { wg = new GameObject(w.name); Undo.RegisterCreatedObjectUndo(wg, "Level Draft import"); wg.transform.SetParent(wparent, false); }
                for (int pi = 0; pi < w.pieces.Length; pi++)
                {
                    var p = w.pieces[pi];
                    var c = (GameObject)PrefabUtility.InstantiatePrefab(cube, wg == null ? wparent : wg.transform);
                    Undo.RegisterCreatedObjectUndo(c, "Level Draft import");
                    c.name = wg == null ? w.name : "Piece " + (pi + 1);
                    if (wg == null) wg = c;
                    c.transform.localPosition = new Vector3(p.x, w.elev + (p.@base + p.top) / 2, -p.y);
                    c.transform.localRotation = Quaternion.Euler(0, w.r, 0);
                    c.transform.localScale = new Vector3(p.len, p.top - p.@base, w.thickness);
                    if (wm != null) { var rend = c.GetComponent<Renderer>(); rend.sharedMaterial = wm; PrefabUtility.RecordPrefabInstancePropertyModifications(rend); }
                }
                if (wg == null) { wg = new GameObject(w.name); wg.transform.SetParent(wparent, false); }
                Tag(wg, w.id, "wall", "wall", "");
            }

            // ───── odalar: çokgen zemin (yukarı bakan ağ + çarpışma). Ağ dosyası kimliğe göre: yeniden aktarımda üzerine yazılır
            foreach (var r in doc.rooms)
            {
                seen.Add(r.id);
                GameObject g;
                if (existing.TryGetValue(r.id, out var old)) { g = old; g.SetActive(true); updated++; }
                else { g = new GameObject(r.name); Undo.RegisterCreatedObjectUndo(g, "Level Draft import"); created++; }
                g.name = r.name;
                g.transform.SetParent(PathOf(Where(r.path, r.floor)), false);
                g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity; g.transform.localScale = Vector3.one;
                var v = new Vector3[r.pts.Length / 2];
                for (int i = 0; i < v.Length; i++) v[i] = new Vector3(r.pts[i * 2], r.elev, -r.pts[i * 2 + 1]);
                var idx = new List<int>(r.tris);
                for (int i = 0; i + 2 < idx.Count; i += 3)
                {
                    var n = Vector3.Cross(v[idx[i + 1]] - v[idx[i]], v[idx[i + 2]] - v[idx[i]]);
                    if (n.y < 0) { var t = idx[i + 1]; idx[i + 1] = idx[i + 2]; idx[i + 2] = t; }
                }
                var mesh = RoomMesh(levelKey, r.id, r.name);
                mesh.Clear(); mesh.SetVertices(v); mesh.SetTriangles(idx, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
                EditorUtility.SetDirty(mesh);
                (Get<MeshFilter>(g)).sharedMesh = mesh;
                var mr = Get<MeshRenderer>(g);
                if (Ours(mr.sharedMaterial)) mr.sharedMaterial = MatFor(r.material, "Room_", r.color); // kendi malzemenizi taktıysanız kalır
                var mc = Get<MeshCollider>(g);
                mc.sharedMesh = null; mc.sharedMesh = mesh;
                GameObjectUtility.SetStaticEditorFlags(g, Solid);
                Tag(g, r.id, "room", "room", r.label);
                var rld = g.GetComponent<LevelDraftObject>(); rld.role = r.role; rld.roleTag = r.roleTag;
                RoleTag(g, r.role);
                // rollü zemin = oda büyüklüğünde tetik hacmi (oyuncu girince OnTriggerEnter)
                var vol = g.transform.Find("Trigger Volume");
                if (!string.IsNullOrEmpty(r.role))
                {
                    if (vol == null) { vol = new GameObject("Trigger Volume").transform; vol.SetParent(g.transform, false); }
                    var bc = Get<BoxCollider>(vol.gameObject);
                    var b = mesh.bounds; float hh = r.height > 0 ? r.height : 3f;
                    bc.isTrigger = true; bc.center = new Vector3(b.center.x, r.elev + hh / 2, b.center.z); bc.size = new Vector3(b.size.x, hh, b.size.z);
                }
                else if (vol != null) Undo.DestroyObjectImmediate(vol.gameObject);
            }

            // ───── nesneler: prefab örnekleri
            foreach (var o in doc.objects)
            {
                seen.Add(o.id);
                var asset = ObjectPrefab(o, MatFor);
                var parent = PathOf(Where(o.path, o.floor));
                GameObject go = null;
                if (existing.TryGetValue(o.id, out var old))
                {
                    if (PrefabUtility.GetCorrespondingObjectFromSource(old) == asset) { go = old; updated++; }
                    else { Undo.DestroyObjectImmediate(old); replaced++; } // tür/boyut/renk değişti: yeni prefab'ın örneği
                }
                else created++;
                if (go == null)
                {
                    go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
                    Undo.RegisterCreatedObjectUndo(go, "Level Draft import");
                }
                go.SetActive(true);
                go.name = o.name;
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(o.x, o.elev, -o.y);
                go.transform.localRotation = Quaternion.Euler(0, o.r, 0);
                var ld = Get<LevelDraftObject>(go);
                ld.id = o.id; ld.type = o.type; ld.shape = o.shape; ld.label = o.label; ld.link = o.link; ld.role = o.role; ld.roleTag = o.roleTag;
                PrefabUtility.RecordPrefabInstancePropertyModifications(ld);
                RoleTag(go, o.role);
                // tetikleyici ve toplanabilir: çarpışma yerine tetik (prefab'daki ayar esas, rol üstüne ekler)
                bool trig = o.role == "trigger" || o.role == "collect";
                foreach (var col in go.GetComponentsInChildren<Collider>(true))
                {
                    var src = PrefabUtility.GetCorrespondingObjectFromSource(col);
                    bool want = (src != null && src.isTrigger) || trig;
                    if (want && col is MeshCollider mcol && !mcol.convex) mcol.convex = true; // içbükey ağ tetik olamaz
                    if (col.isTrigger != want) { col.isTrigger = want; PrefabUtility.RecordPrefabInstancePropertyModifications(col); }
                }
            }

            // ───── eski düzenden boş kalan klasörler (Walls, Objects..., önceki sürümün Merged'i) silinir; sizin nesnelerinize dokunulmaz
            var stale = new HashSet<string> { "Walls", "Rooms", "Objects", "Gameplay", "Doors and Windows", "Outside Rooms", "Merged" };
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t != null && t != root.transform && stale.Contains(t.name) && t.childCount == 0 && t.GetComponents<Component>().Length == 1) Undo.DestroyObjectImmediate(t.gameObject);

            // ───── Level Draft'ta silinenler: yok edilmez, kapalı olarak ayrı klasöre
            foreach (var kv in existing)
            {
                if (seen.Contains(kv.Key) || kv.Value == null) continue;
                var bin = PathOf(Removed);
                if (kv.Value.transform.parent == bin) continue;
                kv.Value.transform.SetParent(bin, true);
                kv.Value.SetActive(false);
                removed++;
            }

            // ───── bileşenler: her bileşen tek prefab (Prefabs/Components/<ad>.prefab), bütün kopyaları onun örneği.
            //       Kopyanın kökü kendi konum/dönüşüne oturur; içindekilerin yerel konumu her kopyada aynıdır.
            if (doc.groups != null)
            {
                var firstOf = new Dictionary<string, GameObject>();
                foreach (var g in doc.groups)
                {
                    if (string.IsNullOrEmpty(g.component) || g.pose == null || g.pose.Length < 3) continue;
                    var node = PathOf(g.path);
                    // kökü pose'a taşı, çocuklar dünyada yerinde kalsın
                    var kids = new List<KeyValuePair<Transform, Matrix4x4>>();
                    for (int i = 0; i < node.childCount; i++) { var ch = node.GetChild(i); kids.Add(new KeyValuePair<Transform, Matrix4x4>(ch, ch.localToWorldMatrix)); }
                    node.localPosition = new Vector3(g.pose[0], 0, -g.pose[1]);
                    node.localRotation = Quaternion.Euler(0, g.pose[2], 0);
                    foreach (var kv in kids) { kv.Key.SetPositionAndRotation(kv.Value.GetColumn(3), kv.Value.rotation); }
                    if (!firstOf.TryGetValue(g.component, out var first))
                    {
                        EnsureDir("Prefabs/Components");
                        var cp = Dir + "/Prefabs/Components/" + SafeName(g.componentName) + ".prefab";
                        PrefabUtility.SaveAsPrefabAssetAndConnect(node.gameObject, cp, InteractionMode.AutomatedAction);
                        firstOf[g.component] = node.gameObject;
                    }
                    else
                    {
#if UNITY_2022_2_OR_NEWER
                        var asset = PrefabUtility.GetCorrespondingObjectFromSource(first);
                        var settings = new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByName, recordPropertyOverridesOfMatches = true, changeRootNameToAssetName = false };
                        PrefabUtility.ConvertToPrefabInstance(node.gameObject, asset, settings, InteractionMode.AutomatedAction);
#endif
                    }
                }
            }

            // ───── "tek prefab" işaretli gruplar: Level Draft'taki haline göre yeniden kaydedilir
            if (doc.groups != null)
                foreach (var g in doc.groups)
                {
                    if (!g.prefab || !string.IsNullOrEmpty(g.component)) continue;
                    EnsureDir("Prefabs/Groups/" + SafeName(levelName));
                    var gp = Dir + "/Prefabs/Groups/" + SafeName(levelName) + "/" + SafeName(g.name) + ".prefab";
                    PrefabUtility.SaveAsPrefabAssetAndConnect(PathOf(g.path).gameObject, gp, InteractionMode.AutomatedAction);
                }

            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;
            Debug.Log("[Level Draft] '" + levelName + "' " + (update ? "updated" : "imported") + ": " + created + " new, " + updated + " updated, " + replaced + " replaced, " + removed + " moved to '" + Removed + "'");
            return root;
        }

        // ───────── prefab'lar (dosya varsa dokunulmaz: sizin düzenlemeniz kalır)

        static GameObject WallPrefab(string name, Material m)
        {
            var path = PrefabPath(name);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset) return asset;
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = Path.GetFileNameWithoutExtension(path);
            c.GetComponent<Renderer>().sharedMaterial = m;
            GameObjectUtility.SetStaticEditorFlags(c, Solid);
            asset = PrefabUtility.SaveAsPrefabAsset(c, path);
            UnityEngine.Object.DestroyImmediate(c);
            return asset;
        }

        static GameObject ObjectPrefab(ObjD o, Func<string, string, string, Material> matFor)
        {
            var path = PrefabPath(string.IsNullOrEmpty(o.prefab) ? (o.typeName + "/" + o.typeName + " " + o.id) : o.prefab);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset) return asset;
            var root = BuildObject(o, matFor);
            root.name = Path.GetFileNameWithoutExtension(path);
            asset = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return asset;
        }

        static string PrefabPath(string name)
        {
            var parts = name.Split('/');
            var folder = "Prefabs";
            for (int i = 0; i < parts.Length - 1; i++) folder += "/" + SafeName(parts[i]);
            EnsureDir(folder);
            return Dir + "/" + folder + "/" + SafeName(parts[parts.Length - 1]) + ".prefab";
        }

        /// <summary>Nesnenin modeli, kök tabanın ortasında (0,0,0): prefab içeriği.</summary>
        static GameObject BuildObject(ObjD o, Func<string, string, string, Material> matFor)
        {
            var root = new GameObject(o.typeName);
            var m = matFor(o.material, "Obj_", o.color);
            float h = o.h > 0 ? o.h : 1f;
            if (o.parts != null && o.parts.Length > 0) Model(o, root.transform, matFor);
            else switch (o.shape)
            {
                case "stairs":
                    int n = Mathf.Max(2, Mathf.RoundToInt(o.w / 0.4f));
                    for (int i = 0; i < n; i++)
                    {
                        float sh = h * (i + 1) / n;
                        Child(PrimitiveType.Cube, root, "Step " + (i + 1), new Vector3(-o.w / 2 + (i + 0.5f) * o.w / n, sh / 2, 0), new Vector3(o.w / n, sh, o.d), m);
                    }
                    break;
                case "ramp":
                    var wedge = Wedge();
                    var rg = new GameObject("Ramp");
                    rg.transform.SetParent(root.transform, false);
                    rg.transform.localScale = new Vector3(o.w, h, o.d);
                    rg.AddComponent<MeshFilter>().sharedMesh = wedge;
                    rg.AddComponent<MeshRenderer>().sharedMaterial = m;
                    rg.AddComponent<MeshCollider>().sharedMesh = wedge;
                    break;
                case "round":
                    Child(PrimitiveType.Cylinder, root, "Body", new Vector3(0, h / 2, 0), new Vector3(o.w, h / 2, o.d), m);
                    break;
                case "door":
                    { float dh = o.h > 0 ? o.h : 2.2f; Child(PrimitiveType.Cube, root, "Door", new Vector3(0, dh / 2, 0), new Vector3(o.w, dh, 0.2f), Mat("Door", o.color, 0.45f)).GetComponent<Collider>().isTrigger = true; }
                    break;
                case "window":
                    { float wh = o.h > 0 ? o.h : 1.2f; Child(PrimitiveType.Cube, root, "Glass", new Vector3(0, o.sill + wh / 2, 0), new Vector3(o.w, wh, 0.05f), Mat("Glass", "#7fc4ff", 0.35f)); }
                    break;
                case "spawn":
                    var cap = Child(PrimitiveType.Capsule, root, "Gizmo", new Vector3(0, 0.9f, 0), new Vector3(0.7f, 0.9f, 0.7f), m);
                    UnityEngine.Object.DestroyImmediate(cap.GetComponent<Collider>());
                    root.tag = "Respawn";
                    break;
                case "marker":
                    Child(PrimitiveType.Sphere, root, "Marker", new Vector3(0, 1.2f, 0), new Vector3(0.6f, 0.6f, 0.6f), m);
                    break;
                case "pickup":
                    { float ph = Mathf.Max(0.3f, o.h); Child(PrimitiveType.Cube, root, "Pickup", new Vector3(0, ph / 2, 0), new Vector3(Mathf.Min(o.w, 0.8f), ph, Mathf.Min(o.d, 0.8f)), m).GetComponent<Collider>().isTrigger = true; }
                    break;
                case "text":
                    var tg = new GameObject("Text");
                    tg.transform.SetParent(root.transform, false);
                    tg.transform.localPosition = new Vector3(0, 0.05f, 0);
                    tg.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    var tm = tg.AddComponent<TextMesh>();
                    tm.text = o.label; tm.characterSize = 0.25f; tm.anchor = TextAnchor.MiddleCenter;
                    break;
                default:
                    { float bh = o.h > 0 ? o.h : 0.05f; Child(PrimitiveType.Cube, root, "Body", new Vector3(0, bh / 2, 0), new Vector3(o.w, bh, o.d), m); }
                    break;
            }
            if (!o.collide)
                foreach (var col in root.GetComponentsInChildren<Collider>())
                    if (!col.isTrigger) UnityEngine.Object.DestroyImmediate(col);
            if (o.collide && !NotStatic.Contains(o.shape))
                foreach (var t in root.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, Solid);
            var ld = root.AddComponent<LevelDraftObject>();
            ld.type = o.type; ld.shape = o.shape;
            return root;
        }

        // gerçek görünümlü model: her parça bir Unity primitifi (koni/üçgen kutuyla yaklaşık)
        static void Model(ObjD o, Transform parent, Func<string, string, string, Material> matFor)
        {
            for (int i = 0; i < o.parts.Length; i++)
            {
                var p = o.parts[i];
                PrimitiveType t = p.k == "sph" ? PrimitiveType.Sphere : (p.k == "cyl" || p.k == "cone") ? PrimitiveType.Cylinder : PrimitiveType.Cube;
                var g = GameObject.CreatePrimitive(t);
                g.name = (p.walk ? "Step " : "Part ") + (i + 1);
                g.transform.SetParent(parent, false);
                g.transform.localPosition = new Vector3(p.x, p.z + p.h / 2, -p.y);
                var rot = Quaternion.Euler(0, p.r, 0);
                if (p.axis == "x") { rot *= Quaternion.Euler(0, 0, 90); g.transform.localScale = new Vector3(p.h, p.w / 2, p.h); }
                else if (p.axis == "y") { rot *= Quaternion.Euler(90, 0, 0); g.transform.localScale = new Vector3(p.h, p.d / 2, p.h); }
                else if (t == PrimitiveType.Cylinder) g.transform.localScale = p.k == "cone" ? new Vector3(p.w * 0.6f, p.h / 2, p.d * 0.6f) : new Vector3(p.w, p.h / 2, p.d);
                else g.transform.localScale = new Vector3(p.w, p.h, p.d);
                g.transform.localRotation = rot;
                g.GetComponent<Renderer>().sharedMaterial = matFor(p.material, "Obj_", p.color);
            }
        }

        static GameObject Child(PrimitiveType t, GameObject parent, string name, Vector3 pos, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t);
            g.name = name;
            g.transform.SetParent(parent.transform, false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        /// <summary>Bileşeni getir ya da ekle (editörde GetComponent "sahte null" döndürdüğü için ?? kullanılmaz).</summary>
        static T Get<T>(GameObject g) where T : Component => g.TryGetComponent<T>(out var c) ? c : g.AddComponent<T>();

        /// <summary>Başlangıç "Respawn", hedef "Finish" (Unity'nin hazır etiketleri). Kendi etiketinizi verdiyseniz dokunulmaz.</summary>
        static void RoleTag(GameObject g, string role)
        {
            if (g.tag != "Untagged" && g.tag != "Respawn" && g.tag != "Finish") return;
            g.tag = role == "start" ? "Respawn" : role == "goal" ? "Finish" : "Untagged";
        }

        static void Tag(GameObject g, string id, string type, string shape, string label, string link = "")
        {
            var c = Get<LevelDraftObject>(g);
            c.id = id; c.type = type; c.shape = shape; c.label = label; c.link = link;
        }

        // ───────── dosyalar

        static string SafeName(string s)
        {
            foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Trim();
        }

        static void EnsureDir(string sub)
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets", "LevelDraft");
            var cur = Dir;
            foreach (var part in sub.Split('/'))
            {
                if (!AssetDatabase.IsValidFolder(cur + "/" + part)) AssetDatabase.CreateFolder(cur, part);
                cur += "/" + part;
            }
        }

        /// <summary>Bu içe aktarıcının yaptığı malzeme mi (değilse kullanıcınındır: dokunulmaz).</summary>
        static bool Ours(Material m) => m == null || AssetDatabase.GetAssetPath(m).StartsWith(Dir + "/Materials/");

        static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();
        /// <summary>
        /// Malzeme dosyası. Rengi yalnız Unity'de değiştirilmemişse Level Draft'taki renge güncellenir
        /// (son yazılan renk dosyanın içe aktarma ayarında saklanır; şimdiki renk farklıysa sizindir, korunur).
        /// </summary>
        static Material Mat(string key, string hex, float alpha)
        {
            if (Mats.TryGetValue(key, out var cached) && cached) return cached;
            EnsureDir("Materials");
            var path = Dir + "/Materials/" + key + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool fresh = m == null;
            if (fresh)
            {
                var urp = GraphicsSettings.currentRenderPipeline != null;
                var sh = urp ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
                m = new Material(sh ? sh : Shader.Find("Standard"));
                m.enableInstancing = true; // aynı prefab'ın kopyaları ekran kartına tek seferde çizilir
                AssetDatabase.CreateAsset(m, path);
            }
            var imp = AssetImporter.GetAtPath(path);
            var now = "#" + ColorUtility.ToHtmlStringRGB(m.color).ToLowerInvariant();
            var stamp = imp != null ? imp.userData : "";
            if ((fresh || string.IsNullOrEmpty(stamp) || stamp == now) && ColorUtility.TryParseHtmlString(hex, out var col))
            {
                col.a = alpha; m.color = col;
                if (alpha < 1f) Transparent(m);
                EditorUtility.SetDirty(m);
                var mark = "#" + ColorUtility.ToHtmlStringRGB(col).ToLowerInvariant();
                if (imp != null && imp.userData != mark) { imp.userData = mark; imp.SaveAndReimport(); }
            }
            Mats[key] = m;
            return m;
        }

        static void Transparent(Material m)
        {
            if (m.HasProperty("_Surface")) { m.SetFloat("_Surface", 1); m.SetOverrideTag("RenderType", "Transparent"); }     // URP
            if (m.HasProperty("_Mode")) { m.SetFloat("_Mode", 3); m.SetOverrideTag("RenderType", "Transparent"); }           // Standard
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_ALPHABLEND_ON"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        /// <summary>Oda ağı: Meshes/&lt;seviye&gt;/&lt;oda id&gt;.asset (yeniden aktarımda aynı dosya güncellenir, yığılmaz).</summary>
        static Mesh RoomMesh(string level, string id, string name)
        {
            var folder = "Meshes/" + SafeName(level);
            EnsureDir(folder);
            var path = Dir + "/" + folder + "/" + SafeName(id) + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null) { mesh = new Mesh(); AssetDatabase.CreateAsset(mesh, path); }
            mesh.name = name;
            return mesh;
        }

        /// <summary>Birim rampa: x∈[-.5,.5], y∈[0,1], z∈[-.5,.5]; yükseklik +x tarafında (Level Draft'taki gibi).</summary>
        static Mesh Wedge()
        {
            EnsureDir("Meshes");
            var path = Dir + "/Meshes/LevelDraftRamp.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing) return existing;
            Vector3[] p = { new Vector3(-.5f, 0, -.5f), new Vector3(.5f, 0, -.5f), new Vector3(.5f, 1, -.5f), new Vector3(-.5f, 0, .5f), new Vector3(.5f, 0, .5f), new Vector3(.5f, 1, .5f) };
            int[][] faces = { new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 0, 3, 4, 1 }, new[] { 1, 4, 5, 2 }, new[] { 0, 2, 5, 3 } };
            var center = new Vector3(0, 1f / 3f, 0);
            var v = new List<Vector3>(); var nn = new List<Vector3>(); var idx = new List<int>();
            foreach (var f in faces)
            {
                var pts = new List<Vector3>();
                foreach (var i in f) pts.Add(p[i]);
                var fc = Vector3.zero; foreach (var q in pts) fc += q; fc /= pts.Count;
                var nrm = Vector3.Cross(pts[1] - pts[0], pts[2] - pts[0]);
                if (Vector3.Dot(nrm, fc - center) < 0) { pts.Reverse(); nrm = -nrm; }
                nrm.Normalize();
                int b = v.Count;
                foreach (var q in pts) { v.Add(q); nn.Add(nrm); }
                for (int i = 1; i < pts.Count - 1; i++) { idx.Add(b); idx.Add(b + i); idx.Add(b + i + 1); }
            }
            var mesh = new Mesh { name = "LevelDraftRamp" };
            mesh.SetVertices(v); mesh.SetNormals(nn); mesh.SetTriangles(idx, 0);
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
    }
}
#endif
