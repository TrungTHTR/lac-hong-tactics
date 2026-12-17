"""Fitted portrait, continuous garments and anatomical weight transitions for the review cast."""
import math
import vn_performance, vn_detail
from math import cos, sin, exp, pi, tau, sqrt, atan2
from mathutils import Vector
import numpy as np

# Cross sections describe skull width, anterior edge and posterior edge.
PROFILE=[
 (1.555,.011,-.078,-.059),(1.56,.032,-.092,-.022),
 (1.573,.05,-.098,.015),(1.597,.069,-.096,.053),
 (1.618,.076,-.096,.077),(1.64,.082,-.096,.094),
 (1.657,.085,-.098,.104),(1.674,.083,-.098,.107),
 (1.699,.086,-.102,.111),(1.736,.087,-.098,.107),
 (1.774,.073,-.075,.094),(1.79,.04,-.037,.057)]

def gauss(x,z,cx,cz,w,h):
    return exp(-((x-cx)/w)**2-((z-cz)/h)**2)

def face(s):
    role=(0,2,3,4).index(s.kind)
    jaw=(1.045,1.,.923,.978)[role]
    brow=(.008,.006,.004,.005)[role]
    width=(1.015,1.,.965,1.045)[role]
    def section(z):
        i=next(i for i in range(1,len(PROFILE)) if PROFILE[i][0]>=z-1e-7)
        a,b=PROFILE[i-1],PROFILE[i]
        k=(z-a[0])/(b[0]-a[0])
        w,front,back=[x+(y-x)*k for x,y in zip(a[1:],b[1:])]
        return w*width*(1+(jaw-1)*max(0,min(1,(1.657-z)*17))),front,back
    def relief(x,z):
        x=abs(x)
        g=lambda cx,cz,w,h:gauss(x,z,cx,cz,w,h)
        # A single surface flows through the brow, orbital rim, nose, cheeks and chin.
        return (brow*g(.033,1.687,.032,.011)-.006*g(.033,1.67,.022,.012)
          +.008*g(.046,1.647,.026,.019)-.004*g(.058,1.619,.016,.016)
          +.016*g(0,1.663,.011,.031)+( .023,.021,.018,.024)[role]*g(0,1.642,.012,.009)
          +.013*g(.012,1.637,.008,.006)-.004*g(.008,1.632,.006,.003)
          +.006*g(.007,1.617,.015,.019)+.004*g(.016,1.606,.017,.01)
          -.003*g(0,1.62,.003,.009)-.002*g(0,1.59,.018,.005)
          +.007*g(0,1.577,.023,.012)-.002*g(.033,1.604,.007,.012)
          +.003*g(.028,1.652,.019,.009)-.002*g(.032,1.658,.021,.003)
          +.0038*g(.009,1.639,.01,.006)-.0018*g(.017,1.636,.003,.007)
          -.0021*g(.018+.45*(1.63-z),1.616,.003,.016)
          +.0028*g(.006,1.608,.017,.004)+.0025*g(0,1.602,.013,.003)
          -.0016*g(0,1.605,.02,.0015)-.0032*g(.013,1.593,.017,.004))
    fitted = getattr(s,'portrait_profile',None)
    if fitted:section,relief=fitted(role,section)
    def front(x,z):
        w,a,b=section(z)
        f=max(0,1-(x/w)**2)**.37
        return (a+b)/2 - ((b-a)/2+relief(x,z))*f
    rings=[]
    rows=(56 if fitted else 50,27,12)[s.lod]
    steps=(64,36,16)[s.lod]
    for j in range(rows+1):
        u=j/rows
        # Spend more of the fixed face budget on lips, nose and eyes.
        z=1.555+.235*u+.013*sin(tau*u)
        w,a,b=section(z)
        ring=[]
        for i in range(steps):
            angle=(i/steps-.5)*tau
            angle-=.565*sin(angle)
            x=sin(angle)*w
            y=front(x,z) if cos(angle)>=0 else (a+b)*.5+(b-a)*.5*(-cos(angle))
            ring.append(Vector((x,y,z)))
        rings.append(ring)
    s.anchor="Face"
    s.bands(rings,32+role,True)
    s.anchor="Head"
    if not s.mid:return
    vn_detail.hair(s,front,width)
    # Narrow curved strips follow the face surface exactly instead of pasted-on cuboids.
    def ridge(xs,centers,heights,offset,material,depth=.0022):
        sections=[]
        for x,z,h in zip(xs,centers,heights):
            y=front(x,z)-offset
            sections.append([Vector((x,y+depth*cos(tau*i/8),z+h*sin(tau*i/8))) for i in range(8)])
        s.bands(sections,material,True)
    for q in (-1,1):
        s.anchor='Head'
        s.ball((q*.084*width,.001,1.641),(.024,.038,.06),18,10)
        if s.near:
            s.ball((q*.092*width,-.004,1.643),(.009,.024,.036),17,8)
            if s.kind in (0,3):
                s.ball((q*.094*width,-.013,1.64),(.009,.013,.019),18,6)
                for j in range(6):
                    a,b=j*.62-.38,(j+1)*.62-.38
                    point=lambda t:(q*.096*width,.001+.014*cos(t),1.643+.023*sin(t))
                    s.rod(point(a),point(b),.0048,18,5)
        if s.mid:
            s.anchor='Blink'
            x=np.linspace(-1,1,13 if s.near else 7)
            peak=np.maximum(0,1-x*x)**.76
            X=.033*q+x*.0149
            Z=1.669+.00135*x*q+.00038*peak
            if fitted:
                Z=1.669+.00115*x*q+.0008*peak
                ridge(X,Z,.00515*peak+.00026,.00058,21,.0039)
            else:ridge(X,Z,.00412*peak+.00025,.0004,21,.0033)
            s.anchor="Gaze"
            eye=front(.032,1.669)-(.00082 if fitted else 0)
            s.ball((.032*q,eye-.00365,1.6696),(.0113,.0037,.0103),16,10)
            if s.near:
                s.ball((.032*q,eye-.00515,1.6696),(.0088,.0015,.0087),28,8)
                s.ball((.032*q,eye-.00594,1.6696),(.0054,.0011,.0056),0,7)
            s.anchor="Blink"
            ridge(X+x*.00085,Z+(.00468 if fitted else .00352)*peak,.00029+.00082*peak,.00412,16)
            if s.near:
                ridge(X+x*.00142,Z+(.0066 if fitted else .0055)*peak,.00049+.0019*peak,.00313,17,.00285)
            if s.near:
                s.anchor="Gaze"
                s.ball((.032*q-.0017,eye-.0065,1.6713),(.0019,.0011,.0018),31,6)
                s.anchor="Blink"
                ridge(X-x*.00045,Z-(.0046 if fitted else .00384)*peak-.0004,.00038+.00113*peak,.00232,18)
            s.anchor='Brow'+('L' if q<0 else 'R')
            ridge(.035*q+x*.022,1.684+.0024*np.cos(x*2)+q*(.0024+.00045*role)*x,.00038+(.0024-.00018*role)*peak-.00027*x*q,.00092,16,.00195)
            if s.near:
                for j in range(9):
                    t=j/8
                    a=q*(.016+.034*t)
                    h=1.684+.0025*sin(t*pi)+.003*(2*t-1)
                    vn_detail.lock(s,(a,front(a,h)-.0025,h-.0013),
                        (a+.002*q,front(a,h)-.0048,h+.0018),
                        (a+.005*q,front(a+.005*q,h)-.0034,h+.003+.0006*sin(j*3)),.00081,16)
            s.anchor="Head"
            if s.near:
                s.ball((q*.009,front(.009,1.634),1.634),(.008,.0036,.0031),28,7)
        if s.kind!=0:
            # Follow the jaw continuously instead of cutting through the cheek.
            strap=[(.09,.008,1.71),(.085,-.019,1.64),(.08,-.024,1.614),
                   (.071,-.037,1.593),(.057,-.053,1.572),(.038,-.063,1.556),
                   (.015,-.063,1.551),(0,-.063,1.551)]
            rows=[]
            for j,(a,b,c) in enumerate(strap):
                v=Vector((a*q,b,c))
                d,e,f=strap[min(j+1,len(strap)-1)]
                u,r,h=strap[max(0,j-1)]
                axis=Vector((q*(d-u),e-r,f-h)).normalized()
                normal=Vector((0,1,0)).cross(axis).normalized()
                tangent=axis.cross(normal)
                rows.append([v+.0043*cos(i*tau/6)*normal+.0087*sin(i*tau/6)*tangent for i in range(6)])
            s.bands(rows,8,True)
    x=np.linspace(-1,1,19 if s.near else 9)
    curve=(1-x*x)
    z=1.605+curve*.00145-.0011*np.exp(-17*x*x)+.00028*x
    s.anchor='LipTop'
    ridge(x*.024,z+.00155,.00232*curve**1.6+.0002,.00025,20,.00186)
    s.anchor='LipBase'
    ridge(x*.023,z-.0023,.00358*curve**1.9+.0002,.00036,17,.00207)
    s.anchor='LipLine'
    ridge(x*.0247,z-.00044,.00054*curve+.00022,.00161,28,.00096)
    s.anchor='Head'

def cloth(s,levels,color,frequency,phase=0,fold=.006):
    # Tension lines around the elbow/waist and crumpling at trouser cuffs.
    rings=[]
    n=(18 if levels[0][0]<.9 else 17,12,7)[s.lod]
    rows=(3,2,1)[s.lod]
    for j in range((len(levels)-1)*rows+1):
        seg=min(j//rows,len(levels)-2)
        f=j/rows-seg
        z,w,d,x,y=[a+(b-a)*f for a,b in zip(levels[seg],levels[seg+1])]
        sleeve=z>.92 and levels[0][0]>.9
        compression=(exp(-((z-1.15)/.085)**2)+.53*exp(-((z-.995)/.036)**2) if sleeve
            else .9*exp(-((z-.52)/.083)**2)+exp(-((z-.287)/.052)**2))
        angle=phase+z*frequency+1.5*sin(z*32+phase)
        row=[]
        limit=sin(pi*j/((len(levels)-1)*rows))**.57
        for i in range(n):
            t=tau*i/n
            compressed=sin(angle+2.6*cos(t+phase)+.47*sin(3*t))
            longitudinal=.24*cos(t*6+angle*.07)+.16*sin(3*t-z*4)
            # Narrow pinches with broad, slack fabric between them.
            compress=compressed-.33*(2*compressed*compressed-1)
            cross=sin(64*z+3.8*sin(t+phase)+1.3*cos(z*11-t))
            drape=fold*limit*(longitudinal+(.19+.82*compression)*compress
                +.37*compression*cross+.19*sin(4*t+z*11)*max(0,cos(t+phase)))
            if not sleeve and z<.46:
                drape+=.006*exp(-((z-.374)/.063)**2)*max(0,sin(t))
            # Diagonal tension lines redirect across the outside of a flexed joint.
            bias=.009*limit*compression*sin(2*t+phase+.28*angle)
            row.append(Vector((x+(.5*w+drape)*cos(t),y+(.5*d+drape)*sin(t),z+bias)))
        rings.append(row)
    s.bands(rings,color,True)

def arm(s,q,tag,coat,plate,accent):
    # One sleeve spans the elbow. The forearm is slightly flexed at rest.
    x=q*.233
    s.anchor='Arm'+tag
    cloth(s,[(.93,.085,.089,q*.234,-.115),(.984,.108,.116,q*.239,-.098),
        (1.046,.124,.125,q*.244,-.064),(1.125,.109,.117,q*.25,-.023),
        (1.166,.11,.121,q*.251,-.001),(1.201,.118,.123,q*.251,.006),
        (1.241,.125,.139,q*.246,.006),(1.319,.137,.159,q*.237,.005),
        (1.391,.148,.168,x,0),(1.442,.153,.161,.221*q,0),
        (1.474,.114,.127,.209*q,.001),(1.489,.036,.063,.18*q,.001)],coat,87,2*q,.007)
    s.solid((q*.238,0,1.346),(.152,.171,.039),accent,rounds=14)
    if s.kind!=0:
        s.loft([(1.366,.142,.174,.247*q,0),(1.398,.158,.195,.244*q,0),
            (1.448,.15,.186,.235*q,0),(1.474,.142,.163,.225*q,0),
            (1.494,.099,.127,.21*q,0),(1.505,.052,.081,.198*q,0),
            (1.509,.016,.029,.194*q,0)],plate,n=14,power=.83,colors=[8,plate,plate,plate,plate,plate])
        if s.mid:
            s.solid((q*.26,-.088,1.421),(.083,.029,.054),accent,(0,-q*.18,q*.21))
            s.star((q*.26,-.105,1.421),.019,front=True)
    s.anchor='Hand'+tag
    s.solid((x,-.115,.953),(.105,.115,.055),1,(-.34,0,0),rounds=12)
    if s.mid:
        s.solid((q*.293,-.071,1.059),(.042,.103,.16),plate,(-.42,0,0),cut=.49,bevel=.52)
        s.solid((q*.273,-.144,.956),(.052,.05,.046),3,(-.31,0,0),cut=.51,bevel=.41)
    vn_performance.glove(s,q,tag)

def jacket(s,coat):
    # Loose jacket across the belt. The waist stays with the pelvis when the chest turns.
    s.anchor="Tunic"
    levels=[(.972,.314,.224),(1.02,.317,.224),(1.041,.334,.235),
            (1.063,.321,.226),(1.09,.324,.238),(1.114,.314,.23),
            (1.148,.327,.233),(1.225,.356,.252),(1.369,.403,.272),
            (1.453,.4,.221),(1.501,.287,.189),(1.524,.144,.138)]
    rings=[]
    def power(a):
        return math.copysign(abs(a)**.72,a)
    for z,w,d in levels:
        loop=[]
        for i in range(s.n):
            t=tau*i/s.n
            pull=exp(-((z-1.091)/.093)**2)
            bias=.012*pull*sin(t*2+z*27)
            pinch=.008*pull*(cos(t*5+.54)+.61*cos(t*8+z*29))+.004*sin(t*5+z*37)*exp(-((z-1.31)/.17)**2)
            loop.append(Vector(((w*.5+pinch)*power(cos(t)),(d*.5+pinch)*power(sin(t)),z+bias)))
        rings.append(loop)
    s.bands(rings,coat,True)
    s.anchor="Body"

def leg(s,q,tag,coat,plate):
    s.anchor='Thigh'+tag
    x=q*.109
    cloth(s,[(.165,.105,.126,x,.011),(.236,.127,.149,x,.009),(.258,.15,.156,x,.005),
        (.287,.139,.147,x,.006),(.36,.145,.171,x,.009),(.443,.132,.143,x,-.005),
        (.501,.135,.15,x,-.017),(.545,.149,.157,x,-.012),(.616,.157,.18,x,-.002),
        (.715,.178,.205,q*.101,0),(.819,.185,.225,q*.094,0),
        (.91,.171,.193,q*.088,.009),(.954,.148,.15,q*.083,.017)],coat,83,1.24*q,.009)
    if s.mid and not getattr(s,"portrait_profile",None):
        s.solid((q*.182,.01,.732),(.063,.139,.149),plate,cut=.31)
        s.solid((q*.216,.011,.774),(.027,.12,.042),13,cut=.29)
        s.solid((q*.101,.0,.644),(.19,.22,.028),8,rounds=16)
        if s.near:
            for i in (-1,1):
                s.solid((.212*q,.01+i*.039,.727),(.021,.022,.081),13)
    s.anchor='Leg'+tag
    if s.kind!=0 and not getattr(s,'portrait_profile',None):
        s.solid((x,-.087,.504),(.131,.073,.139),2,cut=.48,bevel=.34)
        if s.mid:s.solid((x,-.116,.511),(.102,.024,.091),plate,cut=.43,bevel=.22)
    s.anchor='Foot'+tag
    s.loft([(.015,.124,.269,x,-.046),(.055,.129,.258,x,-.048),
        (.082,.123,.249,x,-.045),(.107,.119,.193,x,-.019),
        (.153,.105,.141,x,.002),(.224,.12,.147,x,.011)],1,n=s.n,power=.59)
    s.solid((x,-.048,.02),(.132,.282,.04),0,cut=.33)
    if s.mid:
        s.loft([(.19,.119,.141,x,.005),(.221,.131,.16,x,.009),(.24,.132,.162,x,.006)],2,n=14,power=.68)
        for i in range(4):
            for sign in (-1,1):
                s.rod((x-sign*.037,-.078+.004*i,.104+.02*i),(x+sign*.037,-.077+.004*i,.122+.02*i),.007,3,6)
    if s.near:
        for j in range(6):
            s.solid((x,-.141+.038*j,.012),(.134,.022,.021),2,cut=0,bevel=0)

def bind(ob,bones):
    # Mesh construction regions are not exported as extra joints.
    groups={k:ob.vertex_groups.new(name=k) for k in bones
        if k not in ('Face','LipBase','LipTop','LipLine','Tunic')}
    for k in ('Jaw','SmileL','SmileR','CheekL','CheekR','BrowL','BrowR','Head',
              'CreaseL','CreaseR','CuffL','CuffR','ClavicleL','ClavicleR'):
        if k not in groups:groups[k]=ob.vertex_groups.new(name=k)
    for name,_,_,_ in vn_performance.DIGITS:
        for side in ('L','R'):
            if name+side in groups:
                key=name+'Tip'+side
                groups[key]=ob.vertex_groups.new(name=key)
    def assign(i,base,parts):
        parts={k:float(w) for k,w in parts.items() if w>.008}
        total=sum(parts.values())
        for k,w in parts.items():groups[k].add([i],w/max(1,total),'REPLACE')
        if total<1:groups[base].add([i],1-total,'REPLACE')
    for bone in ('LegL','LegR','HandL','HandR'):
        if bone not in groups:groups[bone]=ob.vertex_groups.new(name=bone)
    def mix(z,center,radius):
        a=min(1,max(0,.5+.5*(z-center)/radius))
        return round(a*a*(3-2*a)*40)/40
    for k,indices in bones.items():
        if k=='Face' or k.startswith('Lip'):
            for i in indices:
                x,y,z=ob.data.vertices[i].co
                side='R' if x>=0 else 'L'
                weight=mix(-y,.043,.044)
                lip=k.startswith('Lip')
                jaw={'LipTop':0,'LipBase':.95,'LipLine':.42}.get(k,1-mix(z,1.603,.018))
                smile=(mix(abs(x),.015,.011)*.93 if lip else
                       .88*gauss(abs(x),z,.024,1.606,.017,.014))
                assign(i,'Head',{'Jaw':jaw*(1-smile)*weight,'Smile'+side:smile*weight,
                    'Brow'+side:.85*gauss(abs(x),z,.033,1.686,.026,.009)*weight,
                    'Cheek'+side:.77*gauss(abs(x),z,.041,1.643,.024,.014)*weight})
            continue
        if k=='Tunic':
            for i in indices:
                x,y,z=ob.data.vertices[i].co
                side='R' if x>=0 else 'L'
                assign(i,'Body',{'Root':1-mix(z,1.066,.087),
                    'Clavicle'+side:mix(abs(x),.136,.054)*mix(z,1.405,.096)})
            continue
        digit=next((item for item in vn_performance.DIGITS if k[:-1]==item[0]),None)
        if digit:
            name,_,joint,length=digit
            for i in indices:
                z=ob.data.vertices[i].co.z
                assign(i,k,{name+'Tip'+k[-1]:1-mix(z,joint-length*.46,.014),
                    'Wrist'+k[-1]:mix(z,joint+.005,.011)})
            continue
        # Stiff kneepads follow the bisector of thigh and shin flexion.
        if k.startswith('Leg'):
            groups[k].add(indices,.5,'REPLACE')
            groups['Thigh'+k[-1]].add(indices,.5,'REPLACE')
            continue
        child=None
        if k.startswith('Arm'):child,center,radius='Hand'+k[-1],1.176,.086
        if k.startswith('Thigh'):child,center,radius='Leg'+k[-1],.516,.087
        if not child:
            groups[k].add(indices,1,'REPLACE')
            continue
        for i in indices:
            z=ob.data.vertices[i].co.z
            w=mix(z,center,radius)
            side=k[-1]
            if k.startswith('Thigh'):
                hip=mix(z,.9,.07)
                cuff=.68*exp(-((z-.298)/.064)**2)
                assign(i,k,{'Root':hip,child:(1-w)*(1-cuff),'Cuff'+side:cuff})
            else:
                crease=.61*exp(-((z-1.176)/.054)**2)
                shoulder=.57*mix(z,1.422,.067)
                assign(i,k,{child:(1-w)*(1-crease),'Crease'+side:crease,'Clavicle'+side:shoulder})
