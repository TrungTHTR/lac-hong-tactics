"""Fictional chassis families. Keep motion sockets on the original central body."""
from math import pi,sin,cos

# Side profile, number of bays, outer breadth, arch height, nose overhang, accent.
families=[
 ('terrace',4,.971,.626,.09,10),
 ('wedge',3,1.026,.778,.24,14),
 ('drum',2,.981,.805,.04,12),
 ('pannier',5,.995,.674,.157,13),
 ('facet',2,1.064,.761,.22,24),
 ('wing',3,.986,.701,.12,25),
 ('step',4,1.011,.811,.194,29),
 ('slope',3,.985,.698,.29,8),
 ('bridge',2,1.019,.621,.19,10),
 ('roll',4,1.024,.782,.064,12),
 ('mantle',1,1.108,.804,.27,14),
]

def motor(s,n):
    b,L=s.solid,s.loft
    style,count,width,roof,overhang,col=families[n]
    roof+=(0,-.033,.074,.011)[s.kind-5]
    count+=int(s.kind==6)
    for q in (-1,1):
        for j in range(count):
            step=2.08/count
            y=(j+.5)*step-1.04
            x=q*(width+.704)*.5
            top=roof
            if style in ('terrace','step'):top+=.157*(j/(count-1) if n==0 else (1-j/(count-1)))
            if style in ('wedge','wing','slope'):top+=.132*(1-abs(y)) if n!=7 else .135*y
            low=(.31,.246,.436,.352,.213,.44,.28,.23,.345,.32,.207)[n]
            if style=='bridge':low+=.16*min(1,j)
            w=width-.704
            taper=(.78,.57,.95,.88,.45,.89,.76,.31,.84,.77,.56)[n]
            shift=(.01,.17,0,-.03,.064,-.17,-.13,.24,.01,.039,.17)[n]*step
            if style in ('drum','roll'):
                b((x,y,top-.134),(w+.026,.338,step*.974),col,(pi/2,0,0),rounds=12 if s.mid else 8,trim=4)
                if s.mid:
                    for a in (-1,1):
                        b((x,y+step*.302*a,top-.134),(w+.047,.362,.049),8,(pi/2,0,0),rounds=12,bevel=0)
            else:
                L([(low,w*.74,step*.864,x,y),(.515,w,step*.96,x,y),(top,w*taper,step*.804,x-q*.022,y+shift)],col,
                  n=8 if s.mid else 6,power=.26 if n in (1,3,6,8) else .57,smooth=False,colors=[8,col if j%2==0 else 9])
                if s.mid:
                    b((x-q*.022,y+shift,top+.002),(w*taper*.73,step*.535,.027),10 if j%2 else 25,cut=.32,trim=4)
                    if s.near:
                        for a in (-1,1):
                            b((x-q*.02,y+shift+step*.193*a,top+.017),(w*taper*.561,.019,.015),3,cut=0)
            if s.mid:
                # Continuous trim follows the centre of each outer bay.
                h=top-.134 if style in ('drum','roll') else .5
                b((q*(width-.021),y,h),(.091,step*.541,.074),8,trim=4)
                for a in (-1,1):
                    b((q*(width+.022),y+a*step*.166,h),(.025,.038,.038),4,(0,pi/2,0),rounds=6,bevel=0)
        # Strongly different front fenders and marker lights, visible from the board camera.
        x=q*(.615+.044*cos(n))
        z=(.541,.465,.692,.574,.491,.628,.622,.427,.571,.673,.519)[n]
        b((x,-1.068-overhang*.48,z),(.334+.068*sin(n),.287+overhang,.212+.065*cos(n)),9 if n%2 else col,
          (.18*sin(n),0,q*.181*cos(n)),cut=.37,trim=10)
        if s.mid:
            lamp=-1.176-overhang
            b((x,lamp,z),(.197,.113,.119),1,trim=4)
            for i in range(1+n%3):
                b((x+(i-n%3/2)*.057,lamp-.057,z),(.048,.031,.056),7 if n%3 else 27,(pi/2,0,0),rounds=8,bevel=0)
        if n in (2,3,5,9):
            # Rolled tarp above the rear deck.
            b((q*.673,.733,.874),(.279,.294,.759),12 if n!=5 else 24,(pi/2,0,0),rounds=10,trim=13)
            if s.mid:
                for a in (-1,1):
                    b((q*.673,.733+a*.243,.874),(.29,.309,.051),8,(pi/2,0,0),rounds=12,bevel=0)
        if n in (1,4,6,8,10):
            L([(.6,.317,.72,q*.742,.72),(.89,.276,.629,q*.804,.743),(.969+.1*(n%3),.19,.455,q*.826,.836)],9,n=8,power=.32,smooth=False,colors=[8,col])
    if n in (0,3,4,7,10):
        edge=1.216+overhang
        L([(.257,1.041,.252,0,-edge+.085),(.466,1.246,.389,0,-edge+.107),(.674,1.008,.312,0,-1.025)],25,n=8,power=.34,smooth=False,colors=[8,9])
        if s.mid:
            b((0,-edge+.008,.47),(.751,.215,.163),1,trim=3)
            for j in range(7):
                b(((j-3)*.095,-edge-.092,.47),(.03,.047,.115),4,bevel=0)

# Distinct planforms. All coordinates describe the decoration of a fictional miniature.
def air(s,n):
    P,B=s.prism,s.solid
    ext,tip,root,trail,fin=[
      (1.38,.56,-.87,.94,.78),(1.87,.37,-.52,1.19,.54),
      (1.48,1.08,-1.23,1.29,.92),(1.95,.15,-.46,.77,.66),
      (1.67,.71,-.88,1.27,1.08),(1.58,1.03,-1.23,1.41,.64),
      (1.81,.68,-1.08,1.12,.95),(1.4,.88,-1.19,1.46,.46),
      (1.88,.39,-.68,1.02,.75),(1.59,.81,-1.15,1.35,1.14),
      (1.86,-.22,-.69,1.02,.59)][n]
    for q in (-1,1):
        # Chines, cranked outer panels and contrasting tip paint.
        points=[(.119,root),(.647,root*.44),(ext,tip),(ext-.037,tip+.227),(.838,trail),(.198,trail-.08)]
        if n in (0,3,5,7,9):points.pop(1)
        P([(q*x,y) for x,y in points],.404,.163,25 if n%2 else 24,26)
        if s.mid:
            P([(q*(ext-.231),tip-.057),(q*(ext-.014),tip+.011),(q*(ext-.054),tip+.192),(q*(ext-.236),tip+.163)],.489,.021,22 if n%2 else 11)
        if n in (1,2,5,8,9):
            P([(q*.087,-1.12),(q*.689,-.605),(q*.692,-.479),(q*.1,-.66)],.466,.071,24,26)
        if n in (0,4,6,7,10):
            B((q*.587,.604,.442),(.189,.196,1.212),25,(pi/2,0,0),rounds=12,trim=4)
        if s.mid:
            for j in range(4):
                B((q*.211,.405+.076*j,.559),(.139,.032,.048),3,(0,q*.27,0),bevel=0)
    # The upper tail is clear of the shared animation sockets.
    for p in s.v:
        if p.z>.828:
            if n%4:p.x*=1+(p.z-.828)*((n%4)-1.46)*.92
            p.z=.828+(p.z-.828)*fin*1.32

def marine(s,n):
    B,L=s.solid,s.loft
    wide,forward,h,shift=[
        (.204,1.49,.552,-.063),(.382,1.269,.443,.088),(.194,1.645,.73,.143),
        (.236,.795,.604,-.226),(.31,1.411,.646,.17),(.152,.948,.515,-.067),
        (.274,1.666,.541,.038),(.357,1.885,.373,.18),(.41,.54,.565,-.24),
        (.248,1.064,.684,-.09),(.314,1.327,.461,-.19)][n]
    for q in (-1,1):
        x=q*(.45+wide*.355)
        if n in (1,4,6,7,10):
            L([(.065,wide*.624,forward+.74,x,.59-forward*.37),(.256,wide,forward+1.263,x,.643-forward*.5),(h,wide*.873,forward+1.338,x,.644-forward*.5)],
              25,n=10,power=.64,smooth=False,colors=[24,25])
        else:
            B((x,.373,.374),(wide,.298,2.461),25 if n!=3 else 13,(pi/2,0,0),rounds=12,trim=4)
        # Elevated bridge wings, pilasters and angled window strips.
        x=q*(.339+wide*.229)
        z=.896+.076*(n%3)
        B((x,shift-.129,z),(wide+.074,.473,.402),25,cut=.371,trim=26)
        B((x,shift-.129,z+.139),(wide+.091,.51,.082),6,cut=.34)
        B((x,shift-.129,z+.209),(wide+.122,.555,.065),26,trim=4)
        if s.mid:
            for j in range(3):
                B((x+q*(wide*.5+.044),shift-.241+j*.106,z+.14),(.026,.025,.111),4,bevel=0)
        if n in (0,2,5,8,9):
            B((q*.244,.566,1.106),(.188,.21,.471+.178*(n%2)),24,rounds=10,trim=3)
        if s.mid:
            for j in range(3):
                B((q*.16,-.906+.062*j,.538),(.126,.037,.082),24,bevel=0)
    if n in (1,3,4,6,7,10):
        s.ball((0,.174,1.748),(.471,.406,.329 if n in (1,7) else .217),26,n=14)
    else:
        for q in (-1,1):s.rod((0,.179,1.473),(q*.28,.18,1.862+.164*sin(n)),.041,3,7)

def fleet(s,n):
    s.anchor='Root'
    if s.kind==9:air(s,n)
    elif s.kind==10:marine(s,n)
    else:motor(s,n)

# Shape the upper silhouette independently of the running gear. The shared
# carrier sockets stay on the lower body, so riders keep their reference pose.
def profile(s,n):
    breadth,stretch,rake,height=[
        (.93,1.08,.14,.89),(1.24,.87,-.18,.85),(.87,1.11,.07,1.10),
        (1.07,.94,.28,1.02),(1.27,.91,.16,.84),(.81,1.05,-.22,1.12),
        (1.02,.89,-.24,1.12),(.79,1.15,.34,.92),(1.19,1.03,.19,.8),
        (.96,.84,-.26,1.19),(1.28,.76,.08,.96)][n]
    for v in s.v:
        h=v.z-.763
        if h<=0:continue
        blend=min(1,h/.129)
        v.x*=1+blend*(breadth-1)
        v.y=v.y*(1+blend*(stretch-1))+rake*h
        v.z=.763+height*h
    # Replace the common bright enamel accents with the collection's livery.
    for i,c in enumerate(s.c):
        if c==27:s.c[i]=(27,10,22,15,8,26,22,3,25,14,13)[n]
