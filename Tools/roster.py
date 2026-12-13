# Blender 5.3. All shapes are original fictional game tokens.
import bpy,math,sys,pathlib,random,json
from math import sin,cos,pi
from mathutils import Vector, Euler
B=bpy; root=pathlib.Path.cwd(); dest=root/'Assets'/'Roster'; art=root/'ArtSource'
names='Commander Base Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy'.split()
nations='vietnam usa soviet_union united_kingdom germany france china japan south_korea india israel'.split()
def shape(c,size,col,typ='box',rot=(0,0,0),taper=0,bone='Root'):
 x,y,z=[i*.5 for i in size]; mat=Euler(rot).to_matrix()
 def add(a,b,d):
  verts.append(mat@Vector((x*a,y*b,z*d))+Vector(c)); bones.setdefault(bone,[]).append(len(verts)-1)
 if typ=='ball':
  h=[8,6,4][lod];rings=[(sin(i*pi/h),-cos(i*pi/h)) for i in range(1,h)]
 else:rings=[(.83,-1),(1,-.78),(1,.78),(.83,1)] if lod!=2 else [(1,-1),(1,1)]
 if typ=='trim':
  line=[(-1,-1),(1,-1),(1,1),(-1,1)]
  rings=[(1,-1),(1,1)]
 elif typ=='box':
  line=[(-.78,-1),(.78,-1),(1,-.78),(1,.78),(.78,1),(-.78,1),(-1,.78),(-1,-.78)] if lod<2 else [(-1,-1),(1,-1),(1,1),(-1,1)]
 else:
  n=[16 if person else 22,12,7][lod];line=[(cos(2*pi*i/n),sin(2*pi*i/n)) for i in range(n)]
 start=len(verts);n=len(line)
 def face(f):
  faces.append(f);cols.append(col)
 for j,(r,d) in enumerate(rings):
  s=len(verts)
  for a,b in line:add(a*r*(1-d*taper),b*r*(1-d*taper),d)
  if j:
   for i in range(n):
    a=s+i;b=s+(i+1)%n;face((a-n,b-n,b,a))
 face(tuple(range(start,start+n))[::-1]);face(tuple(range(s,s+n)))
def human():
 skin=[5,5,5,5,5,5,5,5,5,4,5][country]
 coat=cloth if kind!=3 else 14
 def limb(c,size,col,part,rot=0,typ='ball'):shape(c,size,col,typ,(rot,0,0),bone=part)
 shape((0,0,.95),(.41,.31,.27),coat,'ball')
 shape((0,0,1.245),(.45,.31,.54),coat,'box',taper=-.14,bone='Body')
 limb((0,.19,1.27),(.4,.21,.46),cloth+1,'Body',typ='box')
 limb((0,-.013,1.01),(.45,.35,.092),0,'Body',typ='box')
 limb((0,-.2,1.015),(.09,.03,.065),8,'Body',typ='box')
 limb((0,0,1.54),(.17,.18,.2),skin,'Head')
 limb((0,-.032,1.719),(.296,.303,.377),skin,'Head')
 limb((0,.032,1.783),(.31,.299,.29),7,'Head')
 limb((0,-.18,1.69),(.052,.061,.082),skin,'Head')
 limb((0,-.156,1.621),(.076,.036,.013),6,'Head')
 radius=[.39,.4,.397,.49,.404][kind]+country%3*.014+country//3*.006
 limb((0,0,1.862),(radius,radius,.223 if kind!=0 else .145),coat if kind!=4 else 8,'Head',typ='cyl' if kind==0 else 'ball')
 limb((0,-.17 if kind==0 else -.023,1.815),(radius,.27 if kind==0 else .4,.032),0 if kind==0 else coat,'Head',typ='cyl')
 limb((0,-radius*.49,1.86),(.066,.052,.061),8 if kind!=4 else 0,'Head')
 for q in [-1,1]:
  tag='L' if q<0 else 'R';x=q*.117
  limb((q*.148,-.025,1.692),(.045,.072,.084),skin,'Head')
  limb((q*.062,-.161,1.735),(.045,.031,.019),7,'Head')
  limb((q*.062,-.154,1.767),(.062,.035,.012),7,'Head')
  limb((x,0,.729),(.222,.261,.522),coat,'Thigh'+tag)
  limb((x,0,.362),(.185,.208,.412),coat,'Leg'+tag)
  limb((x,-.023,.151),(.189,.225,.25),7,'Leg'+tag,typ='box')
  limb((x,-.065,.085),(.201,.32,.17),0,'Leg'+tag,typ='box')
  limb((q*.273,0,1.325),(.185,.219,.361),coat,'Arm'+tag)
  limb((q*.283,-.075,1.079),(.155,.17,.322),coat,'Hand'+tag,-.46)
  limb((q*.283,-.159,.951),(.129,.143,.181),skin,'Hand'+tag)
  limb((q*.271,-.005,1.388),(.2,.221,.078),[10,11,10,10,9,11,10,9,11,8,11][country],'Arm'+tag,typ='cyl')
  if lod<2:
   limb((q*.122,-.17,1.283),(.138,.051,.133),cloth+1,'Body',typ='box')
   limb((q*.145,-.17,1.389),(.049,.046,.285),0 if kind==2 else cloth+1,'Body',typ='box')
   limb((q*.208,0,.95),(.126,.25,.164),cloth+1,'Root',typ='box')
   if kind==0:limb((q*.195,-.024,1.514),(.18,.16,.045),8,'Body',typ='box')
   for i in range(country%4+1):limb((q*.218,-.068+i*.039,1.14),(.02,.026,.048),8,'Body',typ='trim' if lod==0 and kind==0 else 'box')
 if kind==3:
  limb((0,-.044,1.51),(.41,.307,.102),6,'Body',typ='cyl')
  limb((.136,-.186,1.42),(.066,.042,.227),10,'Body',.14,'box')
 if kind==2:
  limb((0,.291,1.523),(.437,.168,.164),cloth+1,'Body',typ='box')
  limb((0,.315,1.215),(.341,.069,.241),0,'Body',typ='box')
 if kind==4:
  limb((0,.32,1.25),(.28,.09,.36),8,'Body',typ='box')
 if kind==0:
  for i in range(4):limb((0,-.153,1.13+i*.085),(.029,.042,.029),8,'Body')
 # Close and middle distances only. Keep these details on the same UV sheet and rig.
 if lod<2:
  def trim(x,y,z,w,d,h,col,part='Body',angle=0):
   shape((x,y,z),(w,d,h),col,'trim',(0,angle,0),bone=part)
  for sign,tag in [(-1,'L'),(1,'R')]:
   trim(.122*sign,-.205,1.302,.16,.031,.042,cloth,'Body')
   trim(.122*sign,-.218,1.284,.028,.021,.027,8)
   trim(.14*sign,-.2,1.422,.069,.045,.066,8 if kind==0 else 2)
   trim(.282*sign,-.124,1.025,.167,.168,.064,0,'Hand'+tag)
   trim(.117*sign,-.095,.522,.204,.127,.215,14 if kind!=4 else 1,'Leg'+tag)
   trim(.117*sign,-.054,.019,.244,.396,.068,1,'Leg'+tag)
   trim(.129*sign,.307,1.274,.046,.061,.481,0)
   trim(.11*sign,-.166,1.469,.18,.052,.079,6 if kind==0 else cloth+1,'Body',-.47*sign)
   if kind==4:
    trim(.072*sign,-.17,1.745,.182,.079,.111,0,'Head')
    trim(.072*sign,-.194,1.745,.15,.059,.083,11,'Head')
   if kind==2:
    trim(.149*sign,-.011,1.713,.084,.166,.227,0,'Head')
    trim(.18*sign,-.011,1.713,.054,.135,.154,cloth,'Head')
  if kind==0:
   for j,col in enumerate([10,9,11]):
    trim(.055+.028*j,-.202,1.359,.041,.035,.067,col)
   trim(.085,-.205,1.319,.094,.038,.079,8)
  if kind==3:
   trim(-.08,-.197,1.386,.1,.076,.286,6,'Body',.39)
  if kind==4:
   for i in range(3):trim(.04*(i-1),.371,1.26,.041,.039,.255,1)
def craft():
 a=cloth; b=a+1; v=country%4; w=country//4; span=1.08+.07*v
 if kind==1:
  shape((0,0,.1),(1.8,1.6,.2),2);shape((0,0,.54),(1.43,1.23,.85),a,taper=.12)
  shape((0,0,.99),(1.66,1.46,.15),b)
  shape((0,.2,1.2),(.91+.04*v,.81+.065*w,.35),a)
  shape((0,.2,1.41),(1.12,.93,.11),b)
  shape((0,-.65,.42),(.38,.1,.59),0)
  shape((.49,.18,1.68),(.04,.04,1.22),2,'cyl')
  shape((.24,.18,2.12),(.52,.03,.32),10,bone='Body')
  for i in [-1,1]:
   for j in range(3+v):shape((i*.52,-.62,.36+j*.094),(.36,.09,.056),12)
   shape((i*.39,-.25,1.23),(.18,.09,.12),8)
 elif kind==9:
  shape((0,0,.46),(.52+.03*v,2.23+.085*w,.52),a,'ball')
  shape((0,-.38,.665),(.39,.92,.32),12,'ball')
  for q in [-1,1]:
   shape((q*.563,.11,.424),(1.33,.61,.128),b,'box',(0,q*.09,q*(.42+w*.05)))
   shape((q*.263,.64,.649),(.079,.548,.644),a,'box',(-.36,q*.21,0))
   shape((q*.39,.79,.444),(.72,.345,.09),b,'box',(0,0,q*.35))
   shape((q*.231,.339,.417),(.305,1.1,.36),1,'cyl',(pi/2,0,0))
   shape((q*.94,.31,.425),(.123,.27,.14),10)
 elif kind==10:
  shape((0,0,.284),(.92+.031*v,2.62+.056*w,.539),1,'box',taper=-.19)
  shape((0,0,.54),(1.065,2.84,.11),a)
  shape((0,.23,.82),(.78,1.15,.53),b,taper=.18)
  shape((0,0,1.14),(.694,.74,.19),12)
  shape((0,0,1.258),(.753,.823,.086),3)
  shape((0,.18,1.51),(.147,.143,.54),2)
  shape((0,.18,1.781),(.25,.25,.26),3,'ball')
  for i in [-1,1]:
   for j in range(6+v):shape((i*.467,-.96+j*.223,.644),(.061,.083,.118),3)
 else:
  shape((0,0,.477),(span,1.86,.571),a,taper=.14)
  shape((0,-.755,.606),(span*.916,.4,.218),b,'box',(.23,0,0))
  for q in [-1,1]:
   shape((q*.583,0,.381),(.33,1.925,.56),0)
   shape((q*.6,0,.702),(.383,1.94,.128),b)
   count=4+v
   for i in range(count):
    y=-.729+1.458*i/(count-1)
    shape((q*.724,y,.293),(.394,.394,.124),1,'cyl',(0,pi/2,0))
    shape((q*.79,y,.293),(.236,.236,.036),b,'cyl',(0,pi/2,0))
   shape((q*.455,-.937,.615),(.193,.064,.102),8)
  shape((0,.065,.836),(.92,1.042,.229),1,'cyl')
  if kind==5:
   shape((0,0,1.007),(1.136,1.18,.421),b,taper=.217)
   shape((0,-.553,1.05),(.461,.251,.169),12)
   shape((.193,.159,1.247),(.412,.412,.096),a,'cyl')
  elif kind==6:
   shape((0,.175,1.121),(1.18,1.12,.649),a,taper=.13)
   shape((0,-.37,1.204),(.815,.162,.198),8)
   shape((0,.15,1.479),(.781,.61,.088),b)
  elif kind==7:
   shape((0,0,1.077),(.81,.891,.422),a)
   shape((0,0,1.358),(.91,.91,.851),3,'ball',bone='Body')
   shape((0,0,1.344),(.934,.934,.112),12,'cyl',bone='Body')
  else:
   for q in [-1,1]:
    shape((q*.277,.052,1.263),(.485,.61,1.44),b,'box',(-.41,0,0))
    shape((q*.277,.283,1.797),(.497,.624,.125),8,'box',(-.41,0,0))
 for q in [-1,1]:
  shape((q*(.27+.04*v),.1,.8 if kind!=9 else .47),(.07+.022*w,.4+.053*v,.09),8 if country%2 else 3)
 if lod<2:
  for q in [-1,1]:
   for i in range(3+v):
    shape((q*(.32+.018*w),-.331+i*.108,.69 if kind in [9,10] else .834),(.165,.057,.042),2)
# compatible armatures, intentionally independent silhouettes and motion
def rig():
 arm=B.data.armatures.new('Rig');o=B.data.objects.new('Rig',arm);B.context.collection.objects.link(o)
 B.context.view_layer.objects.active=o;o.select_set(True);B.ops.object.mode_set(mode='EDIT')
 def bone(name,x,z,parent=None):
  b=arm.edit_bones.new(name);b.head=(x,0,z);b.tail=(x,0,z+.12)
  if parent:b.parent=arm.edit_bones[parent]
 bone('Root',0,0);bone('Body',0,1,'Root')
 if person:
  bone('Head',0,1.54,'Body')
  for q,t in [(-1,'L'),(1,'R')]:
   bone('Thigh'+t,q*.117,.935,'Root');bone('Leg'+t,q*.117,.516,'Thigh'+t)
   ax=q*(.237 if country==0 else .273)
   bone('Arm'+t,ax,1.46,'Body');bone('Hand'+t,ax,1.177,'Arm'+t)
   if country==0:
    for joint in ('Thigh','Leg'):
     b=arm.edit_bones[joint+t];b.head.x=b.tail.x=q*.109
    bone('Foot'+t,q*.109,.155,'Leg'+t)
    bone('Wrist'+t,q*.233,.944,'Hand'+t)
    b=arm.edit_bones['Wrist'+t];b.head.y=b.tail.y=-.115
  if country==0:
   import vn_performance
   vn_performance.controls(arm)
 if country==0 and kind>=5:
  import vn_fleet
  vn_fleet.controls(arm,kind)
  B.ops.object.mode_set(mode='POSE')
  vn_fleet.animate(o,kind)
  B.ops.object.mode_set(mode='OBJECT')
  return o
 B.ops.object.mode_set(mode='POSE')
 if person and country==0:
  import vn_motion
  vn_motion.animate(o,kind)
  B.ops.object.mode_set(mode='OBJECT');B.context.scene.frame_end=97;B.context.scene.frame_set(1)
  return o
 for b in o.pose.bones:
  b.rotation_mode='XYZ'
  for f in range(1,26,3):
   p=(f-1)*pi/12;v=sin(p);amp=.88+country*.024
   t=b.name;sgn=1 if t.endswith('L') else -1
   x=0
   if t.startswith('Thigh'):x=v*sgn*.51
   if t.startswith('Leg'):x=-max(0,sgn*cos(p))*.72
   if t.startswith('Arm'):x=-v*sgn*.43
   if t.startswith('Hand'):x=.14+.13*sgn*v
   b.rotation_euler=(x*amp,(.14 if t=='Head' else .045)*v*amp if t in ['Head','Body'] else 0,0)
   b.keyframe_insert('rotation_euler',frame=f)
   if t=='Root':
    b.location.y=(1-cos(p*2))*.024*amp if person else .013*v*amp
    b.keyframe_insert('location',frame=f)
 B.ops.object.mode_set(mode='OBJECT');o.animation_data.action.name='Travel';B.context.scene.frame_set(1)
 return o
def fall(o):
 # Angular recoil, knees soften, shoulder contacts ground, gentle settle.
 travel=o.animation_data.action
 travel.use_fake_user=True
 o.animation_data.action=None
 for frame,tilt,lift,slide,chest,knee,arm,chin in [
   (1,0,0,0,0,0,0,0),(4,-6,0,0,-13,13,22,-8),
   (9,-23,-.046,.095,5,43,50,14),(14,-56,.06,.28,9,36,66,19),
   (18,-88,.315,.47,1,22,38,13),(21,-83,.329,.5,0,15,32,8),
   (25,-89,.294,.51,0,13,27,7)]:
  for b in o.pose.bones:
   t=b.name; sign=-1 if t.endswith('L') else 1
   x=y=z=0
   if t=='Root':
    x=tilt
    b.location=(0,lift,slide)
    b.keyframe_insert('location',frame=frame)
   if t=='Body':x=chest;y=arm*.15
   if t=='Head':x=chin;y=-arm*.36
   if t.startswith('Arm'):x=arm*(.37+.22*sign);z=sign*arm
   if t.startswith('Hand'):x=arm*.52
   if t.startswith('Thigh'):x=knee*(1+.28*sign);z=sign*arm*.21
   if t.startswith('Leg'):x=-1.76*knee*(1+.28*sign)
   b.rotation_euler=tuple(math.radians(n) for n in [x,y,z])
   b.keyframe_insert('rotation_euler',frame=frame)
 o.animation_data.action.name='Fall'
 o.animation_data.action.use_fake_user=True
 o.animation_data.action=travel
 B.context.scene.frame_set(1)

# Use the shipped animation masters unless explicitly rebuilding the VN-06 rig.
if '--reference' not in sys.argv:
 import runpy
 runpy.run_path(str(root/'Tools/world_roster.py'),run_name='__main__')
 sys.exit(0)
sys.argv.remove('--reference')
args=sys.argv[sys.argv.index('--')+1:]
sys.path.insert(0,str(root/'Tools'))
import vietnam
if int(args[0])==0:
 vietnam.atlas(root/'Assets/Resources/DongSon.png')
for country in range(int(args[0]),min(1,int(args[1]))):
 folder=dest/nations[country];folder.mkdir(parents=True,exist_ok=True);src=art/nations[country];src.mkdir(parents=True,exist_ok=True)
 report=[]
 for kind,name in enumerate(names):
  if len(args)>2 and kind not in [int(i) for i in args[2:]]:continue
  B.ops.wm.read_factory_settings(use_empty=True);B.context.preferences.filepaths.save_version=0
  B.context.scene.frame_end=25;person=kind in [0,2,3,4];cloth=16+2*country
  surface='DongSon' if country==0 else 'Patina'
  material=B.data.materials.new(surface);material.use_nodes=True
  tex=material.node_tree.nodes.new('ShaderNodeTexImage');tex.image=B.data.images.load(str(root/'Assets/Resources'/(surface+'.png')))
  shader=material.node_tree.nodes.get('Principled BSDF');shader.inputs['Roughness'].default_value=.57
  material.node_tree.links.new(tex.outputs[0],shader.inputs[0])
  arm=rig();counts=[]
  for lod in range(3):
   if country==0:
    mesh,bones=vietnam.Sculpt(lod,kind).build(name+str(lod))
   else:
    verts=[];faces=[];cols=[];bones={};human() if person else craft()
    mesh=B.data.meshes.new(name+str(lod));mesh.from_pydata(verts,[],faces);mesh.update()
    assert not mesh.validate()
    uv=mesh.uv_layers.new()
    for f,c in zip(mesh.polygons,cols):
     f.use_smooth=len(f.vertices)==4 and lod<2
     for ix in f.loop_indices:
      x,y,z=verts[mesh.loops[ix].vertex_index]
      uv.data[ix].uv=((c%8+.5+.38*sin(7*x+5*y))/8,1-(c//8+.5+.38*sin(4*z+2*y))/8)
   o=B.data.objects.new(name+'_LOD'+str(lod),mesh);B.context.collection.objects.link(o)
   o.parent=arm;o.data.materials.append(material)
   if person and country==0:
    vietnam.vn_tailor.bind(o,bones)
    import vn_performance
    vn_performance.occlusion(mesh,lod)
   else:
    for key,inds in bones.items():o.vertex_groups.new(name=key).add(inds,1,'REPLACE')
   o.modifiers.new('Rig','ARMATURE').object=arm
   if lod==0 and country!=0:
    md=o.modifiers.new('Finish','SUBSURF');md.levels=1;md.render_levels=1
   B.context.view_layer.update()
   counts.append(len(o.evaluated_get(B.context.evaluated_depsgraph_get()).data.loop_triangles))
  if person and country==0:
   import vn_motion
   vn_motion.ground(arm,B.data.objects[name+'_LOD0'])
  elif person:fall(arm)
  B.ops.wm.save_as_mainfile(filepath=str(src/(name+'.blend')),compress=True,relative_remap=True)
  B.ops.export_scene.fbx(filepath=str(folder/(name+'.fbx')),apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim_use_all_actions=person,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=.02 if country==0 and kind!=1 else 1.,path_mode='RELATIVE',use_mesh_modifiers=True)
  report.append([name,counts])
 existing=dict(json.loads((src/'metrics.json').read_text())) if (src/'metrics.json').exists() else {}
 existing.update(dict(report))
 (src/'metrics.json').write_text(json.dumps([[k,existing[k]] for k in names if k in existing]))
# Keep the public batch command. Expand from the approved source after any VN refresh.
if int(args[1])>1:
 import runpy
 sys.argv[sys.argv.index('--')+1]=str(max(1,int(args[0])))
 runpy.run_path(str(root/'Tools/world_roster.py'),run_name='__main__')
