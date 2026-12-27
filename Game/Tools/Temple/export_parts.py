"""Run inside Blender 5.2 with Sanctuary.blend open. Does not write the blend."""
from pathlib import Path
import bpy

def transfer():
    scene = bpy.context.scene
    src = Path(bpy.data.filepath)
    if src.name != 'Sanctuary.blend' or scene.get('hm42') != 'sanctuary42':
        raise ValueError("Open the saved #42 lighting file first.")
    if bpy.context.mode != 'OBJECT' or bpy.data.is_dirty:
        raise ValueError("Save edits and use Object Mode before exporting.")
    repo = src.parents[4]
    if not (repo/'Game'/'Assets'/'Temple').is_dir():
        raise ValueError("Expected Art and Game in the same checkout.")
    dest = repo/'Game'/'Builds'/'TempleSource'
    dest.mkdir(parents=True, exist_ok=True)
    if any((dest/name).exists() for name in ('Ground.glb','Dial.glb','Trees.glb','Aerial.glb')):
        raise ValueError("Move the last transfer out of Game/Builds/TempleSource first.")
    groups = {'Ground':(10,20),'Dial':(30,50),'Trees':(40,),'Aerial':(60,)}
    active = bpy.context.view_layer.objects.active
    selected = list(bpy.context.selected_objects)
    frame = scene.frame_current
    unlocked = []
    try:
        scene.frame_set(1)
        for tag, ids in groups.items():
            bpy.ops.object.select_all(action='DESELECT')
            expected = set()
            for number in ids:
                group = next(c for c in scene.collection.children if c.name.startswith(str(number)+' '))
                for obj in group.all_objects:
                    if obj.type != 'MESH' or obj.hide_render:
                        continue
                    if obj.hide_viewport or not obj.visible_get():
                        raise ValueError('Hidden part: '+obj.name)
                    if obj.hide_select:
                        unlocked.append(obj)
                        obj.hide_select = False
                    obj.select_set(True)
                    expected.add(obj)
            if not expected or set(bpy.context.selected_objects) != expected:
                raise ValueError('Unexpected object selection: '+tag)
            result = bpy.ops.export_scene.gltf(
                filepath=str(dest/(tag+'.glb')), check_existing=False, export_format='GLB',
                use_selection=True, export_apply=True, export_materials='EXPORT',
                export_image_format='NONE', export_yup=False, export_animations=False,
                export_skins=False, export_morph=False, export_normals=True,
                export_vertex_color='ACTIVE', export_all_vertex_colors=False,
                export_cameras=False, export_lights=False, export_extras=False,
                export_texcoords=True, export_attributes=False)
            if 'FINISHED' not in result:
                raise RuntimeError('Export failed: '+tag)
            print(tag, len(expected))
    finally:
        bpy.ops.object.select_all(action='DESELECT')
        for obj in unlocked:
            obj.hide_select = True
        for obj in selected:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = active
        scene.frame_set(frame)
    print('Transfer complete', dest)

transfer()
