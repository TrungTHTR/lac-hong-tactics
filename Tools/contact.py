"""Blender contact sheets of evaluated geometry. Same catalog order as menu."""
import bpy as b,pathlib,math
from mathutils import Vector,Matrix
root=pathlib.Path.cwd()
b.ops.wm.read_factory_settings(use_empty=True)
scene=b.context.scene
cam=b.data.cameras.new("QA")
eye=b.data.objects.new("QA",cam);scene.collection.objects.link(eye)
eye.location=(0,0,9);cam.type='ORTHO';cam.ortho_scale=28.6;scene.camera=eye
scene.render.resolution_x=scene.render.resolution_y=1650
scene.render.resolution_percentage=100
scene.render.engine='BLENDER_WORKBENCH'
scene.display.shading.color_type='TEXTURE'
scene.display.shading.show_cavity=True
scene.display.shading.cavity_type='WORLD'
scene.display.render_aa='FXAA'
scene.world=b.data.worlds.new("Paper")
scene.world.color=(.12,.15,.17)
scene.view_settings.view_transform='Standard'
nations='vietnam usa soviet_union united_kingdom germany france china japan south_korea india israel'.split()
names='Commander Base Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy'.split()
parts=[]
for y,n in enumerate(nations):
 for x,k in enumerate(names):
  with b.data.libraries.load(str(root/'ArtSource'/n/(k+'.blend'))) as (available,out):
   out.objects=[name for name in available.objects if '_LOD' in name]
  for obj in out.objects:
   scene.collection.objects.link(obj)
   obj.parent=None
   for mod in list(obj.modifiers):
    if mod.type=='ARMATURE':obj.modifiers.remove(mod)
   obj.matrix_world=Matrix.Translation(Vector((2.6*(x-5),2.6*(5-y),0)))@Matrix.Rotation(-1.13,4,'X')@Matrix.Rotation(-.51,4,'Z')@Matrix.Translation(Vector((0,0,-.92)))
   parts.append(obj)
for level in [0,2]:
 for ob in parts:ob.hide_render=not ('LOD'+str(level)) in ob.name
 scene.render.filepath=str(root/'QA'/('roster-'+str(level)+'.png'))
 b.ops.render.render(write_still=True)
