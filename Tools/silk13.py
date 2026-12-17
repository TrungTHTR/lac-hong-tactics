"""VN-13 studio pass. Geometry in Blender rest coordinates; no changes to animation masters."""
from math import sin, cos, pi, tau, exp, copysign, atan2
from mathutils import Vector
import numpy as np
import vn_detail, vn_tailor, vn_surface, vn_performance

def tone(im):
    rng=np.random.default_rng(1331)
    # Blend painted pigmentation into the four portrait strips. Match the
    # cylindrical UVs at the orbit, vermilion boundary and cheek plane.
    z,t=np.mgrid[1.538:1.828:1024j,-pi:pi:512j]
    x=np.abs(.097*np.sin(t))
    for i,base in enumerate([(.71,.5,.38),(.76,.536,.395),(.847,.628,.497),(.715,.485,.344)]):
        patch=im[1024:,512*i:512*(i+1)]
        patch[:]=patch*.36+np.array(base)*.64
        def tint(cx,cz,w,h,col):
            patch[:]+=np.exp(-((x-cx)/w)**2-((z-cz)/h)**2)[:,:,None]*col
        tint(.043,1.643,.022,.017,(.059,.001,.008))
        tint(.033,1.672,.023,.011,(-.098,-.087,-.069))
        tint(.009,1.634,.007,.003,(-.16,-.129,-.099))
        tint(.01,1.605,.016,.006,(.014,-.092,-.04))
        tint(.022,1.604,.004,.004,(-.09,-.082,-.07))
        tint(.011,1.594,.014,.004,(-.064,-.047,-.039))
        tint(.032,1.657+.002*np.sin(x*130),.018,.0017,(-.038,-.029,-.024))
        if i==0:
            for j in range(3):
                tint(.014,1.698+.005*j+.001*np.cos(130*x),.031,.00072,(-.062,-.044,-.032))
        if i!=2:
            patch[:]-=(np.clip((1.619-z)*24,0,.74)*rng.uniform(.01,.108,x.shape))[:,:,None]*[1,.75,.53]
    y,x=np.mgrid[:256,:256]
    for c,hue in {16:(.10,.077,.067),17:(.687,.36,.296),18:(.74,.48,.348),20:(.596,.26,.218),21:(.784,.71,.606),
                  9:(.319,.35,.224),10:(.443,.466,.306),11:(.53,.49,.303),29:(.346,.38,.26),
                  14:(.606,.473,.323),15:(.815,.687,.465),30:(.177,.22,.265),7:(.193,.374,.41),27:(.762,.481,.153)}.items():
        r,j=divmod(c,8)
        a=im[r*256:r*256+256,j*256:j*256+256]
        a[:]=hue+(a-np.mean(a,axis=(0,1)))*(.17 if c==29 else .74)
        if c==16:
            a[:]+=(.021*np.cos(x*2+.82*np.sin(y*.14))+.019*np.cos(x*.47+y*.035))[:,:,None]
        if c in [9,10,11,29,14,15,30]:
            noise=vn_surface.noise(rng,256,17)
            a[:]+=(noise*.016+np.sin((x+y)*1.97)*.011+np.cos((x-y)*1.37)*.009)[:,:,None]
            if c in [9,10,29]:
                fleck=vn_surface.noise(rng,256,58)+noise*.8
                a[fleck>2.21]*=[.71,.66,.57]
                a[fleck<-2.23]+=[.144,.115,.081]

def profile(role,section):
    # Interpolate the skull smoothly, without the hard bands at the jaw.
    def sample(z):
        data=vn_tailor.PROFILE
        i=next(k for k in range(1,len(data)) if data[k][0]>=z-1e-7)
        a,b=data[i-1],data[i]
        lo,hi=data[max(i-2,0)],data[min(i+1,len(data)-1)]
        d=b[0]-a[0]
        u=(z-a[0])/d
        def f(j):
            m=d*(b[j]-lo[j])/(b[0]-lo[0])
            n=d*(hi[j]-a[j])/(hi[0]-a[0])
            return (1-u)**2*((1+2*u)*a[j]+u*m)+u*u*((3-2*u)*b[j]+(u-1)*n)
        width=f(1)*(1.012,.981,.974,1.026)[role]
        width*=1+(.05,0,-.105,.015)[role]*exp(-((z-1.599)/.037)**2)
        return width,f(2)+(.002,.003,.005,.001)[role]*exp(-((z-1.57)/.034)**2),f(3)
    def relief(x,z):
        x=abs(x)
        def g(a,b,c,d):return exp(-((x-a)/c)**2-((z-b)/d)**2)
        return ((.005,.004,.002,.005)[role]*g(.032,1.687,.03,.012)
            -.0038*g(.033,1.67,.021,.009)+.004*g(.04,1.646,.031,.023)
            +.012*g(0,1.658,.011,.029)+(.016,.015,.013,.017)[role]*g(0,1.642,.012,.01)
            +.011*g(.012,1.638,.007,.006)-.0026*g(.009,1.633,.005,.0026)
            +.007*g(.011,1.61,.019,.015)+.002*g(.005,1.618,.004,.008)
            -.002*g(.025,1.606,.006,.008)-.003*g(.01,1.594,.014,.005)
            +.0032*g(0,1.58,.023,.011)-.0018*g(.023+.4*(1.62-z),1.614,.004,.013))
    return sample,relief

def portrait(s):
    k=s.kind
    s.anchor='Head'
    L=s.loft
    L([(1.467,.147,.148),(1.519,.109 if k==3 else .119,.121),(1.588,.115,.125,0,.01),(1.625,.124,.122,0,.012)],18)
    vn_tailor.face(s)
    L([(1.631,.129,.101,0,.06),(1.682,.174,.168,0,.038),(1.732,.19,.192,0,.016),(1.783,.155,.176),(1.795,.052,.08)],16)
    if s.mid:
        for q in (-1,1):
            for j in range(10 if s.near else 3):
                f=j/10
                a=q*(.052+.024*f)
                vn_detail.lock(s,(a,-.059,1.748),(q*.091,-.068+.034*f,1.702-.017*f),
                    (q*(.084-.018*f),-.019-.04*f,1.631+.05*f+.009*sin(j*8)),.006,16)
    if k==3:
        # Bun, loose curls and a bias-cut straw cone with binding under the rim.
        L([(1.486,.075,.072,.012,.111),(1.545,.118,.109,0,.117),(1.642,.16,.122,0,.07),(1.725,.168,.118,0,.055)],16)
        if s.mid:
            for q in (-1,1):
                for j in range(11 if s.near else 4):
                    u=j/11
                    vn_detail.lock(s,(q*(.074-.042*u),.025+.068*u,1.704+.021*sin(j*4)),(q*(.113-.054*u),.039+.096*u,1.597),
                                   (q*.056*(1-u),.131+.034*u,1.448+.041*sin(j*3)),.012,16)
                for j in range(5 if s.near else 2):
                    vn_detail.lock(s,(q*.06,-.06,1.743),(q*.109,-.087+.008*j,1.671),
                                 (q*(.064+.005*j),-.05-.008*cos(j),1.561+.018*j),.0039,16)
        if hasattr(s,'field_cap'):
            s.field_cap()
            return
        n=(48,28,9)[s.lod]
        start=len(s.v)
        L([(1.707,.415,.425),(1.711,.429,.441),(1.717,.429,.441),(1.723,.411,.422),
           (1.854,.029,.03),(1.856,.017,.017)],15,n=n,colors=[13,14,13,15,14])
        if s.near:
            for i in range(1,6):
                z=1.723+.021*i
                w=.411-.382*(z-1.723)/.131
                L([(z,w+.002,w*1.027+.002),(z+.0019,w-.003,w*1.027-.003)],14,n=32)
        for p in s.v[start:]:p.z+=.071*p.x-.04*p.y
    elif k==0:
        L([(1.711,.184,.223),(1.732,.194,.23),(1.757,.201,.231),(1.796,.247,.264,0,-.013),
           (1.805,.24,.26,0,-.014),(1.813,.204,.22,0,-.014)],9,n=s.n+4,colors=[1,22,9,10,9])
        s.solid((0,-.098,1.713),(.182,.126,.016),0,(.131,0,0),rounds=s.n)
        if s.mid:
            for q in (-1,1):
                s.rod((0,-.119,1.734),(.087*q,-.067,1.739),.006,23)
    else:
        col=27 if k==4 else 9
        n=(30,16,8)[s.lod]
        L([(1.699,.228,.244),(1.709,.28,.302,0,-.009),(1.716,.277,.299,0,-.009),
           (1.735,.22,.25),(1.763,.213,.233),(1.795,.192,.213),(1.818,.139,.157),(1.828,.056,.066)],
           col,n=n,colors=[8,col,col,col,col,col,col])
        if s.mid:
            L([(1.728,.234,.266),(1.737,.223,.255)],14 if k==4 else 8,n=n)
            if k==4:
                for q in (-1,1):
                    s.solid((q*.051,-.103,1.758),(.103,.046,.058),1,(0,0,-q*.33),cut=.51,bevel=.44)
                    s.solid((q*.055,-.117,1.76),(.091,.032,.048),6,(0,0,-q*.33),cut=.46,trim=4)
    if k in (0,2) and s.mid:
        s.solid((0,-.119,1.772),(.048,.044,.014),22,rounds=12,rot=(pi/2,0,0))
        s.star((0,-.126,1.771),.018,front=True)

def dress(s):
    k=s.kind
    coat={0:9,2:29,3:30,4:10}[k]
    L,B=s.loft,s.solid
    L([(.834,.268,.174),(.924,.343,.231),(.986,.315,.218),(1.015,.294,.201)],coat,power=.76)
    s.anchor='Tunic'
    rings=[]
    n=(28,16,7)[s.lod]
    h=(27,15,7)[s.lod]
    knots=[.896,.91,.978,1.01,1.06,1.14,1.29,1.38,1.447,1.49,1.522]
    for j in range(h+1):
        z=.896+.626*j/h
        w=np.interp(z,knots,[.369,.383,.35,.327,.359,.344,.391,.405,.395,.293,.14])
        d=np.interp(z,knots,[.272,.281,.253,.231,.256,.235,.261,.276,.235,.185,.131])
        if k==3:w*=.918
        loop=[]
        for i in range(n):
            a=tau*i/n
            strain=exp(-((z-1.062)/.131)**2)
            fold=.006*(sin(8*a+2.7*z)+.65*cos(13*a+sin(13*z)))+.011*strain*sin(75*z+4*sin(a+.4)+sin(4*a))
            loop.append(Vector(((w*.5+fold)*copysign(abs(cos(a))**.82,cos(a)),
                                (d*.5+fold)*copysign(abs(sin(a))**.84,sin(a)),z+.008*cos(3*a+z*8)+.004*sin(5*a))))
        rings.append(loop)
    s.bands(rings,coat,True)
    if s.mid:
        # Shirt placket and buttons follow the front seam even as the waist bends.
        line=[row[3*n//4] for row in rings if 1.014<row[3*n//4].z<1.463]
        L([(v.z,.036,.024,0,v.y+.003) for v in line],coat,n=8,power=.52)
        for v in line[1::(3 if s.near else 2)]:
            B((0,v.y-.011,v.z),(.015,.015,.007),23 if k==0 else 13,rounds=8,rot=(pi/2,0,0))
    s.anchor='Root'
    L([(.975,.358,.271),(1.023,.352,.266)],13,n=s.n,power=.71)
    B((0,-.136,.997),(.072,.025,.043),23 if k==0 else 3)
    s.anchor='Body'
    L([(1.466,.218,.186),(1.495,.206,.181),(1.518,.17,.16),(1.539,.148,.149)],22 if k==3 else coat)
    for q,tag in ((-1,'L'),(1,'R')):
        vn_tailor.leg(s,q,tag,coat,coat)
        s.anchor='Arm'+tag
        vn_tailor.cloth(s,[(.929,.083,.096,.234*q,-.112),(.989,.113,.11,.24*q,-.101),
            (1.042,.136,.132,.244*q,-.061),(1.118,.128,.13,.247*q,-.024),(1.166,.113,.131,.249*q,-.004),
            (1.213,.137,.135,.244*q,.004),(1.296,.136,.145,.23*q,.005),(1.388,.147,.16,.21*q,.0),
            (1.445,.149,.163,.192*q,0),(1.467,.128,.141,.176*q,0),(1.484,.085,.101,.143*q,0)],coat,88,q*1.41,.011)
        if s.mid:
            B((q*.236,-.071,1.377),(.06,.018,.041),22,(0,0,q*.29),cut=.19)
            s.star((q*.236,-.081,1.377),.013,front=True)
        s.anchor='Hand'+tag
        B((q*.234,-.11,.965),(.113,.118,.054),coat,(-.34,0,0),rounds=10)
        vn_performance.glove(s,q,tag)
        s.anchor='Body'
        if s.mid:
            B((q*.088,-.126,1.31),(.125,.038,.126),coat,cut=.46,bevel=.35)
            B((q*.088,-.144,1.349),(.131,.028,.039),coat,(0,.065*q,0),cut=.27)
            B((q*.088,-.161,1.344),(.012,.011,.012),13,rounds=6,rot=(pi/2,0,0))
            L([(1.422,.014,.013,q*.074,-.131),(1.448,.069,.025,q*.063,-.121),
               (1.475,.097,.029,q*.054,-.102),(1.503,.071,.025,q*.045,-.081),
               (1.519,.047,.023,q*.041,-.073)],22 if k==3 else coat,n=9,power=.67)
            if k==0:
                B((q*.149,-.014,1.485),(.106,.111,.017),22,(0,q*.15,0),trim=23)
                if q>0:
                    for j in range(3): B((.054+j*.029,-.128,1.398),(.027,.04,.021),[22,23,13][j])
        if k!=0:
            # Soft canvas harness follows the shoulders, tapering over the chest.
            L([(1.047,.036,.021,q*.133,-.114),(1.194,.049,.026,q*.143,-.117),
               (1.36,.046,.027,q*.141,-.146),(1.439,.052,.023,q*.124,-.118),
               (1.472,.058,.098,q*.128,-.064),(1.481,.055,.177,q*.13,-.005),
               (1.492,.051,.128,q*.132,.016),(1.497,.034,.065,q*.131,.019)],13,n=8,power=.44)
            if s.mid:
                L([(1.337,.038,.029,.13*q,.132),(1.434,.043,.07,.13*q,.105),
                   (1.48,.051,.096,q*.129,.074),(1.49,.048,.066,q*.13,.043)],13,n=8,power=.56)
                B((q*.142,-.151,1.374),(.06,.019,.039),3)
                B((q*.142,-.163,1.373),(.047,.01,.025),13)
                B((q*.157,-.068,1.004),(.089,.144,.131),13,cut=.5,bevel=.36)
    if k!=0:
        L([(1.037,.248,.112,0,.182),(1.08,.302,.167,0,.208),(1.26,.314,.194,0,.216),
           (1.402,.297,.184,0,.216),(1.45,.251,.147,0,.188),(1.469,.196,.126,0,.172)],13,n=s.n,power=.56)
        if s.mid:
            B((0,.292,1.259),(.248,.079,.243),14,cut=.56,bevel=.49)
            B((0,.31,1.344),(.269,.08,.077),13,cut=.52,bevel=.5)
            for q in (-1,1):
                B((q*.081,.344,1.245),(.029,.02,.217),28,bevel=.35)
    if k==3:
        L([(1.455,.031,.027,0,-.13),(1.478,.06,.053,0,-.132),(1.505,.034,.042,0,-.113)],22,n=10)
        for q in [-1,1]:
            strips=[]
            for j in range(12 if s.mid else 4):
                u=j/(11 if s.mid else 3)
                a=1-u
                z=1.478-(.165+q*.029)*a
                x=q*a*(.037+.018*sin(5*u+q))
                y=-.129-.044*sin(1.98*a)+.004*q
                strips.append([Vector((x+.025*cos(t),y+.007*sin(t)+.007*sin(5*cos(t)+5*u),z+.011*a*cos(t))) for t in [i*tau/10 for i in range(10)]])
            s.bands(strips,22,True)
    vn_detail.prop(s)
    portrait(s)

def canvas(s,q,x,y,h,r,color):
    n=14 if s.near else 9
    rows=[]
    for u in [-.312,-.301,-.277,-.221,-.183,-.14,-.05,.04,.139,.185,.229,.293,.311]:
        if not s.near and abs(u) not in (.312,.183,.05,.185,.311):continue
        loop=[]
        for j in range(n):
            a=tau*j/n
            d=r*.5*(1+.048*sin(5*a+u*8)+.021*cos(3*a+13*u)-.075*exp(-((abs(u)-.184)/.032)**2))
            loop.append(Vector((x+d*cos(a),y+u,h-d*sin(a))))
        rows.append(loop)
    s.bands(rows,color,True)
    if not s.near:return
    for side in (-1,1):
        s.solid((x,y+.314*side,h),(r*.79,r*.79,.017),13,(pi/2,0,0),rounds=12,bevel=0)
        s.solid((x,y+.323*side,h),(r*.57,r*.57,.016),14,(pi/2,0,0),rounds=12,bevel=0)
        s.solid((x,y+.329*side,h),(r*.29,r*.29,.012),12,(pi/2,0,0),rounds=10,bevel=0)
        s.solid((x,y+.185*side,h+r*.508),(.079,.061,.029),3,bevel=.33)
        s.solid((x,y+.185*side,h+r*.56),(.05,.034,.018),28,bevel=0)

def fittings(s):
    k=s.kind
    s.anchor='Root'
    if not s.mid:return
    for q in (-1,1):
        if k in (5,6,7,8):
            # Canvas panniers, piping, coloured glass and edge fasteners.
            y=[.846,.674,.748,-.464][k-5]
            s.solid((q*.838,y,.513),(.153,.283,.241),13,cut=.54,bevel=.52)
            s.solid((q*.896,y,.559),(.064,.282,.115),14,cut=.41,bevel=.49)
            for j in (-1,1):
                s.solid((q*.924,y+.081*j,.516),(.021,.031,.159),28,bevel=0)
                s.solid((q*.937,y+.081*j,.541),(.013,.045,.037),3,bevel=0)
            s.solid((q*.605,-1.164,.558),(.115,.115,.079),3,(pi/2,0,0),rounds=12)
            s.solid((q*.605,-1.202,.558),(.081,.081,.019),31,(pi/2,0,0),rounds=12,bevel=0)
            if s.near:
                for j in range(5):
                    y=-.851+j*.428
                    for f in (-1,1):
                        s.solid((q*.752,y+.143*f,.649),(.033,.033,.021),4,rounds=6,bevel=0)
        if k==9:
            for j in range(3):
                t=-1.02+j*.261
                radius=max(.1,1-((t+.695)/.502)**2)**.5
                def arch(i):
                    a=i*pi/22
                    return (q*.155*radius*cos(a),t,.635+.171*radius*sin(a))
                for i in range(11):
                    s.rod(arch(i),arch(i+1),.014,3,6)
            for j in range(6):
                x=.594+.127*j
                y=.162+.114*j
                s.solid((q*x,y,.497),(.016,.09,.008),3,(0,0,-q*.28),bevel=0)
            for j in range(12):
                s.solid((q*(.69+.056*j),.716+.011*j,.496),(.015,.015,.012),4,rounds=6,bevel=0)
        if k==10:
            for j in range(11):
                y=-.71+j*.18
                s.solid((q*.499,y,.345),(.043,.07,.068),4,(0,pi/2,0),rounds=10)
                s.solid((q*.518,y,.345),(.03,.048,.051),6,(0,pi/2,0),rounds=10,bevel=0)
            for j in range(6):
                y=-.896+j*.374
                s.rod((q*.438,y,.439),(q*.518,y,.555),.019,4)
                s.rod((q*.518,y,.555),(q*.517,y+.375,.555),.014,4)
            for j in range(3):
                s.solid((q*.329,1.12+.131*j,.47),(.115,.113,.091),13,cut=.4,trim=14)
