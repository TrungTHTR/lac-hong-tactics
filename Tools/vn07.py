"""VN-07. Fictional portrait studies and miniature bodywork. Index follows the Unity roster."""
import numpy as np
from math import sin, cos, pi, exp

# cast direction: chin length, lower jaw breadth, cheek, eye spacing and inclination,
# nose breadth, mouth breadth, profile depth, grooming per character, crown tilt
cast=[
 (.003,-.095,.01,-.03,.0014,.13,.02,-.002,'3010', .012),
 (.011,.075,-.045,.06,-.002,-.05,.10,.003,'1240',-.009),
 (-.006,-.026,-.01,-.05,.0005,.21,-.13,.001,'5301', .001),
 (.015,-.073,-.035,-.09,-.001,.04,.15,.006,'0412',-.027),
 (.008,.04,.065,.035,-.0018,-.17,-.04,.003,'2103',.002),
 (-.002,-.065,.023,.13,.001,.21,.12,-.002,'4520',.033),
 (-.008,-.088,-.013,-.095,.0021,.04,-.1,.000,'1034',-.004),
 (.013,.022,.008,.08,-.0013,-.12,.04,.006,'3410',.003),
 (.004,-.073,-.043,-.03,.002,.01,-.04,-.001,'0102',.016),
 (.008,.047,.033,.052,-.0009,.064,.16,.002,'5341',-.013),
 (.016,-.03,.036,-.02,-.0015,-.07,-.12,.007,'1524',.009),
]
roles=(0,2,3,4)

def complexion(image,n,*,clean_militia=False):
    # Cylindrical atlas. Map back to face-local distance, including the nose projection.
    rng=np.random.default_rng(1717+n)
    z,t=np.mgrid[1.538:1.828:1024j,-np.pi:np.pi:512j]
    a=np.abs(t)
    x=.10*np.sin(a)
    visible=np.clip(4*np.cos(a),0,1)
    for role,key in enumerate(cast[n][8]):
        dst=image[1024:,role*512:role*512+512]
        age=(1,.25,.13,.62)[role]
        def tone(mask,color):
            dst[:]+=(visible*mask)[:,:,None]*np.array(color)
        def brush(cx,cz,w,h):
            return np.exp(-((x-cx)/w)**2-((z-cz)/h)**2)
        # nasolabial folds, orbital pigment, rim, under lip and alar shadows
        tone(brush(.021+.48*(1.63-z),1.617,.0018,.016),(-.089,-.069,-.047))
        tone(brush(.026+.48*(1.63-z),1.618,.003,.014),(.045,.028,.022))
        tone(brush(.034,1.678,.025,.006),(-.095,-.084,-.067))
        tone(brush(.05,1.641,.021,.013),(.077,.016,-.001))
        tone(brush(.011,1.632,.006,.0019),(-.17,-.115,-.081))
        tone(brush(.007,1.621,.002,.006),(.065,.041,.026))
        tone(brush(0,1.606,.023,.004),(.033,-.049,-.032))
        tone(brush(0,1.593,.019,.0028),(-.066,-.04,-.027))
        for j in range(3):
            tone(brush(.059,1.665-.003*j+(x-.056)*(.17-.24*j),.009,.00075)*age,(-.15,-.105,-.085))
            tone(brush(.024,1.694+.004*j+.001*sin(n+j)+.0011*np.sin(x*113+j),.034,.00077)*age,(-.096,-.07,-.055))
        # Portrait-specific asymmetry and sun spots.
        side=1 if (role+n)%2 else -1
        if (n+2*role)%5==0:
            tone(brush(.052+.31*(z-1.65),1.65,.00135,.017)*(side*t>0),(.147,.076,.052))
        spots=rng.random(t.shape)
        tone((spots>.975)*brush(.04,1.647,.039,.016),(-.155,-.10,-.071))
        # Distinct sideburns, close beard, moustache and clean-shaven portraits.
        m=int(key)
        hair=rng.normal(0,.0016,z.shape)
        line=z+hair
        band=(x<.026+.006*(m==3))&(line<1.627-.37*x)&(line>1.611-.23*x)&(x>.001)
        if m==3:band|=(x>.022)&(x<.032)&(line>1.597)&(line<1.617)
        beard=(line<1.589+np.maximum(0,x-.025)*.74)&(a<1.42)
        beard|=(line<1.656)&(a>1.01)&(a<1.36)
        if m==4:beard&=(x<.026)
        if m in (0,3):beard&=(a>1.03)&(z>1.634)
        density=np.clip(beard*(.27 if m==1 else .82)+band*(.82 if m>1 else .11),0,1)
        if n:
            # Feather the outer edges, taper the moustache and break up the chin line.
            moustache=band*np.clip((.028+.007*(m==3)-x+hair)/.013,0,1)
            cheeks=np.clip((1.593+np.maximum(0,x-.024)*.74-line)/.013+.35,0,1)
            cheeks+=np.clip((a-1.005)*10,0,1)*np.clip((1.66-line)*36,0,1)
            if m==4:cheeks*=np.clip((.029-x+hair*1.4-.22*(1.585-z))/.013,0,1)
            density=np.clip(beard*cheeks*(.25 if m==1 else .82)+moustache*(.72 if m>1 else .1),0,1)
        if clean_militia and role==2:continue
        density*=np.clip(.88+hair*108,0,1)*visible
        salt=np.clip(.113+age*.088+hair*21,.065,.4)
        if n==3:salt+=.06
        dst[:]=dst*(1-density[:,:,None])+density[:,:,None]*salt[:,:,None]*np.array([1.06,.884,.774])

def headgear(s,n):
    s.anchor='Head'
    b=s.solid
    k=s.kind
    # The crowns are built in layers, with their own asymmetric profile at board scale.
    tilt=cast[n][-1]
    if k==2:
        if n in (0,3,6):
            w,d,h={0:(.302,.332,1.707),3:(.337,.306,1.723),6:(.258,.295,1.731)}[n]
            s.loft([(h,w,d,0,-.004),(h+.009,w+.002,d+.002,0,-.004),(h+.038,.193,.208)],9,n=12,power=.94,colors=[8,10])
        elif n in (5,8,9):
            s.loft([(1.743,.252,.271),(1.799,.279,.255,tilt,0),(1.847,.235,.215,tilt*1.73,.021),(1.867,.124,.144,tilt*1.92,.026)],(22 if n==5 else 24 if n==8 else 13),n=10,power=.76,colors=[8,22 if n==5 else 24 if n==8 else 13,10])
        elif n in (2,10):
            for q in (-1,1):
                b((q*.118,.016,1.716),(.051,.148,.167 if n==2 else .115),12 if n==2 else 29,(.14,q*.19,0),cut=.42,bevel=0)
        elif n in (1,4,7):
            for q in (-1,1):
                b((q*.064,-.112,1.804),(.109,.054,.055),8,(.22,0,-q*.37),cut=.42,bevel=0)
                if s.mid:b((q*.062,-.129,1.807),(.092,.031,.043),6,(.22,0,-q*.37),cut=.45,bevel=0)
    elif k==0:
        if n in (1,4,6,10):
            b((0,-.133,1.717),(.211,.097,.016),8,(.135,0,0),cut=.43,bevel=0)
        elif n in (2,5,8,9):
            s.loft([(1.778,.215,.238),(1.82,.271,.24,tilt,.004),(1.851,.171,.162,tilt*1.57,.006)],22 if n==5 else 9,n=10,power=.71)
    elif k==3 and n in (1,4,7,9):
        s.loft([(1.74,.203,.235),(1.796,.246,.237,tilt,.01),(1.835,.161,.17,tilt,.012)],13,n=9)
    elif k==4 and s.mid:
        b((0,.023,1.844),(.05+.009*(n%4),.143,.029),10 if n%2 else 24,(0,0,tilt*3),bevel=0)

def portrait(mesh,n,k):
    # Skin, hair, brows, lids and mouth move together. Retain the original UV landmarks.
    r=roles.index(k)
    length,jaw,cheek,gap,tilt,nose,mouth,depth,_,lean=cast[n]
    phase=(n+1)*2.3+r*1.61
    for v in mesh.vertices:
        p=v.co
        x,y,z=p
        if z<1.528:continue
        a=abs(x)
        front=min(1,max(0,-y*14))
        def g(c,w):return exp(-((z-c)/w)**2)
        lower=g(1.587,.036)
        chin=g(1.563,.026)
        eye=g(1.671,.014)
        crown=min(1,max(0,(z-1.709)/.128))
        p.x*=1+lower*(jaw+.035*sin(phase))+cheek*g(1.646,.023)
        p.x+=front*x*(gap*eye*exp(-(x/.055)**4)+nose*g(1.641,.016)*exp(-(x/.023)**2)+mouth*g(1.606,.012)*exp(-(x/.036)**4))
        p.z-=length*chin
        p.z+=front*(tilt*eye*max(-1,min(1,(a-.031)/.014))+.0032*sin(phase)*g(1.686,.009)+.0027*cos(phase)*g(1.606,.012)*min(1,a/.028))
        p.y-=front*(depth*lower+.006*cos(phase)*chin+.005*g(1.645,.012)*exp(-((a-.047)/.02)**2)+.004*g(1.687,.009)-.004*g(1.616,.018)*exp(-((a-.055)/.018)**2))
        p.y+=front*.003*sin(phase)*g(1.642,.009)*exp(-(x/.018)**2)
        p.x+=lean*crown*crown
        p.z+=crown*(.017*cos(n*1.71)+x*lean*3)
        p.x*=1+crown*.14*sin(phase)
    mesh.update()
