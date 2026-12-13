"""VN-05. Local +Y follows bone length (up), +Z points towards the face."""
from math import pi, sin, cos, exp, sqrt
from mathutils import Vector
from mathutils.bvhtree import BVHTree

DIGITS = (('Index',-.188,.869,.083),('Middle',-.166,.863,.087),
          ('Ring',-.144,.864,.08),('Little',-.124,.871,.067))

def controls(arm):
    def joint(name,xyz,parent,size=.018):
        bone=arm.edit_bones.new(name)
        bone.head=xyz
        bone.tail=Vector(xyz)+Vector((0,0,size))
        bone.parent=arm.edit_bones[parent]
    from vn_pose import REST, PALM
    joint('Carry',REST,'Body')
    joint('CarryFx',REST+Vector((0,-.657,.072)),'Carry')
    joint('CastFx',Vector((.233,-.115,.944))+PALM['R'],'WristR')
    joint('Blink',(0,-.089,1.669),'Head')
    joint('Gaze',(0,-.092,1.669),'Blink')
    joint('Jaw',(0,-.011,1.646),'Head')
    for tag,q in (('L',-1),('R',1)):
        joint('Brow'+tag,(q*.032,-.091,1.684),'Head')
        joint('Smile'+tag,(q*.024,-.093,1.605),'Head')
        joint('Cheek'+tag,(q*.04,-.075,1.64),'Head')
        joint('Clavicle'+tag,(q*.11,0,1.454),'Body',.066)
        arm.edit_bones['Arm'+tag].parent=arm.edit_bones['Clavicle'+tag]
        joint('Crease'+tag,(q*.245,-.025,1.171),'Arm'+tag,.033)
        joint('Cuff'+tag,(q*.109,0,.281),'Leg'+tag,.039)
        joint('Thumb'+tag,(q*.218,-.177,.918),'Wrist'+tag,.029)
        for name,y,z,length in DIGITS:
            joint(name+tag,(q*.233,y,z),'Wrist'+tag,.024)
            joint(name+'Tip'+tag,(q*.232,y,z-length*.46),name+tag)

def occlusion(mesh,lod):
    """Bake soft contact shading into vertex alpha. RGB remains white."""
    layer=mesh.color_attributes.new(name="Contact",type='BYTE_COLOR',domain='POINT')
    mesh.color_attributes.active_color_index=0
    if lod==2:
        layer.data.foreach_set("color",[1.]*(len(mesh.vertices)*4))
        return
    tree=BVHTree.FromPolygons([v.co for v in mesh.vertices],[p.vertices[:] for p in mesh.polygons])
    count=22 if lod==0 else 10
    directions=[]
    for i in range(count):
        angle=i*2.399963
        u=(i+.5)/count
        directions.append(Vector((sqrt(u)*cos(angle),sqrt(u)*sin(angle),sqrt(1-u))))
    colors=[]
    for v in mesh.vertices:
        n=v.normal.normalized()
        tangent=n.orthogonal().normalized()
        bitangent=n.cross(tangent)
        origin=v.co+n*.00052
        total=0
        reach=.024 if v.co.z>1.55 else .088
        for d in directions:
            dist=tree.ray_cast(origin,tangent*d.x+bitangent*d.y+n*d.z,reach)[3]
            if dist is not None:
                total+=1-dist/reach
        colors.extend((1,1,1,max(.18,1-1.05*total/count)))
    layer.data.foreach_set('color',colors)

def glove(s,q,tag):
    # Continuous finger tubes with knuckle bulges, creased joints and tapered ends.
    x=q*.233
    leather={0:12,2:8,3:13,4:3}[s.kind]
    s.anchor='Wrist'+tag
    s.loft([(.848,.042,.072,x,-.156),(.859,.049,.091,x,-.155),
            (.878,.056,.097,x,-.154),(.899,.061,.092,x,-.146),
            (.926,.061,.082,x,-.127),(.951,.064,.078,x,-.115)],leather,n=12 if s.mid else 8,power=.67)
    if not s.mid:
        s.loft([(.796,.021,.055,q*.201,-.159),(.832,.042,.086,q*.227,-.157),
                (.871,.053,.083,x,-.151)],2,n=7)
        return
    s.solid((q*.259,-.151,.892),(.013,.075,.058),3 if s.kind==4 else 13,(-.26,0,0),cut=.46,bevel=.56)
    if s.near:
        for i in range(3):
            s.rod((q*.266,-.173+i*.019,.879),(q*.266,-.163+i*.019,.904),.0045,14,5)
    for j,(name,y,z,length) in enumerate(DIGITS):
        s.anchor=name+tag
        w=(.021,.022,.020,.017)[j]
        rows=[]
        for t,h in [(1,.41),(.955,.78),(.84,.91),(.67,.85),(.53,.91),(.46,1.03),(.35,.91),(.16,1.02),(0,1.08),(-.12,.96)]:
            rows.append((z-t*length,w*h,w*h*.93,q*(.233-.007*t*t),y+(j-1.5)*.0018*t))
        s.loft(rows,2,n=8 if s.near else 6,power=.81,colors=(1,2,leather,1,leather,leather,2,leather,leather))
        if s.near:
            s.solid((q*.243,y,z+.003),(.012,w*.88,.021),3,cut=.48,bevel=.34)
    s.anchor='Thumb'+tag
    s.loft([(.849,.014,.012,q*.199,-.208),(.855,.022,.021,q*.201,-.208),
            (.871,.025,.024,q*.203,-.206),(.885,.026,.026,q*.206,-.202),
            (.899,.03,.034,q*.211,-.19),(.917,.032,.04,q*.221,-.171),
            (.925,.023,.025,q*.23,-.16)],2,n=9,power=.84,colors=[1,2,leather,2,leather,leather])

def expression(pose,kind,engage,look,blink,voice,breath):
    # The eyes acquire a direction before the head. Side-specific tension
    # keeps a raised brow or a pulled mouth corner asymmetric.
    firm={0:1.,2:.78,3:.23,4:.51}[kind]
    pose('Blink',blink=max(.045,(1-.29*engage*firm)*(1-.968*blink)))
    pose('Gaze',loc=(.00275*look,.00057*breath,0))
    pose('Jaw',-3.85*voice,loc=(0,-.00036*(1+breath),.00048*engage))
    for tag,q in (('L',-1),('R',1)):
        up=engage*(.0048-.009*firm+.0021*q)+.00093*breath
        pose('Brow'+tag,z=-q*engage*(5.1+firm),loc=(-q*.0022*engage,up,.0015*engage))
        corner=engage*(.008-.011*firm+q*.0015)
        pose('Smile'+tag,loc=(q*(.002*engage-.0028*voice),corner-.0018*voice,.0008*voice))
        pose('Cheek'+tag,loc=(0,.0027*engage+.0004*breath,.0018*engage))

def gestures(pose,tag,q,lift,flex,grip,phase,step):
    pose('Clavicle'+tag,0,0,q*lift*2,loc=(0,lift*.018+.002*sin(phase),lift*.019))
    lag=sin(phase-.78+.24*q)
    pose('Crease'+tag,-flex*.43+1.8*lag,loc=(q*.002*lag,.006*lift+.003*lag,.008*lift),blink=1-.23*lift+.024*lag)
    pose('Cuff'+tag,x=2.7*step,loc=(.002*q*lag,.005*step+.002*lag,.003*sin(phase-.61)))
    pose('Thumb'+tag,-3+grip*12,-q*(6+grip*18),q*(3-7*grip))
    for j,(name,_,_,_) in enumerate(DIGITS):
        curl=grip*(.79+.069*j)+.034*sin(phase-.4*j)
        pose(name+tag,(j-1.5)*2.35*(1-grip),0,-q*(2+35*curl))
        pose(name+'Tip'+tag,0,0,-q*(4+54*curl))
