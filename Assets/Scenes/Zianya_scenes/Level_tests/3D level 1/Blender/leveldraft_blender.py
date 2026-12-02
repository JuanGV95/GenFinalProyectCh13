"""Level Draft -> Blender (4.0 or newer).

Use: open the Scripting workspace, Open this file, press Run Script (or: blender -P leveldraft_blender.py).
The script imports ../level.glb and turns the level's tree into collections, the same tree as the Layers panel
in Level Draft:

    <level>
      Ground floor
        West wing          (your group; nested groups become nested collections)
        Walls / Rooms / Objects / Gameplay / Doors and Windows   (things that are not in a group)

Every object keeps its Level Draft info in Object Properties > Custom Properties
(ld_kind, ld_id, ld_type, ld_shape, ld_label, ld_group, ld_collide, ld_link). Group collections carry ld_id too.
1 unit = 1 m.
"""
import math
import os

import bmesh
import bpy

HERE = os.path.dirname(os.path.abspath(bpy.context.space_data.text.filepath)) if getattr(bpy.context, "space_data", None) and getattr(bpy.context.space_data, "text", None) and bpy.context.space_data.text.filepath else os.path.dirname(os.path.abspath(__file__))
GLB = os.path.normpath(os.path.join(HERE, "..", "level.glb"))
ITEM_KINDS = {"wall", "room", "object"}


def new_collection(name, parent):
    """Collection names are global in Blender: on a clash use "<parent> / <name>" instead of name.001."""
    nm = name if name not in bpy.data.collections else f"{parent.name} / {name}"
    c = bpy.data.collections.new(nm)
    parent.children.link(c)
    return c


def move_to(obj, coll):
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    coll.objects.link(obj)
    for ch in obj.children:
        move_to(ch, coll)


def run():
    if not os.path.exists(GLB):
        raise FileNotFoundError(f"level.glb not found next to this script's folder: {GLB}")
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=GLB)
    new = [o for o in bpy.data.objects if o not in before]
    roots = [o for o in new if o.parent is None]
    scene_coll = bpy.context.scene.collection
    structural = []  # seviye, kat, klasör ve grup boşlukları: koleksiyona dönüşür, sonra silinir

    def walk(node, coll):
        """node: an empty from the glTF tree (level, floor, folder or group)."""
        # Level Draft'taki sıra (odalar bağlantı sırasıyla); Blender çocukları kendi sırasıyla verir
        for ch in sorted(node.children, key=lambda o: (o.get("ld_order", 1e9), o.name)):
            kind = ch.get("ld_kind", "")
            if kind in ITEM_KINDS or kind == "merged" or ch.type != "EMPTY":
                if ch.type == "MESH" and ch.get("ld_mesh") and ch.data.users and ch.data.name.startswith("Mesh"):
                    ch.data.name = ch["ld_mesh"]  # paylaşılan model verisine okunur ad ("Barrel 0.8x0.8x1.1")
                mw = ch.matrix_world.copy()
                ch.parent = None
                ch.matrix_world = mw
                move_to(ch, coll)
            else:
                structural.append(ch)
                sub = new_collection(ch.name, coll)
                if kind == "group":
                    sub["ld_kind"] = "group"
                    sub["ld_id"] = ch.get("ld_id", "")
                walk(ch, sub)

    # glTF keeps every face's corners separate (that is how it stores hard edges), so in Blender each face of a box
    # was its own piece. Weld them back (once per shared mesh) and let the angle decide which edges stay sharp.
    for me in {o.data for o in new if o.type == "MESH"}:
        bm = bmesh.new()
        bm.from_mesh(me)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bm.to_mesh(me)
        bm.free()
        for p in me.polygons:
            p.use_smooth = True
        if hasattr(me, "set_sharp_from_angle"):  # Blender 4.1+
            me.set_sharp_from_angle(angle=math.radians(30))
        elif hasattr(me, "use_auto_smooth"):  # Blender 4.0
            me.use_auto_smooth = True
            me.auto_smooth_angle = math.radians(30)

    made = 0
    for r in roots:
        structural.append(r)
        level = new_collection(r.name, scene_coll)
        walk(r, level)
        made += 1
    # yapı düğümleri artık koleksiyon: içleri boşaldı, silinir (en içten dışa)
    for o in reversed(structural):
        bpy.data.objects.remove(o, do_unlink=True)
    print(f"[Level Draft] imported {GLB} into {made} collection tree(s)")


run()
