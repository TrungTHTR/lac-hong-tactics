"""Render the Vietnamese lineup directly from editable Blender meshes."""
import bpy as b, pathlib, math
from mathutils import Matrix,Vector
root=pathlib.Path.cwd()
b.ops.wm.read_factory_settings(use_empty=True)
sc=b.context.scene
cam=b.data.cameras.new('Review')
eye=b.data.objects.new('Camera',cam)
sc.collection.objects.link(eye)
eye.location=(0,0,10)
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
for level in (0,2):
    objects=[]
    for i,name in enumerate(roster):
        path=root/'ArtSource'/'vietnam'/(name+'.blend')
        with b.data.libraries.load(str(path)) as (av,out):
            out.objects=[k for k in av.objects if k.endswith('_LOD'+str(level))]
        ob=out.objects[0]
        objects.append(ob)
        sc.collection.objects.link(ob)
        ob.parent=None
        ob.modifiers.clear()
        x=(i%4-1.5)*3.2
        y=(1-i//4)*3.2+.14
        M=Matrix.Rotation(-1.42 if i<4 else -.995,4,'X')@Matrix.Rotation(-.45 if i<4 else -.704,4,'Z')
        ext=list(zip(*[M@v.co for v in ob.data.vertices]))
        center=Vector([(max(a)+min(a))/2 for a in ext])
        scale=2.49/max(max(a)-min(a) for a in ext[:2])
        ob.matrix_world=Matrix.Translation(Vector((x,y,0))-scale*center)@Matrix.Scale(scale,4)@M
        if level==0:label((x,y-1.578,2),titles[i],.223,(.91,.884,.79))
    if level==0:
        label((4.8,-2.9,2),'LẠC HỒNG',.44,(1,.696,.258))
        label((4.8,-3.35,2),'VIỆT NAM    /    01',.16,(.82,.861,.84))
    sc.render.filepath=str(root/'QA'/('vietnam-'+str(level)+'.png'))
    b.ops.render.render(write_still=True)
    for ob in objects:ob.hide_render=True
