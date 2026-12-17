"""VN-13, Blender 5.3. Build variants from immutable Vietnamese animation masters.
blender -b --factory-startup -P Tools/highlands.py -- [optional kind indices]
"""
from pathlib import Path
from mathutils import Vector
from math import pi, tau, cos, sin, exp
import sys,json,bpy as b,numpy as np
root=Path.cwd()
sys.path.insert(0,str(root/'Tools'))
import silk13, vn07,vn07_fleet,vn_surface,vn_detail,vn_performance,vn_tailor
from vietnam import Sculpt,swatches
from world_style import names,humans
from world_finish import refine
src=root/'ArtSource/Highlands'
out=root/'Assets/Highlands'
for folder in (src,out):folder.mkdir(exist_ok=True)
textile=root/'Assets/Resources/MonsoonCloth.png'

def dye(im):
    vn07.complexion(im,0)
    rng=np.random.default_rng(1312)
    # Batik foliage, broken shapes and frayed seams on the camouflage swatch.
    y,x=np.mgrid[:256,:256]
    patch=im[768:1024,1280:1536]
    for _ in range(76):
        a=rng.uniform(0,tau)
        dx,dy=x-rng.uniform(0,256),y-rng.uniform(0,256)
        u,v=dx*cos(a)-dy*sin(a),dx*sin(a)+dy*cos(a)
        leaf=(u/rng.uniform(14,54))**2+abs(v-.003*u*u)/rng.uniform(4,16)<1
        patch[leaf]*=np.array([(1.38,1.23,.91),(.53,.62,.52),(.84,.91,.69)][rng.integers(3)])
    # Softer light around the cheek and lip of the militia portrait.
    face=im[1024:,1024:1536]
    z,t=np.mgrid[1.538:1.828:1024j,-np.pi:np.pi:512j]
    for h,w,amount in [(1.605,.005,(.09,-.055,-.033)),(1.642,.024,(.065,.013,.009))]:
        face+=np.exp(-((z-h)/w)**2-(t/(.23 if h<1.61 else .75))**2)[:,:,None]*amount

    silk13.tone(im)

class Highlands(Sculpt):
    portrait_profile=staticmethod(silk13.profile)
    def human(self):
        silk13.dress(self)
    def __init__(self,lod,k):
        super().__init__(lod,k)
        if k in humans and self.near:self.n=14
    def solid(self,pos,size,mat,rot=(0,0,0),cut=.23,rounds=0,bevel=.10,trim=None):
        if self.kind in humans and min(size)<.025 and not rounds:
            bevel=0
            if min(size)<.014:cut=0
        super().solid(pos,size,mat,rot,cut,rounds,bevel,trim)
    def loft(self,levels,mat,n=0,power=1,colors=(),smooth=True):
        if self.kind==5 and len(levels)==4 and levels[0][0]==.785:
            levels=[(.785,1.138,1.411,0,.073),(.934,1.26,1.59,0,.086),
                    (1.035,1.19,1.46,0,.115),(1.154,.98,1.25,0,.168),(1.209,.772,.999,0,.207)]
            n,power,smooth,colors=(22 if self.mid else 10),.83,True,[8,29,29,10]
        super().loft(levels,mat,n,power,colors,smooth)
    def tailor(self):
        k=self.kind
        if k in humans:
            self.costume(k)
        elif k==1:self.lodge()
        else:
            vn07_fleet.fleet(self,0)
            self.trim(k)
            silk13.fittings(self)
            if k<=8:vn07_fleet.profile(self,0)

    def costume(self,k):
        B,L=self.solid,self.loft
        if not self.mid:return
        self.anchor='Body'
        if k==0:
            # Chest sash and officer's map case.
            B((-.176,.033,.977),(.088,.189,.191),28,(0,-.09,0),trim=14)
            B((-.222,.033,1.015),(.021,.175,.066),13)
            B((-.234,.03,.988),(.01,.031,.029),23)
            for q in (-1,1):
                self.rod((.152,-.099,1.465+q*.003),(-.155,-.14,1.019+q*.003),.025,28,6)
            self.anchor='Head'
            L([(1.745,.211,.24),(1.766,.222,.242)],22,n=16)
        if k==4:
            # Coiled rope and shoulder markers.
            for j in range(3):
                for i in range(12):
                    def at(t):return (.148+.079*cos(t),.313+j*.014,1.299+.157*sin(t))
                    self.rod(at(i*tau/12),at((i+1)*tau/12),.021,14+j%2,5)
            for q in (-1,1):
                B((q*.134,.292,1.434),(.03,.057,.218),27,bevel=0)
    def patch(self,x,y,z,w,h):
        if self.kind!=1 or self.anchor!='Body':
            return super().patch(x,y,z,w,h)
        # Flag stays attached at the pole. Only its cloth and insignia rotate.
        def at(u,v):
            return Vector((x+u,y+.047*sin(u*9)+.018*sin(u*14+v*6),z+v+.021*sin(u*8)))
        rings=[]
        for i in range(19 if self.mid else 7):
            u=w*(i/(18 if self.mid else 6)-.5)
            rings.append([at(u,v)+Vector((0,s,0)) for s,v in ((-.008,-h*.5),(.008,-h*.5),(.008,h*.5),(-.008,h*.5))])
        self.bands(rings,22,True)
        for side in (-1,1):
            start=len(self.v)
            self.star((0,0,0),.152,front=True)
            for j in range(start,len(self.v)):
                p=self.v[j]
                self.v[j]=at(p.x,p.z)+Vector((0,.011*side+p.y,0))
    def lodge(self):
        B=self.solid
        for w,d,z,y in [(2.496,1.96,1.076,0),(1.649,1.41,1.568,.153)]:
            self.loft([(z-.075,w,d,0,y),(z-.034,w,d,0,y),(z+.115,w-.506,d-.51,0,y)],
                      9,8,.16,[14,9],False)
            if self.mid:
                for q in (-1,1):
                    for j in range(-7,8):
                        x=j*(w-.67)/19
                        self.rod((x,y+q*(d/2-.073),z+.009),(x,y+q*(d/2-.31),z+.117),.035,10,5)
        if self.mid:
            for q in (-1,1):
                B((q*.68,-.792,.548),(.666,.102,.351),28,cut=.18)
                for j in range(6):
                    B((q*(.424+j*.105),-.851,.546),(.076,.048,.289),15 if j%3 else 27,bevel=0)
                for j in range(3):
                    B((q*(.71+j*.162),-1.0,.117),(.214,.239,.204),13,cut=.51,bevel=.53)
    def trim(self,k):
        B=self.solid
        if k<=8:
            # Different baggage silhouettes per vehicle, canvas rolls with straps.
            for q in (-1,1):
                y=[.623,-.38,.722,.47][k-5]
                x=q*(.786 if k!=8 else .848)
                h=.875 if k!=7 else .962
                r=.256 if k!=6 else .193
                if self.mid:silk13.canvas(self,q,x,y,h,r,14 if q<0 else 13)
                else:B((x,y,h),(r,r,.623),13,(pi/2,0,0),rounds=6)
                if self.mid:
                    for t in (-1,1):
                        B((x,y+t*.185,h),(r+.014,r+.014,.042),28,(pi/2,0,0),rounds=12,bevel=0)
                    for j in range(4):
                        B((q*.862,-.72+j*.43,.38),(.213,.291,.049),3,(0,0,q*.11),bevel=0)
        elif k==9 and self.mid:
            for q in (-1,1):
                for i in range(4):
                    self.rod((q*(.65+i*.091),.605,.491),(q*(.803+i*.091),.827,.514),.024,14 if not i else 4,6)
                B((q*1.428,.848,.534),(.098,.083,.048),7,rounds=8)
        elif k==10 and self.mid:
            for q in (-1,1):
                for j in range(3):
                    x,y,z=q*.637,-.383+.548*j,.397
                    for i in range(10):
                        def point(t):return (x,y+.075*cos(t),z+.075*sin(t))
                        self.rod(point(i*tau/10),point((i+1)*tau/10),.038,21 if i%3==0 else 27,6)
                    self.rod((q*.477,y,.42),(x,y,.47),.024,3)
                for j in range(6):B((q*.374,-.414+.138*j,.811),(.059,.077,.112),6,bevel=0)

def movement(rig,k):
    # Offsets in local bone space. Preserve gesture cues, planted feet and release markers.
    if k==1:
        b.context.view_layer.objects.active=rig
        rig.select_set(True)
        b.ops.object.mode_set(mode='EDIT')
        mast=rig.data.edit_bones['Body']
        mast.head=(.493,.204,2.178)
        mast.tail=(.493,.204,2.38)
        b.ops.object.mode_set(mode='OBJECT')
    for a in b.data.actions:
        end=a.frame_range[1]
        for layer in a.layers:
            for strip in layer.strips:
                for bag in strip.channelbags:
                    for curve in bag.fcurves:
                        axis=curve.array_index
                        if k==1 and curve.data_path.startswith('pose.bones["Root"]'):
                            for key in curve.keyframe_points:
                                key.co.y=key.handle_left.y=key.handle_right.y=0
                            curve.update()
                        if not curve.data_path.endswith('rotation_euler'):continue
                        for key in curve.keyframe_points:
                            p=tau*(key.co.x-1)/(end-1)
                            v=0
                            def joint(s):return '["'+s+'"]' in curve.data_path
                            if k in humans:
                                if a.name in ('Idle','Ride','Signal'):
                                    strength=[.63,0,.86,.81,.93][k]
                                    # Unequal pauses between glances, with the shoulders trailing.
                                    p+=.31*sin(p+.5*k)+.105*sin(2*p-.34*k)
                                    if joint('Head'):v=[.048*sin(2*p+.3*k),.135*sin(p)+.06*sin(2*p),.052*sin(p+.3*k)][axis]*strength
                                    if joint('Body'):v=[.021*sin(p)+.008*sin(2*p),.038*sin(p-.5),.018*sin(p+.2)][axis]*strength
                                    if joint('Jaw'):v=[.012*(1-cos(p)),0,.002*sin(p)][axis]
                                if a.name=='Travel' and joint('Body'):
                                    v=[.022*cos(2*p-.54),.048*sin(p-.3),.022*cos(p-.42)][axis]
                                if a.name in ('Climb','Lob','Burst') and joint('Head'):
                                    v=[-.036*sin(p),.052*(1-cos(p)),.017*sin(2*p)][axis]
                                if a.name=='Travel' and (joint('CuffR') or joint('CuffL')):
                                    v=[.036*sin(2*p+.52),.024*cos(p),0][axis]
                                if a.name=='Travel' and joint('Head'):v=[.046*sin(2*p),.053*sin(p),.03*cos(p)][axis]
                            elif joint('Root') and k>=5:
                                if k==9:v=[.054*sin(p),.066*sin(p),.088*sin(2*p)][axis]
                                elif k==10:v=[.037*sin(2*p),.028*cos(p),.047*sin(p+.24)][axis]
                                else:v=[.004*sin(6*p),0,.005*cos(4*p)][axis]
                            if k==1 and joint('Body'):v=[.045*sin(2*p),.122*sin(p)+.038*sin(2*p),.032*cos(p)][axis]
                            if v:
                                key.co.y+=v
                                key.handle_left.y+=v
                                key.handle_right.y+=v
                        curve.update()

def export_set(src,out,textile,master,maker,country,args):
    metrics=src/'metrics.json'
    stats=json.loads(metrics.read_text()) if metrics.exists() else {}
    for k,name in enumerate(names):
        if args and k not in args:continue
        b.ops.wm.open_mainfile(filepath=str(master/(name+'.blend')))
        b.context.preferences.filepaths.save_version=0
        rig=b.data.objects['Rig']
        material=b.data.objects[name+'_LOD0'].data.materials[0]
        tex=next(node for node in material.node_tree.nodes if node.type=='TEX_IMAGE')
        previous=tex.image
        tex.image=b.data.images.load(str(textile))
        if not previous.users:b.data.images.remove(previous)
        counts=[]
        for lod in range(3):
            obj=b.data.objects[name+'_LOD'+str(lod)]
            sculpt=maker(lod,k)
            mesh,bones=sculpt.build(obj.name)
            old=obj.data
            obj.vertex_groups.clear()
            obj.data=mesh
            b.data.meshes.remove(old)
            mesh.materials.append(material)
            if k in humans:vn_tailor.bind(obj,bones)
            else:
                for key,ids in bones.items():obj.vertex_groups.new(name=key).add(ids,1,'REPLACE')
            assert all(v.groups and len(v.groups)<=4 for v in mesh.vertices)
            refine(mesh,k,country,lod)
            vn_performance.occlusion(mesh,lod)
            counts.append(len(mesh.loop_triangles))
        movement(rig,k)
        if k in humans:
            import vn_motion
            b.context.view_layer.update()
            vn_motion.ground(rig,b.data.objects[name+'_LOD0'],fit_cap=country>=0 and k==0)
        assert counts[0]<=30000 and counts[2]<=3000,(name,counts)
        stats[name]=counts
        print('VN13',name,counts,flush=True)
        b.context.scene.frame_set(1)
        b.ops.file.make_paths_relative()
        b.ops.wm.save_as_mainfile(filepath=str(src/(name+'.blend')),compress=True,relative_remap=True)
        b.ops.export_scene.fbx(filepath=str(out/('Rain'+name+'.fbx')),apply_scale_options='FBX_SCALE_ALL',
            add_leaf_bones=False,bake_anim_use_all_actions=k in humans,bake_anim_use_nla_strips=False,
            bake_anim_simplify_factor=.012,path_mode='RELATIVE',use_mesh_modifiers=True)
        metrics.write_text(json.dumps(stats,indent=2))

if __name__=="__main__":
    args=[int(i) for i in sys.argv[sys.argv.index('--')+1:]] if '--' in sys.argv else []
    if not args or 0 in args or not textile.exists():
        colors=swatches.copy()
        colors[9:16]=['425234','718152','a2ac70','514937','766140','a08354','d4bb7d']
        colors[29:31]=['687247','303e59']
        vn_surface.generate(textile,colors,dye)
    export_set(src,out,textile,root/'ArtSource/vietnam',Highlands,-1,args)
