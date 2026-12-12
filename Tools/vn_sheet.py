"""Render the Vietnamese lineup directly from editable Blender meshes."""
import bpy as b, pathlib, math, sys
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
def poses():
    cam.ortho_scale=14
    sc.render.resolution_x=2240
    sc.render.resolution_y=1552
    columns=[('Idle',24,'Đứng nghỉ'),('Signal',38,'Nhận lệnh'),('Travel',13,'Bước đi'),
             ('Burst',18,'Đối đầu'),('Lob',17,'Ném'),('Fall',31,'Tiếp đất')]
    climb='climb' in sys.argv
    if climb:
        columns=[('Climb',1,'Tiếp cận'),('Climb',10,'Dồn chân'),('Climb',16,'Bước lên'),
                 ('Climb',23,'Nhấc người'),('Climb',32,'Hạ trọng tâm'),('Ride',19,'Ngồi trên xe')]
    sources=list(dict.fromkeys(c[0] for c in columns))
    for j,(_,frame,title) in enumerate(columns):
        label(((j-2.5)*2.18+.24,4.38,2),title,.204,(1,.729,.319))
    for row,name in enumerate(roster[:4]):
        path=root/'ArtSource'/'vietnam'/(name+'.blend')
        with b.data.libraries.load(str(path)) as (av,out):
            out.objects=[name+'_LOD0','Rig']
            out.actions=sources.copy()
        ob,rig=out.objects
        for item in (ob,rig):
            sc.collection.objects.link(item)
        clips=dict(zip(sources,out.actions))
        y=2.155-row*2.22
        label((-6.06,y-.18,2),titles[row],.167,(.91,.884,.79))
        for j,(clip,f,_) in enumerate(columns):
            rig.animation_data.action=clips[clip]
            sc.frame_set(f)
            graph=b.context.evaluated_depsgraph_get()
            data=b.data.meshes.new_from_object(ob.evaluated_get(graph),depsgraph=graph)
            sample=b.data.objects.new(name+str(j),data)
            sc.collection.objects.link(sample)
            M=Matrix.Rotation(-math.pi/2,4,'X')@Matrix.Rotation(-1.14 if climb else (.29,.62,-.42,-1.18,1.27,-1.27)[j],4,'Z')
            xs=[(M@v.co).x for v in data.vertices]
            x=(j-2.5)*2.18+.24
            sample.matrix_world=Matrix.Translation(Vector((x-(max(xs)+min(xs))*.5,y,0)))@M
            b.ops.mesh.primitive_cube_add(size=1,location=(x,y-.015,-1))
            line=b.context.object
            line.dimensions=(2.065,.009,.009)
        ob.hide_render=rig.hide_render=True
    sc.render.filepath=str(root/'QA'/('climb.png' if climb else 'poses.png'))
    b.ops.render.render(write_still=True)

if 'poses' in sys.argv:
    poses()
else:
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
            label((4.8,-3.35,2),'VIỆT NAM    /    03',.16,(.82,.861,.84))
        sc.render.filepath=str(root/'QA'/('vietnam-'+str(level)+'.png'))
        b.ops.render.render(write_still=True)
        for ob in objects:ob.hide_render=True
