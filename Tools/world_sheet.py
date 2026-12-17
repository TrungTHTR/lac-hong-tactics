"""Render the international collections directly from editable Blender meshes."""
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

sys.path.insert(0,str(root/'Tools'))
from world_style import profiles
tag=sys.argv[sys.argv.index('--')+1]
edition='--world13' in sys.argv
source=root/('ArtSource/Highlands' if edition else 'ArtSource')
destination=root/('QA/VN13-1' if edition else 'QA/world')
destination.mkdir(parents=True,exist_ok=True)
idx=list(profiles).index(tag) if tag!='vietnam' else -1
country='Hoa Kỳ|Liên Xô|Anh|Đức|Pháp|Trung Quốc|Nhật Bản|Hàn Quốc|Ấn Độ|Israel|Việt Nam'.split('|')[idx]
sc.render.image_settings.file_format='JPEG'
sc.render.image_settings.quality=95
def copy_mesh(name,level):
    path=source/tag/(name+'.blend')
    with b.data.libraries.load(str(path)) as (av,out):
        out.objects=[name+'_LOD'+str(level),'Rig']
        if name in roster[:4]:out.actions=['Idle']
    ob,rig=out.objects
    for item in (ob,rig):sc.collection.objects.link(item)
    if name in roster[:4]:rig.animation_data.action=out.actions[0]
    sc.frame_set(6)
    graph=b.context.evaluated_depsgraph_get()
    data=b.data.meshes.new_from_object(ob.evaluated_get(graph),depsgraph=graph)
    ob.hide_render=rig.hide_render=True
    return data

def model(data,x,y,elev,yaw,size,wire=False):
    ob=b.data.objects.new('Pose',data)
    sc.collection.objects.link(ob)
    M=Matrix.Rotation(elev,4,'X')@Matrix.Rotation(yaw,4,'Z')
    ext=list(zip(*[M@v.co for v in data.vertices]))
    center=Vector([(max(a)+min(a))/2 for a in ext])
    scale=size/max(max(a)-min(a) for a in ext[:2])
    ob.matrix_world=Matrix.Translation(Vector((x,y,0))-scale*center)@Matrix.Scale(scale,4)@M
    if wire:
        mat=b.data.materials.new('Wire')
        mat.diffuse_color=(.006,.01,.017,1)
        ob.data.materials.append(mat)
        mod=ob.modifiers.new('Topology','WIREFRAME')
        mod.thickness=.00085 if size<2 else .0016
        mod.material_offset=1
        mod.use_replace=False
        mod.use_even_offset=False
    return ob

def render(key):
    sc.render.filepath=str(destination/(tag+'-'+key+'.jpg'))
    b.ops.render.render(write_still=True)
    for ob in sc.objects:
        if ob!=eye:ob.hide_render=True

def stills():
    for level in (0,2):
        for i,name in enumerate(roster):
            x=(i%4-1.5)*3.2
            y=(1-i//4)*3.2+.14
            model(copy_mesh(name,level),x,y,-1.42 if i<4 else -.995,-.45 if i<4 else -.704,2.49)
            label((x,y-1.578,2),titles[i],.223,(.91,.884,.79))
        label((4.8,-2.9,2),country.upper(),.42,(1,.696,.258))
        label((4.8,-3.35,2),(profiles[tag][0].upper() if idx>=0 else 'ĐÔNG SƠN')+'   /   LOD '+str(level),.17,(.82,.861,.84))
        render(str(level))
    sc.render.resolution_y=1152
    for i,name in enumerate(('Infantry',roster[4+idx%6])):
        data=copy_mesh(name,0)
        for j,yaw in enumerate((0,-.65,-1.57,math.pi,-.72)):
            model(data,(j-2)*2.55,1.88-i*3.61,-1.49 if i==0 else -1.23,yaw,2.29,j==4)
        label((0,.35-i*3.61,2),country.upper()+'     /     '+titles[roster.index(name)],.216,(1,.696,.258))
    render('views')

    if edition:
        sc.render.resolution_y=720
        for i,name in enumerate(roster[:4]):
            data=copy_mesh(name,0)
            # Crop on the facial region while leaving hair and headgear visible.
            ob=b.data.objects.new('Portrait',data)
            sc.collection.objects.link(ob)
            M=Matrix.Rotation(-1.54,4,'X')@Matrix.Rotation(-.32,4,'Z')
            center=M@Vector((0,0,1.612))
            ob.matrix_world=Matrix.Translation(Vector(((i-1.5)*3.2,0,0))-6.24*center)@Matrix.Scale(6.24,4)@M
        render('faces')

def motion():
    # One skinned sample per faction. Re-evaluate the original armatures for
    # every sampled frame. No movement added to the camera or to the miniatures.
    sc.render.resolution_x=1440
    sc.render.resolution_y=800
    sc.display.render_aa='FXAA'
    sc.render.image_settings.quality=93
    subjects=[('Commander','Signal'),('Infantry','Travel'),('Militia','Lob'),
              ('Engineer','Burst'),('Tank','Travel'),('Plane','Travel'),
              ('Militia','Travel'),('Infantry','Burst'),('Commander','Signal'),('Navy','Travel')]
    second='--fleet' in sys.argv
    fall='--fall' in sys.argv
    if fall:
        assert not second
        subjects=[('Commander','Fall')]*10
    if second:
        subjects=[(k,'Travel') for k in ['Artillery','Missile','Navy','Plane','Guard','Tank','Missile','Navy','Guard','Plane']]
    countryNames='Hoa Kỳ|Liên Xô|Anh|Đức|Pháp|Trung Quốc|Nhật Bản|Hàn Quốc|Ấn Độ|Israel'.split('|')
    actors=[]
    for i,(nation,(name,clip)) in enumerate(zip(profiles,subjects)):
        with b.data.libraries.load(str(source/nation/(name+'.blend'))) as (av,loaded):
            loaded.objects=[name+'_LOD0','Rig']
            loaded.actions=[clip]
        ob,arm=loaded.objects
        for o in (ob,arm):sc.collection.objects.link(o)
        arm.animation_data.action=loaded.actions[0]
        if clip=='Travel' and name in roster[:4]:
            for layer in loaded.actions[0].layers:
                for strip in layer.strips:
                    for bag in strip.channelbags:
                        for curve in bag.fcurves:curve.modifiers.new('CYCLES')
        ob.hide_render=arm.hide_render=True
        x=(i%5-2)*2.54
        y=(.5-i//5)*3.32
        sc.frame_set(1)
        g=b.context.evaluated_depsgraph_get()
        data=b.data.meshes.new_from_object(ob.evaluated_get(g),depsgraph=g)
        isHuman=name in roster[:4]
        view=model(data,x,y+.13,-1.44 if isHuman else -.98,-.77 if isHuman else -.65,2.36 if isHuman else 2.16)
        if fall:
            M=Matrix.Rotation(-1.28,4,'X')@Matrix.Rotation(-1.12,4,'Z')
            view.matrix_world=Matrix.Translation(Vector((x,y+.10,0))-1.03*(M@Vector((0,.35,.86))))@Matrix.Scale(1.03,4)@M
        actors.append((ob,view))
        label((x,y-1.39,2),countryNames[i].upper(),.17,(1,.75,.42))
        label((x,y-1.60,2),titles[roster.index(name)],.148,(.93,.9,.85))
    path=root/'QA/tmp/world13'/('fall' if fall else 'motion')
    path.mkdir(exist_ok=True,parents=True)
    for i in range(31 if fall else 96):
        sc.frame_set(1+i)
        g=b.context.evaluated_depsgraph_get()
        for ob,view in actors:
            old=view.data
            view.data=b.data.meshes.new_from_object(ob.evaluated_get(g),depsgraph=g)
            b.data.meshes.remove(old)
        sc.render.filepath=str(path/f'{i+96*second:03}.jpg')
        b.ops.render.render(write_still=True)

if '--motion' in sys.argv:motion()
else:stills()
