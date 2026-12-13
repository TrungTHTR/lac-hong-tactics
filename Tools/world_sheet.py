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
idx=list(profiles).index(tag) if tag!='vietnam' else -1
country='Hoa Kỳ|Liên Xô|Anh|Đức|Pháp|Trung Quốc|Nhật Bản|Hàn Quốc|Ấn Độ|Israel|Việt Nam'.split('|')[idx]
sc.render.image_settings.file_format='JPEG'
sc.render.image_settings.quality=95
def copy_mesh(name,level):
    path=root/'ArtSource'/tag/(name+'.blend')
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
    sc.render.filepath=str(root/'QA/world'/(tag+'-'+key+'.jpg'))
    b.ops.render.render(write_still=True)
    for ob in sc.objects:
        if ob!=eye:ob.hide_render=True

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
