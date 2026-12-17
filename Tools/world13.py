"""VN-13.1: generate selected national collections without replacing VN-07 or VN-13."""
from pathlib import Path
import sys
from functools import partial
root=Path.cwd()
sys.path.insert(0,str(root/'Tools'))
import numpy as np
from highlands import Highlands,export_set,silk13,vn07,vn07_fleet
from world_style import Cast,profiles,humans,palette,rgb

class Expedition(Cast,Highlands):
    def solid(self,pos,size,mat,rot=(0,0,0),cut=.23,rounds=0,bevel=.10,trim=None):
        # The five-bay Heather hull needs fewer subdivisions on its small fittings.
        if self.country==2 and 5<=self.kind<=8 and self.near:
            if min(size)<.04 and rounds:rounds=min(rounds,5)
            if min(size)<.04:bevel=0
        super().solid(pos,size,mat,rot,cut,rounds,bevel,trim)

    def field_cap(self):
        # A soft, off-centre crown over the tied hair, with national piping.
        n=self.country
        dx=(.032,-.025,.044,-.017,.051,-.03,.015,-.036,.034,-.022)[n]
        c=(12,9,22,8,24,9,13,24,14,9)[n]
        sides=(24,14,8)[self.lod]
        self.loft([(1.708,.207,.231),(1.722,.219,.238),(1.753,.241,.249,dx*.34,0),
                   (1.789,.236,.212,dx,.008),(1.807,.156,.149,dx,.013)],c,n=sides,colors=[1,c,c,c])
        if self.mid:
            if n in (0,3,5,6,7,9):
                self.solid((0,-.114,1.713),(.178,.121,.012),c,(.106,0,0),rounds=12)
            self.badge(-.026,-.124,1.743,.041,.025)

    def tailor(self):
        n,k=self.country+1,self.kind
        if k in humans:
            self.costume(k)
        elif k==1:
            self.anchor='Root'
            self.lodge()
        else:
            vn07_fleet.fleet(self,n)
            self.trim(k)
            silk13.fittings(self)
        Cast.tailor(self)
        if k in (0,2,4):vn07.headgear(self,n)
        if 5<=k<=8:vn07_fleet.profile(self,n)

def finish(image,cols):
    # Preserve each atlas's palette, woven insignia, skin and camouflage.
    base=image.copy()
    silk13.tone(image)
    image[1024:]=.67*base[1024:]+.33*image[1024:]
    # Keep cheek pigment and the softer modelling around the militia mouth.
    image[1024:,1024:1536]=.22*base[1024:,1024:1536]+.78*image[1024:,1024:1536]
    for index in (9,10,11,14,15,16,17,18,20,29,30):
        y,x=divmod(index,8)
        tile=np.s_[256*y:256*y+256,256*x:256*x+256]
        pattern=image[tile]-image[tile].mean(axis=(0,1))
        color=rgb(cols[24 if index==30 else index])
        image[tile]=color+.78*pattern+.32*(base[tile]-base[tile].mean(axis=(0,1)))

def touch_up(name,rig,src,out):
    import bpy as b
    from world_finish import separate
    from world_style import names
    k=names.index(name)
    for level in range(3):
        ob=b.data.objects[name+'_LOD'+str(level)]
        mesh=ob.data
        # Seat the helmet clip and woven patch against the cloth.
        if level<2 and k in (3,4):
            # These are respectively an 8-vertex rectangular insignia and a
            # 16-vertex helmet strip. Move the island, never the skin below it.
            import bmesh
            from mathutils import Vector
            bm=bmesh.new()
            bm.from_mesh(mesh)
            for v in bm.verts:
                if v.tag or v.co.z<1.70:continue
                stack=[v]
                group=[]
                while stack:
                    vertex=stack.pop()
                    if vertex.tag:continue
                    vertex.tag=True
                    group.append(vertex)
                    stack.extend(e.other_vert(vertex) for e in vertex.link_edges)
                p=sum((w.co for w in group),Vector())/len(group)
                if k==4 and len(group)==16 and abs(p.x)<.003 and abs(p.y-.023)<.004 and p.z>1.82:
                    for w in group:mesh.vertices[w.index].co.z+=1.825-p.z
                if k==3 and len(group)==8 and abs(p.x+.026)<.013 and abs(p.z-1.743)<.01 and p.y<-.114:
                    for w in group:mesh.vertices[w.index].co.y+=.003
            bm.free()
            mesh.update()
        if level==0:
            margin=.00006 if k in humans else .00055
            if src.name=='china' and k in (0,2):margin=.000091
            separate(mesh,margin,ob)
    rig.data.pose_position='POSE'
    save_model(name,k,src,out)

def save_model(name,k,src,out):
    import bpy as b
    b.context.scene.frame_set(1)
    b.context.preferences.filepaths.save_version=0
    b.ops.wm.save_as_mainfile(filepath=str(src/(name+'.blend')),compress=True)
    b.ops.export_scene.fbx(filepath=str(out/('Rain'+name+'.fbx')),apply_scale_options='FBX_SCALE_ALL',
        add_leaf_bones=False,bake_anim_use_all_actions=k in humans,bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=.012,path_mode='RELATIVE',use_mesh_modifiers=True)

def make(tag,selected):
    src=root/'ArtSource/Highlands'/tag
    out=root/'Assets/Highlands'/tag
    for p in (src,out):p.mkdir(parents=True,exist_ok=True)
    cloth=out/'RainLivery.png'
    if not cloth.exists() or not selected:palette(tag,cloth,finish)
    export_set(src,out,cloth,root/'ArtSource'/tag,partial(Expedition,tag=tag),profiles[tag][-1],selected)

if __name__=='__main__':
    tag,*kinds=sys.argv[sys.argv.index('--')+1:]
    if kinds==['--fit-cap']:
        import bpy as b,vn_motion
        src=root/'ArtSource/Highlands'/tag
        b.ops.wm.open_mainfile(filepath=str(src/'Commander.blend'))
        vn_motion.ground(b.data.objects['Rig'],b.data.objects['Commander_LOD0'],fit_cap=True)
        save_model('Commander',0,src,root/'Assets/Highlands'/tag)
    elif kinds==['--paint']:
        palette(tag,root/'Assets/Highlands'/tag/'RainLivery.png',finish)
    else:make(tag,list(map(int,kinds)))
