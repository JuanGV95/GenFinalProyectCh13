LEVEL DRAFT EXPORT: 3D level 1
Made with Level Draft – free online level blockout editor: https://leveldraft.irfancenk.workers.dev

FILES
  level.glb    3D model (glTF 2.0): walls with door/window openings, floors, all objects.
  level.json   Engine-independent data (walls, rooms, objects, spawn points...). Schema below.
  Blender/     Blender script: imports level.glb as collections.
  Unity/       Unity importer (no extra packages needed).
  Godot/       Godot 4 scene builder (copy the leveldraft folder into your project).
  Unreal/      Unreal Engine 5 Python script.

HIERARCHY (same in Unity, Blender and Unreal): room by room
    <level> > <floor> > <room> > items (the room's floor, its walls, everything inside it, your groups inside it)
    Rooms are listed in the order they connect: the room with the player start first (or a room at the end of the
    chain), then the corridor joined to it, then the next room... Things in no room go to <floor>/Outside Rooms.
    A wall between two rooms belongs to the bigger room. A group sits in the room its contents are in.
    A floor with no rooms keeps the simple layout: <floor>/Walls, /Objects, /Gameplay, /Doors and Windows (groups on top).
  Names are readable and unique in the level ("Wall 12", "Barrel (3)", your labels). Hidden layers are not exported.

GAMEPLAY ROLES
  Objects and room floors can have a role in Level Draft (Properties > Gameplay role), plus an optional tag ("boss", "wave 2"):
    start       Unity: tag "Respawn"                     Unreal: PlayerStart
    enemy       Unity: LevelDraftObject.role = "enemy"   Unreal: TargetPoint
    checkpoint  Unity: role = "checkpoint"               Unreal: TargetPoint
    cover       Unity: role = "cover" (AI cover point)   Unreal: TargetPoint
    trigger     Unity: colliders become triggers         Unreal: TriggerBox
    goal        Unity: tag "Finish"                      Unreal: TriggerBox
    collect     Unity: colliders become triggers         Unreal: TriggerBox
  A room floor with a role gets a "Trigger Volume" (a trigger box over the whole room, floor height tall) in Unity, a TriggerBox in Unreal.
  Every Unreal actor gets the tags "role:<role>" and "roletag:<tag>". Blender: custom properties ld_role, ld_role_tag.
  The player-start object type is "start" and pickups are "collect" unless you change them.

PALETTE = MATERIALS
  Colors you saved in the palette (Colors > Palette) export as ONE material each, named after the palette color:
  Unity: Assets/LevelDraft/Materials/Palette_<name>.mat   Blender / glTF: material "<name>".
  Change that one material and every wall, floor and object linked to it changes.

BLENDER (4.0 or newer)
  Every item is ONE mesh object with scale 1 and its real size; its origin sits on the floor at its base.
  Repeated things (same objects, walls of the same size) share mesh data: stored once in the file, arriving in Blender
  as linked duplicates. Each one is still its own object you can move, rotate, scale or delete. Editing the shape of
  one (Edit Mode) changes all of them; to change just one, use Object > Relations > Make Single User.
  Best: Scripting workspace > Open > Blender/leveldraft_blender.py > Run Script.
        The level arrives as collections (<level> > <floor> > groups / Walls / Rooms / Objects ...).
  Or:   File > Import > glTF 2.0 > level.glb (the same tree, as empties instead of collections).
        Then every face of a box is a separate piece (glTF stores hard edges that way); the script welds them.
  Select any object: Object Properties > Custom Properties shows ld_kind, ld_id, ld_type, ld_shape, ld_label,
  ld_group, ld_collide, ld_link. 1 unit = 1 m.

UNITY (2021.3 or newer, Built-in or URP)
  1. Copy the "Unity/Assets/LevelDraft" folder into your project's Assets folder.
  2. Menu: Tools > Level Draft > Import or Update level.json...  and pick Assets/LevelDraft/level.json.
  3. The level appears in the scene with the same tree as the Layers panel: walls (with real openings), room floors, objects.
     PREFABS: objects with the same type, size, color and settings share one prefab
       (Assets/LevelDraft/Prefabs/<Type>/<Type> WxDxH.prefab). ALL walls are copies of ONE prefab: Prefabs/Walls/Wall
       (a 1 m cube). A wall with its own color only swaps its material; the prefab stays shared.
       Edit a prefab once (model, material, scripts) and every copy changes. Prefab files are never overwritten.
     STATIC: walls, floors and solid objects are marked static (batching, GI, occlusion). Player spawn has the "Respawn" tag.
     GROUP PREFABS: a group with "Export to Unity as one prefab" checked becomes Prefabs/Groups/<level>/<group>.prefab.
  4. Changed the level in Level Draft? Export again, replace level.json, run the same menu again. It UPDATES the level:
     positions, names and the tree follow Level Draft; components and objects you added in Unity stay; a material you
     recolored in Unity keeps your color; prefab edits stay. Items deleted in Level Draft are not destroyed: they move
     (disabled) to "_Removed in Level Draft". To start clean: Tools > Level Draft > Re-import from Scratch... Doors and pickups are triggers,
     spawn points are named "<type>_..." with shape "spawn". Every object has a LevelDraftObject component
     (id, type, shape, label) your game code can read. 1 m = 1 unit.

GODOT 4 (4.2 or newer)
  1. Copy the folder Godot/leveldraft into your Godot project (for example res://leveldraft). Godot imports level.glb.
  2. Open leveldraft/leveldraft_build.gd in the Script editor and choose File > Run (Ctrl+Shift+X).
  3. leveldraft/level.tscn is created and opened:
     - level.glb as an editable instance: the same room-by-room tree, readable names, shared meshes.
     - Collisions: walls and floors get a trimesh StaticBody3D, solid objects a convex one.
     - Roles: start / enemy / checkpoint / cover get a Marker3D, trigger / goal / collect an Area3D
       (a floor with a role gets an Area3D over the whole room). Items with a role are in the group "ld_<role>":
       get_tree().get_nodes_in_group("ld_start"), get_nodes_in_group("ld_goal")...
     - Every item keeps its Level Draft info as metadata: node.get_meta("extras")["ld_id"], ["ld_role"], ["ld_type"]...
  Changed the level? Export again, replace level.glb in that folder and run the script again. level.tscn is rebuilt, so
  keep your own nodes (player, lights, scripts) in a scene that instances level.tscn.

UNREAL ENGINE 5
  1. Enable Edit > Plugins > "Python Editor Script Plugin" (restart if asked).
  2. File > Execute Python Script... > Unreal/leveldraft_unreal.py
     The script imports level.glb into the level (UE 5.1+). If your version can't, use File > Import Into Level > level.glb
     and run the script again.
  3. Spawn points become PlayerStart, markers TargetPoint, pickups and doors TriggerBox, sorted into "<level>/<floor>" folders.
  4. The script also turns Nanite OFF on the imported meshes (blockout boxes gain nothing from it) and gives box-shaped solid objects a simple
     box collision. Walls and floors keep triangle collision, because one box would fill the door openings. Use File > Save All afterwards.
  5. Running the script again replaces the PlayerStart / TargetPoint / TriggerBox actors it made before (they carry the tag "LevelDraft").
  OPTIMIZED MODE (pick "Unreal export mode: Optimized" in the export window): the zip also gets Unreal/level_optimized.glb and
  Unreal/level_optimized.json, and the script uses them. Walls and room floors are merged into ONE mesh per floor and material
  ("<floor>/Merged"), so a level of ~150 pieces arrives as a few dozen actors. You cannot move one wall on its own any more (use Editable mode for that).
  level.json / level.glb stay the normal ones, so Unity and Blender are not affected.
  Note: the Unreal script, the Nanite / collision settings and the optimized mode were written against the Unreal 5.6 Python API and have
  only been tried on a small sample; tell us if something does not work in your version.

level.json SCHEMA (format "leveldraft-export", version 2)
  Axes: x right, y DOWN (top view), meters. r = degrees, clockwise. elev = floor base height.
  Arrays are flat: pts = [x0, y0, x1, y1, ...], tris = [i, j, k, ...] (indices into pts).
  floors[]  { id, name, path, elev, height }
  palette[] { id, name, color }   name is unique; items linked to it have material = name ('' = free color)
  groups[]  { id, name, path, floor, parent }   path = "<floor>/<group>/<subgroup>" (parent '' = directly on the floor)
  Every wall, room and object has "path": the folder it belongs in (a group's path or "<floor>/Walls" etc.).
  types[]   { id, name, color, style, collide }
  walls[]   { id, name, path, group, color, material, floor, elev, r, thickness, height, a:[x,y], b:[x,y], pieces[] { x, y, len, base, top } }
            pieces are boxes centered at (x, y), length len along the wall, from base to top (meters above elev).
  rooms[]   { id, name, path, group, material, role, roleTag, height, floor, elev, label, color, pts, tris }
  objects[] { id, name, path, type, typeName, shape, label, floor, elev (floor base + the object's lift above the floor), x, y, w, d, h, r, color, material, role, roleTag, collide, group, wall, sill }
            shape: box | round | stairs | ramp | door | window | spawn | marker | pickup | text
            link: for switches, buttons, keycard readers...: the id of the door it opens ('' if none).
              Unity: LevelDraftObject.link; Unreal: tag "opens:<door id>" on the switch, "ld:<id>" on every actor.
            parts[]: model pieces of built-in objects (sofa, tree, spiral stairs...), local to the object:
              { material, k: box|cyl|sph|cone|tri, x, y, z (base), w, d, h, r, axis ("" upright, "x"/"y" lying cylinder, diameter = h), color, walk }
              walk = a stair step you can stand on. Empty for your own object types.
            stairs/ramps rise toward the object's +x (local width) side. wall = id of the wall a door/window sits in.
  "name" is the same in level.glb, so tools can match the two files.

Unity is a trademark of Unity Technologies, Unreal Engine a trademark of Epic Games, Blender a trademark of the
Blender Foundation. Level Draft is not affiliated with or endorsed by them.

----------------------------------------------------------------------------------------------------------
TÜRKÇE KISA ÖZET
  Hiyerarşi oda oda: kat > odalar (bağlantı sırasıyla: Oda 1 > Koridor > Oda 2) > gruplar > öğeler; odasızlar "Outside Rooms".
  Blender: her öğe tek nesne, ölçeği 1; tekrar edenler bağlı kopya (şekli birinde değiştirmek hepsini değiştirir).
  Palet: Renkler > Palet'e kaydettiğiniz her renk tek malzeme olur (Unity: Palette_<ad>.mat, Blender: <ad>).
  Blender: Scripting > Open > Blender/leveldraft_blender.py > Run Script (koleksiyonlarla gelir).
           Ya da Dosya > İçe Aktar > glTF > level.glb.
  Unity: Unity/Assets/LevelDraft klasörünü projenin Assets klasörüne kopyalayın; Tools > Level Draft > Import or Update level.json...
         Aynı tür/boyut/renkteki nesneler tek prefab olur. Seviyeyi değiştirip tekrar aktarınca GÜNCELLENİR: Unity'de eklediğiniz
         bileşenler ve nesneler, değiştirdiğiniz malzeme renkleri, prefab düzenlemeleri korunur; silinenler "_Removed in Level Draft"a gider.
  Godot 4: Godot/leveldraft klasörünü projenize kopyalayın; leveldraft_build.gd'yi betik düzenleyicide açıp File > Run.
           level.tscn oluşur: çarpışmalar, roller (Marker3D / Area3D) ve "ld_<rol>" grupları hazır.
  Unreal 5: Python Editor Script Plugin'i açın; File > Execute Python Script... > Unreal/leveldraft_unreal.py
  Eksenler: x sağa, y aşağı (üstten bakış), metre; r derece, saat yönünde.
