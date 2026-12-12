"""Vietnam miniatures. External trim, inspection covers, tie-downs and deck furniture."""
from math import pi, sin, cos, tau

def finish(s):
    if not s.mid or s.kind in (0,2,3,4):return
    box,rod=s.solid,s.rod
    def line(a,b,width=.012,c=2):
        rod(a,b,width,c,6)
    for q in (-1,1):
        if s.kind==1:
            # Cladding and reveals around the command room
            for i in range(4):
                box((q*.504,-.816,.254+i*.096),(.281,.042,.078),25,bevel=.16)
                box((q*.668,-.293+i*.271,1.358),(.03,.028,.181),4)
            box((q*.16,-.931,.433),(.028,.035,.124),14)
            for i in range(6):
                box((q*.298,-.285+i*.171,1.521),(.45,.14,.023),25,trim=4)
            if s.near:
                for i in range(6):
                    box((q*.877,-.794,.302+.08*i),(.206,.025,.038),1,bevel=0)
        elif s.kind<=8:
            if s.near:
                if s.kind==5:
                    # Raised access panel, contrasting hinge pins, twin cargo straps.
                    box((q*.217,.582,1.205),(.267,.174,.039),8,trim=10)
                    for j in range(5):
                        box((q*.217,.532+.026*j,1.228),(.195,.014,.016),3,cut=0)
                    for j in range(2):
                        box((q*.666,.32*j-.021,.96),(.151,.047,.219),8)
                        box((q*.739,.32*j-.022,.974),(.026,.067,.055),4,trim=3)
                    for j in range(4):
                        box((q*.492,-.458+.14*j,1.092),(.129,.018,.032),8,(0,q*.18,q*.186))
                if s.kind==6:
                    for j in range(6):
                        box((q*.342,.374+.054*j,1.141),(.212,.023,.032),3,trim=10)
                if s.kind==7:
                    box((q*.287,.247,1.167),(.219,.247,.044),29,trim=10)
                    for j in range(4):
                        box((q*.284,.193+.041*j,1.191),(.145,.023,.018),8)
                if s.kind==8:
                    s.anchor='Lift'
                    for j in range(3):
                        y=-.408+j*.293
                        box((q*.323,y,1.614-.509*(y+.139)),(.504,.036,.115),8,(-.471,0,0),trim=10)
                    s.anchor='Root'
            # Soft field roll compressed by two canvas straps
            x=q*.642
            box((x,.703,.739),(.21,.218,.682),13 if s.kind%2 else 12,
                (pi/2,0,0),rounds=12,trim=14)
            for i in (-1,1):
                box((x,.703+i*.212,.739),(.225,.234,.043),8,(pi/2,0,0),rounds=12)
                box((x,.702+i*.212,.857),(.074,.057,.021),3,trim=4)
            if not s.near:continue
            for j in range(5):
                y=-.859+.429*j
                box((q*.863,y,.507),(.019,.191,.074),8,trim=10)
                for i in (-1,1):
                    box((q*.875,y+.066*i,.512),(.024,.024,.016),4,(0,pi/2,0),rounds=6)
                line((q*.876,y-.078,.578),(q*.876,y+.075,.578),.021,3)
            for j in range(6):
                for i in range(6):
                    a=i*tau/6
                    y=-.875+j*.35+.041*cos(a)
                    box((q*.866,y,.242+.041*sin(a)),(.016,.016,.014),4,(0,pi/2,0),rounds=6,bevel=0)
            for i in range(8):
                x=q*(.056+.044*i)
                line((x,-1.057,.626),(x,-.843,.715),.014,8)
            for i in range(3):
                x=q*(.573+i*.044)
                line((x,-1.169,.53),(x,-1.169,.601),.009,2)
            for y in (-.46,-.18,.10):
                box((q*.69,y,.648),(.209,.251,.058),8,trim=11)
                box((q*.69,y,.684),(.164,.206,.026),29,trim=10)
                box((q*.754,y,.701),(.031,.116,.017),3)
        elif s.kind==9:
            # Wing skin seams, edge strips and canopy framing
            def panel(points,w=.009,col=1):
                for a,b in zip(points,points[1:]):
                    line((a[0]*q,a[1],.498),(b[0]*q,b[1],.498),w,col)
            panel([(.517,-.362),(1.195,.44),(1.195,.896),(.51,.779),(.517,.547)])
            panel([(.497,.664),(1.194,.787)],.018,26)
            panel([(.975,.201),(.978,.86)])
            panel([(1.103,.352),(1.103,.707),(.993,.683)])
            if s.near:
                for j in range(15):
                    x=.557+j*.044
                    box((q*x,.761+j*.0076,.501),(.013,.013,.009),5,rounds=6,bevel=0)
                for j in range(6):
                    y=-.12+j*.071
                    box((q*.232,y,.586-.095*y),(.117,.024,.057),1,(0,q*.31,.05))
                for y in (-.53,-.864):
                    prev=None
                    for i in range(9):
                        t=i*pi/16
                        p=(q*.151*cos(t),y,.635+.165*sin(t))
                        if prev:line(prev,p,.014,24)
                        prev=p
                for j in range(5):
                    line((q*.5,1.332+j*.041,1.061),(q*.523,1.324+j*.041,1.099),.013,15)
        else:
            # Railing, side cabin windows and life rings
            for i in range(1,7):
                u=i/7
                x=q*.488*(1-u)
                y=-.76-u*1.284
                line((x,y,.452),(x,y,.594),.014,5)
            line((q*.488,-.76,.543),(0,-2.044,.546),.012,4)
            for i in range(4):
                box((q*.441,-.491+i*.148,1.041),(.033,.025,.134),26)
                box((q*.332,-.416+i*.094,.704),(.113,.072,.081),6,trim=4)
            for i in range(12):
                a=i*tau/12
                b=(i+1)*tau/12
                line((q*.449,-.26+.079*cos(a),.868+.079*sin(a)),
                   (q*.449,-.26+.079*cos(b),.868+.079*sin(b)),.042,21 if i%3==0 else 27)
            if s.near:
                line((q*.488,-.76,.54),(q*.488,1.472,.54),.013,4)
                for j in range(7):
                    box((q*.12,.39+j*.047,1.111),(.18,.02,.024),3)
                for j in range(10):
                    box((q*.384,.737+j*.076,.506),(.032,.044,.011),23,bevel=0)
