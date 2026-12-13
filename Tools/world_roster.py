"""Blender 5.3. Use -- 0 11 for all VN-07 models or append kind indices to limit the job."""
from pathlib import Path
import bpy as b,sys,json
root=Path.cwd()
sys.path.insert(0,str(root/'Tools'))
from world_finish import refine
from world_style import Cast,palette,names,profiles,humans
import vn_tailor,vn_performance,vn07,vn_surface,vn07_fleet
from vietnam import Sculpt,swatches

class Edition:
    def tailor(self):
        index=getattr(self,'country',-1)+1
        if self.kind>=5:vn07_fleet.fleet(self,index)
        if isinstance(self,Cast):super().tailor()
        if self.kind in humans:vn07.headgear(self,index)
        if 5<=self.kind<=8:vn07_fleet.profile(self,index)

class Local(Edition,Sculpt):pass
class World(Edition,Cast):pass
args=[int(x) for x in sys.argv[sys.argv.index('--')+1:] if x!='--paint']
for n,tag in enumerate(['vietnam',*profiles]):
    if not args[0]<=n<args[1]:continue
    src=root/'ArtSource'/tag
    dest=root/'Assets/Roster'/tag
    textile=dest/'Livery.png'
    if not n:textile=root/'Assets/Resources/DongSon.png'
    if not args[2:] or not textile.exists() or '--paint' in sys.argv:
        if n:palette(tag,textile)
        else:vn_surface.generate(textile,swatches,lambda image:vn07.complexion(image,0))
    report={}
    for k,name in enumerate(names):
        if args[2:] and k not in args[2:]:continue
        b.ops.wm.open_mainfile(filepath=str(root/'ArtSource/vietnam'/(name+'.blend')))
        b.context.preferences.filepaths.save_version=0
        rig=b.data.objects['Rig']
        rig['collection']=profiles[tag][0] if n else 'DongSon'
        mat=b.data.objects[name+'_LOD0'].data.materials[0]
        mat.name=rig['collection']
        tex=next(node for node in mat.node_tree.nodes if node.type=='TEX_IMAGE')
        old=tex.image
        tex.image=b.data.images.load(str(textile))
        b.data.images.remove(old)
        counts=[]
        for lod in range(3):
            ob=b.data.objects[name+'_LOD'+str(lod)]
            sculpt=World(lod,k,tag) if n else Local(lod,k)
            mesh,bones=sculpt.build(ob.name)
            if k in humans:vn07.portrait(mesh,n,k)
            prev=ob.data
            ob.vertex_groups.clear()
            ob.data=mesh
            b.data.meshes.remove(prev)
            mesh.materials.append(mat)
            if k in humans:
                vn_tailor.bind(ob,bones)
                vn_performance.occlusion(mesh,lod)
            else:
                for key,inds in bones.items():ob.vertex_groups.new(name=key).add(inds,1,'REPLACE')
            assert all(v.groups and len(v.groups)<=4 for v in mesh.vertices)
            refine(mesh,k,n-1,lod)
            counts.append(len(mesh.loop_triangles))
        print(tag,name,counts,flush=True)
        assert counts[0]<=30000 and counts[2]<=3000
        b.context.view_layer.update()
        b.ops.file.make_paths_relative()
        b.ops.wm.save_as_mainfile(filepath=str(src/(name+'.blend')),compress=True,relative_remap=True)
        b.ops.export_scene.fbx(filepath=str(dest/(name+'.fbx')),apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim_use_all_actions=k in humans,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=.02 if k!=1 else 1.,path_mode='RELATIVE',use_mesh_modifiers=True)
        report[name]=counts
    counts_file=src/'metrics.json'
    previous=dict(json.loads(counts_file.read_text())) if counts_file.exists() else {}
    previous.update(report)
    counts_file.write_text(json.dumps([[k,previous[k]] for k in names]))
