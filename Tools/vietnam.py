"""Lac Hong / Vietnam review set. Independent skinned geometry, atlas and silhouette per role."""
from math import radians as rad, sin, cos, pi, tau
from mathutils import Vector, Euler
import bpy
import numpy as np

# 8 x 4 cells. Values are artist sRGB swatches, in bottom-to-top order.
BLACK,SEAM,RUBBER,STEEL,EDGE,CHROME,GLASS,ICE=range(8)
SHADOW,OLIVE,SAGE,LIME,WARM,WEB,TAN,KHAKI=range(8,16)
HAIR,SHADE,SKIN,CHEEK,LIP,LINEN,RED,GOLD=range(16,24)
SLATE,HULL,PALE,AMBER,RUST,CAMO,BLUE,STRIPE=range(24,32)
swatches="""0c1317 19262a 2f3939 485356 859496 c3ccc4 103444 80e7ea
1f3028 3a5140 627655 939e74 494737 686348 94825d bfa477
19191b 945637 bf8055 d9956b 8a463c e1d9be b72724 f3bd48
273b43 486464 86968a ed8724 623a26 576a43 376780 f5e3aa""".split()

def atlas(path):
    # Repeatable procedural weave, oxide flecking, broken camo patches and brushed panels.
    out=bpy.data.images.new('DongSon',width=1024,height=512,alpha=False)
    data=np.ones((512,1024,4),dtype=np.float32)
    rng=np.random.default_rng(1076)
    v,u=np.mgrid[0:128,0:128]
    for c,key in enumerate(swatches):
        color=np.array(list(bytes.fromhex(key)))/255
        noise=rng.normal(0,.019,(128,128))
        noise+=rng.normal(0,.016,(16,16)).repeat(8,0).repeat(8,1)
        if c in (CAMO,OLIVE,HULL):
            mottled=np.sin(u*.135+np.sin(v*.22))+np.cos(v*.24+u*.06)+np.sin((u+v)*.38)
            noise+=np.where(mottled>.98,.058,np.where(mottled<-.9,-.063,0))
        if c in (SHADOW,SAGE,WEB,WARM,TAN):
            noise+=.022*np.sin(2.07*(u+v))+.011*np.sin(1.48*(u-v))
        if c in (STEEL,EDGE,CHROME,SLATE,HULL):
            noise+=rng.normal(0,.021,(128,1))+.18*(rng.random((128,128))>.987)
        if c==GLASS:
            noise+=.16*np.exp(-((u+v-109)/15)**2)
        if c in (SKIN,CHEEK,SHADE,LIP):noise*=.44
        y,x=divmod(c,8)
        data[y*128:y*128+128,x*128:x*128+128,:3]=np.clip(color+noise[:,:,None],0,1)
    out.pixels.foreach_set(data.ravel())
    out.filepath_raw=str(path)
    out.file_format='PNG'
    out.save()
    bpy.data.images.remove(out)

class Sculpt:
    def __init__(self,lod,kind):
        self.v,self.f,self.c,self.smooth,self.bones=[],[],[],[],{}
        self.lod=lod
        self.kind=kind
        self.near=lod==0
        self.mid=lod<2
        self.anchor='Root'
        self.n=(24,12,8)[lod]

    def face(self,indices,mat,smooth=False):
        self.f.append(indices)
        self.c.append(mat)
        self.smooth.append(smooth)

    def bands(self,rings,mat,smooth=False,colors=()):
        start=len(self.v)
        n=len(rings[0])
        for j,ring in enumerate(rings):
            assert len(ring)==n
            k=len(self.v)
            self.v.extend(ring)
            self.bones.setdefault(self.anchor,[]).extend(range(k,k+n))
            if j:
                for i in range(n):
                    a=k+i
                    b=k+(i+1)%n
                    self.face([a-n,b-n,b,a],colors[j-1] if j<=len(colors) else mat,smooth)
        self.face(list(reversed(range(start,start+n))),mat)
        self.face(list(range(k,k+n)),mat)

    def loft(self,levels,mat,n=0,power=1,colors=(),smooth=True):
        # Cross-sections (z, full width, depth, optional x/y offset).
        rings=[]
        n=n or self.n
        def curve(x):return (-1 if x<0 else 1)*abs(x)**power
        for level in levels:
            z,w,d,x,y=(*level,0,0)[:5]
            rings.append([Vector((x+w*.5*curve(cos(tau*i/n)),y+d*.5*curve(sin(tau*i/n)),z)) for i in range(n)])
        self.bands(rings,mat,smooth,colors)

    def solid(self,pos,size,mat,rot=(0,0,0),cut=.23,rounds=0,bevel=.10,trim=None):
        x,y,z=[d*.5 for d in size]
        center=Vector(pos)
        M=Euler(rot).to_matrix()
        if rounds:
            line=[(cos(tau*i/rounds),sin(tau*i/rounds)) for i in range(rounds)]
        elif not self.mid or cut==0:
            line=[(-1,-1),(1,-1),(1,1),(-1,1)]
        else:
            l=1-cut
            line=[(-l,-1),(l,-1),(1,-l),(1,l),(l,1),(-l,1),(-1,l),(-1,-l)]
        b=min(x,y,z)*bevel
        rows=[(x,y,-z),(x,y,z)]
        colors=[]
        if self.near and b>0:
            rows=[(x-b,y-b,-z),(x,y,-z+b),(x,y,z-b),(x-b,y-b,z)]
            if trim!=None:colors=[mat,mat,trim]
        self.bands([[center+M@Vector((a*w,b*d,h)) for a,b in line] for w,d,h in rows],mat,bool(rounds),colors)

    def ball(self,p,size,mat,n=0):
        x,y,z=p
        w,d,h=size
        k=(11,5,3)[self.lod]
        data=[]
        for j in range(k+1):
            angle=pi*(j/k-.5)*.94
            data.append((z+.5*h*sin(angle),w*cos(angle),d*cos(angle),x,y))
        self.loft(data,mat,n)

    def rod(self,a,b,diam,mat,n=7):
        p,q=Vector(a),Vector(b)
        self.solid((p+q)*.5,(diam,diam,(q-p).length),mat,(q-p).to_track_quat('Z','Y').to_euler(),rounds=n,bevel=0)

    def prism(self,points,z,h,mat,edge=None):
        if sum(x*b-y*a for (x,y),(a,b) in zip(points,points[1:]+points[:1]))<0:
            points=points[::-1]
        ax=sum(p[0] for p in points)/len(points)
        ay=sum(p[1] for p in points)/len(points)
        heights=[(z-h*.5,1),(z+h*.5,1)]
        if edge!=None and self.mid:heights=[(z-h*.5,1),(z+h*.25,1),(z+h*.5,.94)]
        self.bands([[Vector((ax+(x-ax)*f,ay+(y-ay)*f,c)) for x,y in points] for c,f in heights],mat,False,[mat,edge])

    def star(self,p,r,mat=GOLD,front=False):
        x,y,z=p
        pts=[(sin(i*pi/5)*r*(.43 if i%2 else 1),cos(i*pi/5)*r*(.43 if i%2 else 1)) for i in range(10)]
        i=len(self.v)
        self.prism(pts,0,.003,mat)
        M=Euler((pi*.5,0,0)).to_matrix()
        for k in range(i,len(self.v)):
            self.v[k]=Vector(p)+(M@self.v[k] if front else self.v[k])

    def patch(self,x,y,z,w,h):
        self.solid((x,y,z),(w,.012,h),RED,bevel=0)
        self.star((x,y-.007,z),h*.446,front=True)

    def human(self):
        B,L,O=self.solid,self.loft,self.ball
        k=self.kind
        officer=k==0
        militia=k==3
        engineer=k==4
        coat={0:OLIVE,2:CAMO,3:WARM,4:SAGE}[k]
        plate={0:SAGE,2:OLIVE,3:WEB,4:SLATE}[k]
        accent=AMBER if engineer else RED
        L([(.838,.265,.186),(.921,.336,.235),(.986,.281,.195),(1.027,.238,.165)],coat,power=.72)
        B((0,-.008,.999),(.358,.252,.079),SEAM)
        B((0,-.142,1.002),(.084,.026,.051),GOLD if officer else STEEL)
        self.anchor='Body'
        L([(.97,.327,.233),(1.093,.302,.235),(1.225,.368,.251),(1.369,.415,.272),(1.453,.414,.211),(1.501,.285,.185),(1.524,.143,.137)],coat,power=.72)
        # Raised collar and load-bearing fabric layers.
        L([(1.46,.241,.205),(1.514,.194,.169),(1.548,.165,.155)],RED if militia else SHADOW)
        if not officer:
            L([(1.055,.342,.279),(1.103,.373,.306),(1.335,.414,.325),(1.415,.369,.291),(1.456,.27,.244)],plate,power=.51,colors=[SHADOW,plate,plate,SAGE])
            B((0,-.156,1.32),(.293,.046,.172),plate,cut=.34,trim=EDGE)
            B((0,.204,1.274),(.328,.195,.414),WEB if militia else SHADOW)
            if self.mid:
                B((0,.303,1.256),(.269,.057,.253),coat)
                B((0,.331,1.278),(.245,.032,.064),WEB)
                B((0,.233,1.476),(.322,.142,.141),coat)
                for j in range(4):
                    x=(j-1.5)*.081
                    B((x,-.166,1.136),(.078,.071,.151),WEB if j%2 else OLIVE)
                    B((x,-.203,1.169),(.071,.017,.044),TAN)
                    B((x,-.215,1.155),(.021,.012,.024),SEAM)
                self.patch(.056,-.185,1.361,.087,.052)
                for i in range(3):
                    B((-.075,-.183,1.277+i*.032),(.106,.012,.013),SHADOW,bevel=0)
                if engineer:
                    for j in range(3):
                        B((-.071+.069*j,-.19,1.26),(.039,.019,.027),AMBER,(0,-.42,0))
                    B((0,.34,1.344),(.186,.015,.025),AMBER)
        elif self.mid:
            B((0,-.126,1.24),(.018,.024,.399),SHADOW)
            for j in range(5):O((0,-.142,1.096+.07*j),(.021,.014,.021),GOLD,8)
            for j,col in enumerate((RED,GOLD,BLUE)):
                B((.065+j*.024,-.158,1.38),(.023,.017,.042),col)
                O((.065+j*.024,-.17,1.351),(.021,.009,.022),GOLD,8)
        for q,tag in [(-1,'L'),(1,'R')]:
            self.anchor='Body'
            if self.mid:
                if officer:
                    B((q*.094,-.125,1.277),(.133,.036,.115),OLIVE)
                    B((q*.094,-.144,1.315),(.123,.019,.029),SAGE)
                    B((q*.144,0,1.488),(.152,.114,.032),RED,(0,q*.21,0))
                    B((q*.144,-.008,1.502),(.121,.073,.018),GOLD,(0,q*.21,0))
                    B((q*.074,-.105,1.454),(.115,.043,.054),SHADOW,(0,-q*.69,0))
                else:
                    B((q*.14,-.105,1.429),(.061,.083,.173),SHADOW,(.47,-q*.1,0))
                    B((q*.143,-.152,1.398),(.052,.028,.057),EDGE)
                    B((q*.089,.311,1.295),(.031,.057,.361),SEAM)
                B((q*.167,-.034,1.023),(.084,.139,.123),WEB)
            self.anchor='Thigh'+tag
            x=.1*q
            L([(.474,.128,.149,x,-.026),(.555,.151,.156,x,-.02),(.627,.161,.18,x,-.005),(.726,.186,.209,x),(.853,.191,.224,.086*q),(.947,.157,.194,.082*q)],coat,power=.84)
            if self.mid:
                B((q*.185,.017,.74),(.066,.139,.157),plate)
                B((q*.215,.018,.782),(.021,.143,.052),WEB)
                B((x,0,.64),(.17,.19,.043),SEAM if not officer else SHADOW,rounds=10)
            self.anchor='Leg'+tag
            x=q*.117
            L([(.178,.099,.107,x,.01),(.276,.131,.151,x,.011),(.373,.144,.162,x,.004),(.465,.133,.143,x,-.016),(.545,.13,.121,x,-.019)],coat,power=.87)
            if not officer:
                B((x,-.083,.501),(.134,.08,.16),RUBBER,cut=.43)
                if self.mid:B((x,-.119,.508),(.103,.027,.111),plate,cut=.46,trim=EDGE)
            L([(.014,.126,.263,x,-.047),(.072,.136,.259,x,-.048),(.106,.13,.206,x,-.025),(.143,.124,.147,x,.007),(.233,.131,.152,x,.009)],SEAM,power=.57)
            B((x,-.049,.022),(.141,.278,.044),BLACK)
            if self.mid:
                B((x,-.136,.072),(.139,.113,.063),RUBBER)
                for i in range(4):B((x,-.071,.119+i*.024),(.078,.022,.01),STEEL,bevel=0)
            self.anchor='Arm'+tag
            x=q*.237
            L([(1.13,.105,.121,x,.002),(1.224,.13,.137,x),(1.336,.144,.163,x),(1.425,.157,.156,x),(1.477,.125,.145,.219*q),(1.498,.051,.097,.215*q)],coat)
            B((x,0,1.344),(.162,.181,.053),accent,rounds=10)
            if not officer:
                B((q*.254,.002,1.424),(.148,.191,.145),plate,(0,-q*.26,0),cut=.42,trim=SAGE)
            self.anchor='Hand'+tag
            L([(.929,.093,.099,x,-.127),(1.024,.111,.118,x,-.088),(1.138,.122,.139,x,-.017),(1.205,.117,.126,x,.0)],coat)
            B((x,-.124,.941),(.109,.129,.061),BLACK,(-.397,0,0),rounds=10)
            if self.mid:
                B((q*.268,-.068,1.06),(.069,.124,.152),plate,(-.46,0,0))
                B((q*.267,-.175,.942),(.062,.039,.037),STEEL)
            O((x,-.154,.89),(.098,.105,.118),RUBBER)
            if self.mid:
                for i in range(4):B((x,-.193+i*.022,.855),(.072,.024,.065),SEAM,(-.24,.25*q,0))
                O((x-q*.033,-.199,.899),(.045,.047,.076),SEAM,8)
            if self.near:
                self.anchor='Leg'+tag
                for j in range(5):
                    B((q*.117,-.139+.045*j,.016),(.146,.026,.026),RUBBER,cut=0,bevel=0)
                L([(.224,.13,.147,q*.117,.01),(.238,.144,.158,q*.117,.011),(.262,.131,.15,q*.117,.008)],SHADOW)
                self.anchor='Thigh'+tag
                for j in range(2):
                    B((q*.218,.016+j*.054,.723),(.034,.032,.081),TAN,cut=.43)
                self.anchor='Arm'+tag
                if not officer:
                    B((q*.291,-.061,1.436),(.078,.112,.113),SAGE,(0,-q*.27,q*.21),cut=.38)
                    B((q*.27,-.119,1.428),(.067,.018,.039),accent,(0,-q*.27,q*.21))
                    for i in range(2):
                        B((q*.269,-.125,1.417+i*.022),(.047,.012,.008),GOLD,bevel=0)
                self.anchor='Body'
                O((q*.093,-.156 if officer else -.212,1.307 if officer else 1.177),(.014,.012,.014),GOLD if officer else STEEL,6)
                B((q*.111,.109,1.384),(.042,.061,.189),SHADOW)
                self.anchor='Hand'+tag
                for j in range(3):
                    B((q*.298,-.069-.014*j,1.089-.029*j),(.017,.092,.018),SHADOW,(-.46,0,0),bevel=0)
        self.head()

    def head(self):
        self.anchor='Head'
        B,L,O=self.solid,self.loft,self.ball
        k=self.kind
        L([(1.494,.116,.115),(1.609,.128,.119)],SHADE)
        L([(1.56,.069,.074,0,-.053),(1.58,.126,.133,0,-.031),
           (1.62,.158,.173,0,-.012),(1.666,.169,.194,0,-.004),
           (1.69,.17,.195),(1.717,.173,.209),
           (1.76,.169,.194,0,.004),(1.749,.13,.157,0,.009),(1.765,.06,.086)],SKIN,power=.82)
        L([(1.65,.163,.112,0,.054),(1.71,.183,.164,0,.039),(1.773,.18,.192,0,.008),
           (1.781,.124,.156),(1.787,.037,.059)],HAIR)
        L([(1.63,.026,.016,0,-.105),(1.641,.039,.036,0,-.112),
           (1.662,.025,.032,0,-.104),(1.698,.021,.014,0,-.098)],SKIN,n=8)
        if self.mid:
            O((0,-.103,1.609),(.066,.012,.009),LIP,10)
            O((0,-.103,1.601),(.048,.01,.01),CHEEK,8)
            for q in [-1,1]:
                O((q*.084,.0,1.642),(.033,.042,.067),SKIN,10)
                O((q*.034,-.092,1.67),(.046,.013,.018),SHADE,10)
                O((q*.033,-.098,1.672),(.034,.009,.009),LINEN,8)
                O((q*.032,-.102,1.672),(.011,.007,.011),HAIR,8)
                B((q*.036,-.099,1.689),(.045,.008,.009),HAIR,(0,-q*.135,-q*.21),bevel=0)
                if k!=0:
                    self.rod((q*.092,.003,1.716),(q*.075,-.021,1.607),.016,SHADOW)
                    self.rod((q*.075,-.021,1.607),(q*.039,-.074,1.567),.014,SHADOW)
        if k==0:
            L([(1.715,.187,.224),(1.761,.2,.229),(1.799,.251,.268,0,-.012),(1.813,.216,.249,0,-.012)],OLIVE,colors=[BLACK,OLIVE,SAGE])
            B((0,-.097,1.711),(.184,.135,.022),BLACK,(.145,0,0),rounds=self.n)
            if self.mid:B((0,-.106,1.736),(.157,.022,.009),GOLD)
        elif k==3:
            L([(1.723,.23,.264),(1.781,.21,.214),(1.808,.169,.191)],WEB,power=.62)
            L([(1.697,.332,.354),(1.711,.33,.352),(1.738,.214,.255)],OLIVE,colors=[SHADOW,SAGE])
        else:
            col=AMBER if k==4 else CAMO
            L([(1.691,.213,.23,0,.019),(1.72,.232,.264),(1.774,.219,.251),(1.821,.172,.19),(1.845,.077,.085)],col,colors=[SHADOW,col,col,col])
            if self.mid:
                for q in [-1,1]:
                    B((q*.094,.003,1.679),(.047,.092,.117),RUBBER,cut=.38)
                    B((q*.118,.003,1.679),(.025,.074,.081),SAGE)
                B((0,-.013,1.831),(.038,.127,.033),SHADOW)
                self.rod((.112,-.023,1.645),(.068,-.123,1.602),.009,BLACK)
                O((.064,-.123,1.602),(.031,.02,.017),STEEL,7)
            if k==4:
                B((0,-.095,1.673),(.187,.045,.064),BLACK)
                for q in [-1,1]:
                    B((q*.044,-.117,1.675),(.079,.023,.043),GLASS,(0,0,-q*.21),trim=ICE)
                    if self.mid:B((q*.041,-.13,1.683),(.048,.006,.006),ICE,(0,0,-q*.21),bevel=0)
        if self.near:
            for q in (-1,1):
                O((q*.087,-.011,1.645),(.027,.028,.039),SHADE,8)
                O((q*.031,-.105,1.674),(.004,.003,.004),LINEN,7)
                if k in [2,4]:
                    B((q*.13,0,1.685),(.016,.054,.042),STEEL,cut=.42)
                    self.rod((q*.08,.015,1.807),(q*.081,-.077,1.78),.014,WEB)
        if self.mid:
            y={0:-.131,2:-.13,3:-.13,4:-.13}[k]
            B((0,y,1.764),(.05,.021,.048),RED)
            self.star((0,y-.012,1.765),.022,front=True)

    def tracks(self):
        B,L,P=self.solid,self.loft,self.prism
        k=self.kind
        L([(.155,1.021,1.94),(.315,1.338,2.19),(.556,1.39,2.22),(.732,1.223,1.872,0,.057)],OLIVE,n=8,power=.4,smooth=False,colors=[RUBBER,SHADOW,CAMO])
        B((0,-.94,.579),(.899,.339,.182),SAGE,(.404,0,0),trim=LIME)
        B((0,-1.062,.409),(.826,.132,.16),SEAM)
        for s in [-1,1]:
            x=s*.615
            B((x,0,.265),(.356,2.128,.49),BLACK,cut=.34)
            B((x,0,.576),(.389,2.275,.146),OLIVE,trim=SAGE)
            B((x,-1.1,.548),(.312,.103,.139),SEAM)
            B((x,-1.156,.568),(.18,.028,.051),ICE)
            B((x,1.125,.55),(.191,.052,.061),RED)
            if not self.mid:
                for j in range(6):
                    B((s*.799,-.868+.345*j,.229),(.31,.31,.065),STEEL,(0,pi/2,0),rounds=8)
                B((s*.789,0,.511),(.105,2.11,.196),SAGE)
            if self.mid:
                for j in range(6):
                    y=-.875+j*.35
                    for off,d,w,col in [(0,.344,.211,RUBBER),(.081,.265,.092,OLIVE),(.132,.119,.031,STEEL)]:
                        B((s*(.716+off),y,.242),(d,d,w),col,(0,pi/2,0),rounds=self.n,trim=EDGE)
                    if self.near:
                        for i in range(5):
                            t=i*tau/5
                            B((s*.851,y+.093*cos(t),.242+.093*sin(t)),(.018,.026,.026),EDGE,cut=0,bevel=0)
                for j in range(5):
                    y=-.858+j*.429
                    B((s*.789,y,.526),(.132,.404,.242),SAGE if j%3 else CAMO,(0,-s*.184,0),trim=LIME)
                    B((s*.846,y,.577),(.035,.291,.025),SHADOW)
                B((s*.769,-.62,.647),(.056,.274,.025),GOLD)
                if self.near:
                    for j in range(19):
                        y=-1.026+j*.114
                        B((s*.65,y,.038),(.397,.101,.069),RUBBER,cut=0)
                    for j in range(5):
                        B((s*.614,-1.086,.092+.08*j),(.347,.069,.061),RUBBER)
                    for j in range(9):
                        B((s*.304,.605+j*.043,.748),(.318,.026,.039),STEEL,cut=0)
        B((0,.024,.747),(1.045,1.045,.126),SEAM,rounds=self.n)
        if k==5:
            L([(.785,1.138,1.411,0,.073),(.934,1.233,1.581,0,.086),(1.154,.949,1.196,0,.175),(1.209,.772,.999,0,.207)],CAMO,power=.49,n=10,smooth=False,colors=[SHADOW,CAMO,SAGE])
            B((0,-.572,.965),(.407,.423,.309),STEEL,cut=.38)
            B((0,-1.154,.993),(.169,1.192,.163),OLIVE,trim=LIME)
            B((0,-1.711,.999),(.204,.309,.201),SLATE)
            B((0,-1.868,1),(.128,.014,.083),ICE)
            B((-.194,.299,1.228),(.376,.376,.091),OLIVE,rounds=self.n,trim=LIME)
            for s in [-1,1]:
                B((s*.481,-.205,.971),(.264,.677,.232),OLIVE,(0,s*.19,s*.186),trim=SAGE)
                if self.mid:B((.651*s,.14,.95),(.152,.659,.192),WEB)
            if self.mid:self.star((.151,.148,1.211),.124)
        elif k==6:
            B((0,.112,.947),(.992,1.324,.367),SAGE,cut=.45)
            for s in [-1,1]:
                B((s*.361,-.164,1.138),(.289,1.283,.416),OLIVE,(.19,0,0),trim=LIME)
                B((s*.36,-.604,1.311),(.21,.123,.269),AMBER,(-.19,0,0))
            B((0,-.532,1.441),(.421,2.12,.338),SLATE,(-.431,0,0),trim=EDGE)
            B((0,-.444,1.462),(.482,1.208,.417),CAMO,(-.431,0,0),trim=SAGE)
            for i in range(4):
                B((0,-1.16-i*.091,1.731+i*.042),(.47,.061,.365),EDGE if i==3 else SEAM,(-.431,0,0))
        elif k==7:
            L([(.78,.931,1.227),(.962,1.019,1.236),(1.17,.813,.936)],OLIVE,power=.46,n=8,smooth=False)
            B((0,.101,1.257),(.351,.356,.332),STEEL)
            B((0,.077,1.509),(1.116,.221,.586),SLATE,(-.219,0,0),trim=EDGE)
            B((0,-.036,1.534),(.994,.055,.461),GLASS,(-.219,0,0))
            if self.mid:
                for i in range(7):
                    B(((i-3)*.131,-.065,1.535),(.021,.027,.399),BLUE,(-.219,0,0))
                for i in [-1,0,1]:
                    B((0,-.077+i*.032,1.533+i*.13),(.947,.022,.016),ICE,(-.219,0,0))
            for s in [-1,1]:
                B((s*.49,-.425,1.02),(.26,.776,.209),CAMO,(-.35,0,0))
        else:
            for s in [-1,1]:
                x=s*.321
                B((x,.01,1.216),(.562,1.668,.513),SHADOW,(-.471,0,0))
                B((x,-.139,1.294),(.598,1.159,.557),CAMO,(-.471,0,0),trim=SAGE)
                B((x,-.729,1.594),(.555,.104,.538),AMBER,(-.471,0,0))
                for i in [-1,1]:
                    for j in [-1,1]:
                        B((x+.123*i,-.793+j*.055,1.626+j*.107),(.211,.211,.082),SLATE,(1.10,0,0),rounds=8,trim=EDGE)
        if self.near:
            for s in [-1,1]:
                for j in range(5):
                    y=j*.429-.858
                    for side in (-1,1):
                        B((s*.856,y+side*.125,.501),(.034,.043,.043),STEEL,(0,pi/2,0),rounds=6,bevel=0)
                B((s*.541,-.75,.653),(.108,.409,.048),STEEL)
                for j in range(4):
                    B((s*.539,-.864+j*.071,.679),(.077,.033,.016),RUBBER,cut=0,bevel=0)
                self.rod((s*.349,-.962,.675),(s*.35,-.836,.739),.028,EDGE)
                B((s*.643,1.033,.414),(.266,.156,.082),STEEL)
        if self.mid:
            self.patch(.0,-1.136,.411,.225,.125)
            for s in [-1,1]:
                for i in range(3):
                    B((.284*s,-1.135,.379+i*.034),(.238,.022,.017),EDGE,bevel=0)
                self.rod((s*.39,.787,.637),(s*.408,.896,1.363),.018,BLACK)
                if self.near:
                    for j in range(6):
                        B((s*.473,-.767+j*.266,.665),(.049,.061,.029),EDGE,rounds=6,bevel=0)

    def jet(self):
        B,P,L=self.solid,self.prism,self.loft
        # Longitudinal fuselage sections.
        sections=[(-1.95,.024,.026,.401),(-1.57,.214,.203,.412),(-.961,.409,.381,.46),(-.441,.583,.427,.474),(.214,.67,.357,.441),(1.011,.612,.314,.426),(1.394,.479,.243,.421)]
        n=self.n
        self.bands([[Vector((.5*w*cos(i*tau/n),y,z-.5*h*sin(i*tau/n))) for i in range(n)] for y,w,h,z in sections],SAGE,True,[SLATE,HULL,PALE,HULL,SAGE,STEEL])
        self.ball((0,-.674,.604),(.348,1.107,.321),SEAM)
        self.ball((0,-.695,.635),(.307,1.004,.339),GLASS)
        if self.mid:
            B((0,-.525,.688),(.319,.039,.209),HULL,cut=.41)
            B((-.05,-.806,.774),(.084,.287,.019),BLUE,(-.117,0,.07))
        for s in [-1,1]:
            P([(s*.144,-.879),(s*1.521,.739),(s*1.571,.988),(s*.23,.751)],.435,.124,HULL,EDGE)
            P([(s*.212,-.69),(s*.814,.29),(s*.226,.711)],.495,.06,SAGE,PALE)
            P([(s*.157,.886),(s*.998,1.457),(s*.999,1.619),(s*.211,1.47)],.449,.087,SLATE,EDGE)
            B((s*.287,.444,.364),(.394,.41,1.823),HULL,(pi/2,0,0),rounds=n,trim=EDGE)
            B((s*.287,-.474,.364),(.312,.328,.063),SEAM,(pi/2,0,0),rounds=n)
            B((s*.288,1.353,.37),(.345,.341,.333),STEEL,(pi/2,0,0),rounds=n)
            B((s*.288,1.519,.37),(.278,.278,.039),GLASS,(pi/2,0,0),rounds=n)
            L([(.476,.082,.875,s*.354,.929),(.604,.078,.709,s*.393,1.003),(1.137,.052,.329,s*.518,1.363),(1.177,.046,.259,s*.529,1.394)],SLATE,power=.4,n=8,smooth=False,colors=[SAGE,HULL,RED])
            P([(s*1.248,.477),(s*1.545,.779),(s*1.568,.987),(s*1.249,.952)],.507,.039,RED)
            if self.mid:
                self.star((s*1.384,.827,.53),.123)
                self.rod((s*.638,.756,.501),(s*1.374,.901,.51),.015,STEEL)
                for j in range(6):
                    B((s*.828,.425+j*.045,.503),(.204,.015,.015),SEAM,(0,0,s*.22),bevel=0)
                for j in range(4):
                    B((s*.292,1.209+j*.069,.369),(.368,.364,.026),RUBBER,(pi/2,0,0),rounds=n,bevel=0)
        if self.near:
            for s in [-1,1]:
                for i in range(13):
                    self.rod((s*(.478+i*.06),-.35+i*.073,.498),(s*(.483+i*.06),-.34+i*.073,.498),.011,CHROME)
        if self.mid:self.star((0,.428,.611),.138)

    def ship(self):
        B,L,P=self.solid,self.loft,self.prism
        def hull(w,length):
            return [(0,-length),(.31*w,-length*.57),(.49*w,-.54),(.5*w,1.41),(.43*w,1.544+w*.03),(-.43*w,1.544+w*.03),(-.5*w,1.41),(-.49*w,-.54),(-.31*w,-length*.57)]
        self.bands([[Vector((x,y,z)) for x,y in hull(w,l)] for z,w,l in [(0,.721,1.382),(.13,.868,1.763),(.176,.942,1.831),(.406,1.056,2.176)]],HULL,False,[RUST,BLACK,SLATE])
        P(hull(1.093,2.199),.435,.084,PALE,EDGE)
        P(hull(.99,2.062),.485,.039,HULL)
        L([(.451,.819,1.628,0,.062),(.812,.73,1.287,0,.048),(.927,.593,1.134,0,.076)],PALE,n=8,power=.51,smooth=False,colors=[HULL,PALE])
        B((0,-.272,.911),(.862,.62,.211),SLATE,trim=PALE)
        B((0,-.274,1.041),(.889,.612,.131),GLASS,cut=.38)
        B((0,-.27,1.137),(.916,.677,.077),PALE,trim=CHROME)
        B((0,.18,1.121),(.248,.253,.575),SLATE)
        B((0,.18,1.533),(.102,.137,.399),PALE)
        B((0,.178,1.588),(.664,.074,.087),STEEL)
        B((0,.177,1.742),(.404,.116,.115),LINEN)
        B((0,-1.19,.583),(.368,.423,.207),SLATE,rounds=self.n)
        self.ball((0,-1.207,.682),(.307,.312,.199),PALE)
        B((0,.509,.923),(.424,.385,.288),HULL)
        B((0,.534,1.063),(.45,.385,.092),BLACK)
        if self.mid:
            self.star((0,1.089,.505),.24,LINEN)
            for i in range(5):
                B(((i-2)*.135,-.58,1.056),(.024,.041,.121),EDGE,bevel=0)
            for q in [-1,1]:
                self.rod((q*.31,.204,.899),(0,.177,1.534),.022,EDGE)
                B((q*.411,.324,.707),(.164,.161,.684),AMBER,(pi/2,0,0),rounds=8)
                for j in range(13):
                    y=-.76+j*.186
                    self.rod((q*.488,y,.454),(q*.488,y,.589),.019,LINEN)
                    B((q*(.454 if j==0 else .496),y,.335),(.047,.092,.052),BLACK,bevel=0)
                self.rod((q*.488,-.76,.589),(q*.488,1.479,.589),.019,EDGE)
                self.rod((q*.488,-.76,.589),(0,-2.044,.593),.018,EDGE)
            self.patch(0,-.59,.906,.194,.119)

    def base(self):
        B=self.solid
        B((0,0,.085),(2.43,1.91,.17),SLATE,trim=EDGE)
        B((0,0,.513),(2.182,1.635,.807),PALE,cut=.36)
        B((0,0,.832),(2.231,1.712,.255),GLASS,cut=.37)
        B((0,0,.99),(2.343,1.828,.131),OLIVE,cut=.37,trim=LIME)
        B((0,-.824,.491),(.678,.134,.724),STEEL)
        B((0,-.901,.47),(.491,.053,.603),SEAM)
        B((0,-.958,.823),(.856,.414,.091),HULL)
        B((0,.153,1.22),(1.269,1.151,.381),HULL)
        B((0,.153,1.354),(1.327,1.165,.18),GLASS)
        B((0,.153,1.47),(1.483,1.28,.095),SLATE,trim=EDGE)
        B((.493,.204,1.902),(.046,.046,1.099),EDGE,rounds=10)
        self.anchor='Body'
        self.patch(.139,.19,2.178,.712,.438)
        self.anchor='Root'
        for s in [-1,1]:
            B((s*.874,-.606,.52),(.273,.371,.89),STEEL,trim=EDGE)
            B((s*.596,-.823,.495),(.324,.094,.091),AMBER)
            if self.mid:
                for j in range(4):
                    B((s*1.079,-.478+j*.308,.553),(.112,.087,.771),HULL)
                    B((s*.831,-.51+j*.218,1.09),(.266,.142,.11),RUBBER)
        if self.mid:
            for i in range(7):
                B(((i-3)*.166,-.429,1.353),(.031,.041,.196),EDGE)
            for j in range(3):
                B((0,-1.228+j*.11,.051+j*.063),(.807-j*.026,.166,.092),PALE)
            self.patch(0,-.846,.931,.277,.163)

    def build(self,name):
        if self.kind in (0,2,3,4):self.human()
        elif self.kind==1:self.base()
        elif self.kind==9:self.jet()
        elif self.kind==10:self.ship()
        else:self.tracks()
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata(self.v,[],self.f)
        mesh.update()
        assert not mesh.validate(),name
        uv=mesh.uv_layers.new(name='DongSon')
        for poly,c,smooth in zip(mesh.polygons,self.c,self.smooth):
            poly.use_smooth=smooth
            axis=max(range(3),key=lambda i:abs(poly.normal[i]))
            a,b=(axis+1)%3,(axis+2)%3
            for loop in poly.loop_indices:
                p=self.v[mesh.loops[loop].vertex_index]
                zoom=.74 if self.kind in (0,2,3,4) else .39
                u=.44*sin(p[a]*zoom*2.8)
                v=.44*sin(p[b]*zoom*2.8)
                uv.data[loop].uv=((c%8+.5+u)/8,(c//8+.5+v)/4)
        return mesh,self.bones
