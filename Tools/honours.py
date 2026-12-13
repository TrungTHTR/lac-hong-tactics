"""Blender 5.3 --background --factory-startup --python Tools/honours.py [-- export]"""
import bpy, math, sys
from pathlib import Path
from math import sin, cos, tau
root=Path(__file__).resolve().parents[1]
blend=root/"ArtSource/Honours.blend"
fbx=root/"Assets/Resources/Honours.fbx"
bpy.ops.wm.read_factory_settings(use_empty=True)
if "export" in sys.argv:
    bpy.ops.wm.open_mainfile(filepath=str(blend))
    def bounds(obj):
        world=[obj.matrix_world @ v.co for v in obj.data.vertices]
        return [max(axis)-min(axis) for axis in zip(*world)]
    objects={o.name:bounds(o) for o in bpy.context.scene.objects}
    bpy.ops.export_scene.fbx(filepath=str(fbx),axis_forward='-Z',axis_up='Y',
        apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=False,
        object_types={'MESH'},use_triangles=True,bake_space_transform=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(fbx))
    for o in bpy.context.scene.objects:
        assert max(abs(a-b) for a,b in zip(objects.pop(o.name),bounds(o)))<.001,o.name
    assert not objects
    print("ROUNDTRIP OK",fbx.stat().st_size)
else:
    def plate(name, color, outline, front, back):
        verts=[(x,y,z) for y in (front,back) for x,z in outline]
        count=len(outline)
        verts.extend([(0,front-.041,0),(0,back,0)])
        faces=[]
        for i in range(count):
            j=(i+1)%count
            faces.extend([(i,j,count*2),(i+count,count*2+1,j+count),(i,i+count,j+count,j)])
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata(verts,[],faces)
        obj=bpy.data.objects.new(name,mesh)
        bpy.context.collection.objects.link(obj)
        mat=bpy.data.materials["M_Rim"] if name=="Star" else bpy.data.materials.new("M_"+name)
        mat.diffuse_color=(*color,1)
        obj.data.materials.append(mat)
    def ring(n,r,alt=1):
        return [(-sin(tau*i/n)*r*(alt if i%2 else 1),cos(tau*i/n)*r*(alt if i%2 else 1)) for i in range(n)]
    plate("Rim",(.98,.49,.07),ring(40,.50,.958),-.04,.052)
    plate("Enamel",(.48,.014,.012),ring(32,.419),-.091,-.031)
    plate("Star",(1,.72,.12),ring(10,.387,.44),-.151,-.088)
    bpy.ops.object.select_all(action="SELECT")
    bpy.context.view_layer.objects.active=bpy.data.objects["Star"]
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.uv.smart_project(island_margin=.025)
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
