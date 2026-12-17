"""Author VN-13 terrain modules and packed mineral/grass noise for Unity in Blender.
Scale: one mesh unit = one intersection interval. Wind weights live in vertex alpha.
"""
import bpy as b, sys,random,math
from pathlib import Path
from mathutils import Vector as V
from math import sin,cos,pi,tau
import numpy as np
root=Path.cwd()
sys.path.insert(0,str(root/'Tools'))
import vn_surface as vs
b.ops.wm.read_factory_settings(use_empty=True)
b.context.preferences.filepaths.save_version=0
rng=np.random.default_rng(1329)
n=1024
a,c,d,e,f,g=[vs.noise(rng,n,i) for i in (5,16,36,90,180,435)]
h=.47*a+.27*c+.15*d+.098*e+.068*f+.039*g
seams=np.abs(np.sin(7*c+d+e*.5))
albedo=.5+.19*h+.084*d+.055*g+.026*rng.standard_normal((n,n))-.17*np.maximum(0,1-5*seams)
vs.write_texture(root/'Assets/Resources/Strata.png',np.stack((albedo,.5+.19*(h+f*.31+e*.48),.5+.17*(a+d*.29+g*.24)),axis=-1))
r=random.Random(1358)
U=r.uniform
Z=V((0,0,1))
def radial(a):return V((cos(a),sin(a),0))
def color(col,f=1,wind=0):
    return tuple(min(1,(v/255)**2.2*f) for v in bytes.fromhex(col))+(wind,)
def face(points,col,wind=None):
    m=len(verts)
    verts.extend(points)
    faces.append(list(range(m,m+len(points))))
    colors.extend([(*col[:3],w) for w in wind] if wind else [col]*len(points))
def stem(p,q,radius,col,n=5,w=0):
    axis=(q-p).normalized()
    u=axis.orthogonal().normalized()*radius
    v=axis.cross(u)
    ds=[u*cos(i*tau/n)+v*sin(i*tau/n) for i in range(n)]
    for i,d in enumerate(ds):
        e=ds[(i+1)%n]
        face([p+d,p+e,q+e,q+d],color(col,U(.77,1.2),w))
    face([q+d for d in ds],color(col,1.24,w))
def clump(p,height,count,reed=False):
    for j in range(count):
        t=j*2.399+U(-.3,.3)
        h=height*U(.52,1.13)
        aim=radial(t)
        x=aim.cross(Z)*h*(.083 if reed else .099)
        a=p+aim*h*.035
        m=p+(aim*.39+Z*(.14 if reed else .6))*h
        tip=p+(aim*U(.69,1.43)+Z*(U(-.49,.34) if reed else U(.31,1.1)))*h
        col=color(r.choice(('456531','629141','92aa44','a1b151','517835')),U(.74,1.13))
        w=.44 if reed else 0
        face([a,m-x,tip,m+x],col,[w,.68,1,.68])
def stone(p,width,height,grass=False):
    steps=7 if high else 6
    a=U(0,6)
    flow=radial(a)*height*U(.055,.18)
    shape=[radial(a+tau*i/steps)*U(.74,1.14) for i in range(steps)]
    rows=[(-.14,1.14),(.54,.98),(.67,1.01),(.91,.83),(1,.66)] if high else [(-.17,1.19),(.76,.93),(1,.69)]
    hue=r.choice(['716f5c','6b6b62','85816a','77756b'])
    for j,(t,size) in enumerate(rows):
        edge=p+flow*t+Z*height*t
        ring=[edge+v*width*size+Z*(height*.075*sin(i*2+a)) for i,v in enumerate(shape)]
        if j:
            for i in range(steps):
                face([old[i-1],old[i],ring[i],ring[i-1]],color(hue,U(.54,1.23)*(.7+t*.24)))
        old=ring
    for i in range(steps):
        face([ring[i-1],ring[i],edge],color(r.choice(('828a40','678443','728744')) if grass else '8f9279',U(.79,1.1)))
    if grass:clump(edge,width*.72,6)
def hill():
    n=24 if high else 15
    for j,(radius,h) in enumerate(((.69,-.045),(.565,.04),(.435,.177),(.32,.225),(.13,.23))):
        ring=[]
        for i in range(n):
            angle=tau*i/n
            notch=abs(sin(angle))
            k=U(.93,1.06) if j<3 else 1
            p=radial(angle)*radius*k+Z*(h+(U(-.028,.029) if j in (1,2) else 0))
            ring.append(p)
            if j==1 and notch<.93:stone(p-Z*.046,.12,U(.067,.168),True)
            if j==2 and notch<.95:clump(p,.07,8)
        if j:
            for i in range(n):
                face([old[i-1],old[i],ring[i],ring[i-1]],color('928058' if abs(cos(tau*i/n))*radius<.125 else '7c8c42',U(.78,1.21)))
        old=ring
    for i in range(n):face([ring[i-1],ring[i],Z*.23],color('928058'))
def peak():
    for i in range(17 if high else 10):
        p=radial(2.4*i)*(.42*(i/16)**.64)
        stone(p,.245 if i<5 else .153,U(.68,1.02)*(1-i*.052),i%3!=0)
    if high:
        for j in range(25):
            p=radial(2.4*j)*U(.35,.49)
            stone(p,.063,.086,j%3==0)
def grove():
    for j in range(13 if high else 8):
        axis=radial(2.4*j)
        p=axis*U(.369,.441)
        clump(p,.135,8)
        h=U(.41,.8)
        tip=p+axis*.092+Z*h
        stem(p-Z*.03,tip,.015,'677133')
        for i in range(5 if high else 3):
            t=1-i*.146
            node=p.lerp(tip,t)
            twig=node+radial(j+i*2.4)*.123+Z*.064
            if high:
                stem(node-Z*.008,node+Z*.009,.019,'a0a553')
                stem(node,twig,.006,'658042',4)
            clump(twig if high else node,.17,9 if high else 6,True)
def bank():
    for j in range(15 if high else 8):
        p=V((U(-.5,.5),U(-.084,.104),-.018))
        stone(p,U(.045,.148),U(.048,.142),j%3==0)
        clump(p,.104,7)
def meadow():
    for i in range(29 if high else 11):
        p=radial(i*2.4)*U(.315,.54)
        clump(p,.078,6)
        if high and i%5==0:stone(p,.048,.037)
def crossing():
    for q in (-1,1):
        def at(z):return V((q*.371,z,.173+.211*z*z))
        for i in range(5):
            z=(i-2)*.194
            stem(at(z)-Z*.214,at(z)+Z*.042,.023,'78563d',7)
            if high:
                stem(at(z)-Z*.02,at(z)+Z*.016,.029,'c8a775',7)
                stem(at(z)-Z*.102,at(z)-Z*.082,.027,'cea46f',7)
            if i:
                for y in (0,.094):
                    stem(at(z-.194)-Z*y,at(z)-Z*y,.016 if y==0 else .009,'bc925f',6)

def sack(p,a,w,d,h,col):
    axis=radial(a)
    side=radial(a+pi/2)
    for j,(z,t) in enumerate([(-.51,.68),(-.2,1),(.29,.96),(.48,.76)]):
        line=[]
        for i in range(8):
            theta=(i+.5)*tau/8
            def curve(x):return math.copysign(abs(x)**.45,x)
            line.append(p+.5*t*(axis*w*curve(cos(theta))+side*d*curve(sin(theta)))+Z*h*(z+U(-.049,.049)))
        if j:
            for i in range(8):face([old[i-1],old[i],line[i],line[i-1]],color(col,U(.68,.93)))
        old=line
    face(line,color(col))
def pit():
    count=15
    for j in range(count):
        a=j*tau/count
        u,v=radial(a),radial(a+tau/count)
        face([u*.29+.028*Z,v*.29+.028*Z,v*.405+.093*Z,u*.405+.093*Z],color('493225'))
        face([Z*.027,u*.31+.027*Z,v*.31+.027*Z],color('533827',U(.81,1.04)))
        face([u*.584-Z*.018,v*.584-Z*.018,v*.398+.091*Z,u*.398+.091*Z],color('74513a',U(.78,1.09)))
        if j%5:
            sack(u*.405+.104*Z,a+pi*.5,.184,.142,.104,r.choice(('978354','aa9264','957641')))
        if high:
            clump(u*.498+Z*.043,.096,7)
            stem(.319*u,.322*u+Z*.11,.015,'7a6140')
def bags():
    for i in range(3):
        for j in range(4-i%2):
            sack(V((.34-.023*i,(j-1.5+.5*(i%2))*.181,.039+.073*i)),pi/2+U(-.08,.08),.194,.151,.09,r.choice(('ab9767','a5956c','927a4e')))
    for j in range(8):clump(V((.437,.09*j-.32,0)),.13,5)
def wall():
    for j in range(4):
        for i in range(3):
            sack(V((.348,(i-1)*.234+.038*(j%2),.047+.091*j)),pi/2,.239,.166,.11,r.choice(('716954','877764','796c5f')))
    for i in range(7):
        clump(V((.41,i*.1-.3,.01)),.134,5)
    for q in (-1,1):
        stem(V((.349,q*.373,-.012)),V((.349,q*.373,.446)),.046,'684931')
def bridgewood():
    for i in range(14):
        y=(i-6.5)*.075
        sack(V((0,y,.042)),U(-.012,.012),U(.799,.842),.077,.049,r.choice(('a47149','89613c','876549')))
        if high:
            for q in (-1,1):stem(V((.298*q,y,.056)),V((.298*q,y,.072)),.011,'483621')
for high in (False,True):
    for fn in (hill,peak,grove,bank,meadow,crossing,pit,bags,wall,bridgewood):
        verts=[];faces=[];colors=[]
        fn()
        key=fn.__name__+('High' if high else 'Mid')
        mesh=b.data.meshes.new(key)
        mesh.from_pydata(verts,[],faces)
        assert not mesh.validate()
        layer=mesh.color_attributes.new(name='Tint',type='BYTE_COLOR',domain='POINT')
        layer.data.foreach_set('color',np.array(colors,dtype=np.float32).ravel())
        mesh.color_attributes.active_color_index=0
        obj=b.data.objects.new(key,mesh)
        b.context.collection.objects.link(obj)
        print(key,len(mesh.loop_triangles))
# Origin-aligned modules for Unity. Collections toggle the inspection layers in Blender.
b.ops.export_scene.fbx(filepath=str(root/'Assets/Resources/Karst.fbx'),apply_scale_options='FBX_SCALE_ALL',bake_anim=False,colors_type='LINEAR',use_triangles=True)
for i,obj in enumerate(sorted(b.context.scene.objects,key=lambda x:x.name)):
    obj.location=((i//2)*1.6,2*(i%2),0)
    obj.color=(.43,.55,.28,1)
b.context.scene.display.shading.color_type='VERTEX'
b.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Highlands/Karst.blend'),compress=True)
