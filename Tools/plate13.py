"""Render actual skinned VN-13 models for visual inspection without running Unity."""
from pathlib import Path
import bpy as b, math
from mathutils import Matrix,Vector
root=Path.cwd()
b.ops.wm.read_factory_settings(use_empty=True)
sc=b.context.scene
cam=b.data.cameras.new('Review')
eye=b.data.objects.new('Camera',cam)
sc.collection.objects.link(eye)
eye.location=(0,0,12)
cam.type='ORTHO'
cam.ortho_scale=12.8
sc.camera=eye
sc.render.resolution_x=1920
sc.render.resolution_y=1440
sc.render.resolution_percentage=100
sc.render.engine='BLENDER_WORKBENCH'
sh=sc.display.shading
sh.color_type='TEXTURE'
sh.show_cavity=True
sh.cavity_type='BOTH'
sh.show_specular_highlight=True
sc.display.render_aa='8'
sc.world=b.data.worlds.new('Indigo')
sc.world.color=(.019,.037,.05)
sc.view_settings.view_transform='Standard'
sc.render.image_settings.file_format='PNG'
font=b.data.fonts.load('C:/Windows/Fonts/arialbd.ttf')
def label(pos,name,size,color):
    c=b.data.curves.new(name,'FONT')
    c.align_x='CENTER'
    c.body=name
    c.font=font
    c.size=size
    mat=b.data.materials.new(name)
    mat.diffuse_color=(*color,1)
    c.materials.append(mat)
    ob=b.data.objects.new(name,c)
    sc.collection.objects.link(ob)
    ob.location=pos
roster='Commander Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy Base'.split()
titles='Tư lệnh|Bộ binh|Dân quân|Công binh|Xe tăng|Pháo binh|Phòng không|Tên lửa|Không quân|Hải quân|Sở chỉ huy'.split('|')
objs=[]
for i,name in enumerate(roster):
    path=root/'ArtSource'/'Highlands'/(name+'.blend')
    with b.data.libraries.load(str(path)) as (av,out):
        out.objects=[name+'_LOD0','Rig']
    ob,rig=out.objects
    for item in (ob,rig):sc.collection.objects.link(item)
    sc.frame_set(14+i%6)
    graph=b.context.evaluated_depsgraph_get()
    data=b.data.meshes.new_from_object(ob.evaluated_get(graph),depsgraph=graph)
    posed=b.data.objects.new('View'+name,data)
    sc.collection.objects.link(posed)
    ob.hide_render=rig.hide_render=True
    objs.append(posed)
    label(((i%4-1.5)*3.2,(1-i//4)*3.2-1.41,2),titles[i],.21,(.91,.884,.79))
label((4.8,-2.93,2),'LẠC HỒNG',.435,(1,.696,.258))
label((4.8,-3.42,2),'VIỆT NAM    /    VN-13',.155,(.82,.861,.84))
for title,angle in [('lineup',-.57),('front',0),('side',-1.57),('back',3.14),('wire',-.63)]:
    for i,ob in enumerate(objs):
        M=Matrix.Rotation(-1.36 if i<4 else -.99,4,'X')@Matrix.Rotation(angle,4,'Z')
        ext=list(zip(*[M@v.co for v in ob.data.vertices]))
        center=Vector([(max(a)+min(a))/2 for a in ext])
        scale=2.53/max(max(a)-min(a) for a in ext[:2])
        v=Vector(((i%4-1.5)*3.2,(1-i//4)*3.2+.105,0))
        ob.matrix_world=Matrix.Translation(v-scale*center)@Matrix.Scale(scale,4)@M
        if title=='wire':
            mod=ob.modifiers.new('Topology','WIREFRAME')
            mod.thickness=.00125
    if title=='wire':sh.color_type='SINGLE'
    if title!='lineup':sc.render.resolution_percentage=50
    sc.render.filepath=str(root/('QA/VN13' if title!='wire' else 'QA/tmp/vn13')/(title+'.png'))
    b.ops.render.render(write_still=True)
