"""VN-04 procedural surface library. Bottom half for swatches, top half for four faces."""
import bpy
import numpy as np
from math import atan2, pi, sin
from pathlib import Path

def write_texture(path, rgb):
    height,width = rgb.shape[:2]
    im=bpy.data.images.new(path.stem,width=width,height=height,alpha=False)
    rgba=np.ones((height,width,4),dtype=np.float32)
    rgba[:,:,:3]=rgb.clip(0,1)
    im.pixels.foreach_set(rgba.ravel())
    im.filepath_raw=str(path)
    im.file_format='PNG'
    im.save()
    bpy.data.images.remove(im)

def noise(rng,res,cells):
    # Periodic smooth value noise
    grid=rng.standard_normal((cells,cells))
    f=np.arange(res)*cells/res
    i=f.astype(int)
    j=(i+1)%cells
    p=f-i
    p=p*p*(3-2*p)
    x=grid[:,i]*(1-p)+grid[:,j]*p
    return x[i,:]*(1-p[:,None])+x[j,:]*p[:,None]

def generate(path,colors,design=None):
    rng=np.random.default_rng(1001076)
    n=256
    image=np.zeros((8*n,8*n,3),np.float32)
    v,u=np.mgrid[0:n,0:n]
    for c,key in enumerate(colors):
        col=np.array(list(bytes.fromhex(key)))/255
        fabric=c in (8,9,10,11,12,13,14,15,29)
        mineral=c in (1,2,3,4,5,24,25,26)
        cloud=noise(rng,n,6)*.016+noise(rng,n,17)*.013+noise(rng,n,53)*.011
        grain=rng.normal(0,.014,(n,n))
        tex=cloud+grain
        if c in (9,10,25,29):
            field=noise(rng,n,5)+.5*noise(rng,n,13)+.23*noise(rng,n,29)
            tex+=np.where(field>.88,.046,np.where(field<-.9,-.065,0))*(1 if c==29 else .62)
        if fabric:
            tex+=.019*np.sin(2*(v-u))+.012*np.sin(1.58*(v+u))
        if mineral:
            tex+=rng.normal(0,.009,(n,1))
        if c==6:
            tex=cloud+.22*np.exp(-((u+v-214)/31)**2)+.082*np.exp(-((u+v-272)/15)**2)
        if c in (16,17,18,19,20):tex*=.4
        y,x=divmod(c,8)
        image[y*n:(y+1)*n,x*n:(x+1)*n]=col+tex[:,:,None]
    # Paint in head-local cylindrical coordinates. Relief and colour share landmarks.
    v,u=np.mgrid[:1024,:512]
    angle=(u/512-.5)*2*np.pi
    z=1.538+.29*v/1024
    x=np.abs(np.sin(angle)*.087)
    for role,base in enumerate(((.706,.459,.328),(.745,.493,.331),(.701,.432,.288),(.771,.528,.385))):
        face=np.full((1024,512,3),base)
        front=np.clip(np.cos(angle)*4,0,1)
        def shade(cx,cz,sx,sz,color):
            g=np.exp(-((x-cx)/sx)**2-((z-cz)/sz)**2)*front
            face[:]+=g[:,:,None]*np.array(color)
        shade(.05,1.639,.034,.024,(.084,.014,.006))
        shade(.036,1.674,.026,.012,(-.105,-.098,-.087))
        shade(.019,1.699,.038,.019,(.041,.038,.034))
        shade(0,1.645,.012,.011,(.095,.029,.017))
        shade(0,1.628,.02,.006,(-.067,-.059,-.042))
        shade(0,1.595,.024,.006,(-.072,-.065,-.041))
        shade(.033,1.658,.023,.004,(-.037,-.029,-.028))
        shade(.07,1.668,.014,.03,(-.045,-.031,-.022))
        # Pigment, warm cheeks and cooler beard shadow. Anatomical creases
        # follow the parametric face so there is no projection across the eyes.
        age=(1.,.46,.22,.65)[role]
        shade(.032,1.670,.017,.006,(-.13,-.11,-.088))
        shade(.033,1.662+.0017*np.sin(x*124),.019,.0011,(-.056,-.046,-.038))
        shade(.033,1.655-.0019*np.sin(x*130),.019,.0013,(-.048*age,-.04*age,-.034*age))
        shade(.018,1.642,.005,.012,(-.075,-.052,-.037))
        shade(.012,1.634,.005,.0024,(-.142,-.109,-.089))
        shade(.027,1.608,.0055,.004,(-.084,-.063,-.054))
        shade(.021+(1.626-z)*.44,1.619,.0029,.014,(-.071*age,-.067*age,-.061*age))
        shade(.006,1.617,.002,.006,(.043,.028,.018))
        shade(.01,1.605,.018,.0052,(-.041,-.099,-.079))
        shade(.013,1.696,.0019,.007,(-.047*age,-.039*age,-.031*age))
        shade(.054,1.625,.022,.015,(-.074,-.061,-.048))
        for j in range(2):
            shade(.018,1.7+j*.006+.0014*np.cos(x*105),.026,.00062,(-.057*age,-.047*age,-.038*age))
        # Cold sockets, warm malar fat pads, the rim of the lips and temple fade.
        shade(.029,1.65,.023,.007,(.042,.015,.004))
        shade(.049,1.661,.011,.004,(-.046,-.042,-.031))
        shade(.034,1.679+.0012*np.cos(x*167),.018,.0009,(-.079,-.069,-.047))
        shade(.018,1.621,.007,.012,(.04,.009,.004))
        shade(.014,1.606,.015,.004,(.011,-.048,-.038))
        shade(.008,1.599,.014,.0016,(.061,.017,.009))
        shade(.02+(1.623-z)*.4,1.61,.0021,.01,(-.057*age,-.033*age,-.027*age))
        shade(.081,1.681,.011,.026,(-.225,-.152,-.108))
        for i in range(3):
            shade(.056,1.666+(i-1)*(.002+(x-.05)*.25),.009,.00062,(-.092*age,-.063*age,-.045*age))
        pores=rng.normal(0,.015,(1024,512))
        mottling=np.random.default_rng(402+role)
        for k,strength in ((23,.011),(61,.009),(141,.006)):
            face+=noise(mottling,1024,k)[:,:512,None]*np.array([1,.71,.49])*strength
        flecks=np.maximum(0,mottling.normal(0,1,(1024,512))-1.85)
        face-=flecks[:,:,None]*np.array([.084,.065,.043])*front[:,:,None]
        pigment=np.random.default_rng(1975+role)
        beard=np.clip((1.621-z)*49+np.clip((x-.049)*23,0,.91),0,1)
        beard*=np.clip((1.654-z)*30,0,1)
        beard+=.5*np.exp(-((z-1.614)/.0046)**2-(x/.026)**4)
        stubble=beard*(.085+np.clip(pigment.normal(0,.108,(1024,512)),0,.26))
        face-=(front*stubble*age)[:,:,None]*np.array([1.,.73,.45])
        jaw=np.clip((1.623-z)*24,0,1)*(.31+.69*np.clip(x/.062,0,1))
        face+=pores[:,:,None]-(jaw*(.104 if role in (0,2) else .047))[:,:,None]
        face-=np.clip((z-1.69)*6,0,.35)[:,:,None]
        image[1024:,512*role:512*(role+1)]=face
    if design:
        design(image)
        write_texture(path,image)
        return
    write_texture(path,image)
    # Packed material breakup. Red is oxide, green is height, blue is exposed edges.
    n=512
    layers=[noise(rng,n,i) for i in (3,8,21,60,157)]
    field=sum(s*k for s,k in zip(layers,(.36,.28,.21,.15,.12)))
    oxide=.5+.29*field+.12*layers[2]
    height=.48+.055*layers[3]+.038*layers[4]+.03*rng.standard_normal((n,n))
    chips=np.clip((field+.32*layers[-1]-.83)*3,0,1)
    for j in range(540):
        length=rng.integers(4,53)
        a=rng.normal(.28,.29) if j%3 else rng.random()*np.pi
        r=np.arange(length)
        y=(rng.integers(n)+np.round(r*np.sin(a)).astype(int))%n
        x=(rng.integers(n)+np.round(r*np.cos(a)).astype(int))%n
        chips[y,x]=rng.uniform(.39,.98)
        height[y,x]*=.6
    write_texture(path.with_name('Weathering.png'),np.stack((oxide,height,chips),axis=-1))

def unwrap(mesh,sculpt):
    layer=mesh.uv_layers.new(name='DongSon')
    grain=mesh.uv_layers.new(name='Detail')
    albedo=mesh.uv_layers[0].data
    human=sculpt.kind in (0,2,3,4)
    for f,c,smooth in zip(mesh.polygons,sculpt.c,sculpt.smooth):
        f.use_smooth=smooth
        axis=max(range(3),key=lambda i:abs(f.normal[i]))
        a,b=(axis+1)%3,(axis+2)%3
        for loop in f.loop_indices:
            p=mesh.vertices[mesh.loops[loop].vertex_index].co
            if c>=32 and len(f.vertices)>4:
                # Planar scalp/chin end caps cannot share the longitudinal mapping.
                albedo[loop].uv=((c-32+.5+2*p.x)/4,.943+p.y*.3)
            elif c>=32:
                angle=atan2(p.x,-p.y)
                if abs(angle)>2.7 and f.center.x*angle<0: angle=-angle
                albedo[loop].uv=((c-32+.5+angle/(2*pi))/4,.5+.5*(p.z-1.538)/.29)
            else:
                zoom=5.04 if human else 1.18
                u=.438*sin(p[a]*zoom+.62*p[b])
                v=.438*sin(p[b]*zoom-.33*p[a])
                albedo[loop].uv=((c%8+.5+u)/8,(c//8+.5+v)/8)
            grain.data[loop].uv=(p[a]*1.62+p[b]*.22,p[b]*1.62-p[a]*.22)
    mesh.uv_layers.active_index=0
    mesh.uv_layers[0].active_render=True
