"""Blender 5.3 background batch. Use -- 1 11 for the ten expansion sets."""
from pathlib import Path
import bpy as b,sys,json
root=Path.cwd()
sys.path.insert(0,str(root/'Tools'))
from world_finish import refine
from world_style import Cast,palette,names,profiles,humans
import vn_tailor,vn_performance
args=list(map(int,sys.argv[sys.argv.index('--')+1:]))
for n,tag in enumerate(profiles,1):
    if not args[0]<=n<args[1]:continue
    src=root/'ArtSource'/tag
    dest=root/'Assets/Roster'/tag
    textile=dest/'Livery.png'
    if not args[2:] or not textile.exists():palette(tag,textile)
    report=dict(json.loads((src/'metrics.json').read_text()))
    for k,name in enumerate(names):
        if args[2:] and k not in args[2:]:continue
        b.ops.wm.open_mainfile(filepath=str(root/'ArtSource/vietnam'/(name+'.blend')))
        b.context.preferences.filepaths.save_version=0
        rig=b.data.objects['Rig']
        rig['collection']=profiles[tag][0]
        mat=b.data.objects[name+'_LOD0'].data.materials[0]
        mat.name=profiles[tag][0]
        tex=next(node for node in mat.node_tree.nodes if node.type=='TEX_IMAGE')
        old=tex.image
        tex.image=b.data.images.load(str(textile))
        b.data.images.remove(old)
        counts=[]
        for lod in range(3):
            ob=b.data.objects[name+'_LOD'+str(lod)]
            mesh,bones=Cast(lod,k,tag).build(ob.name)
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
    (src/'metrics.json').write_text(json.dumps([[k,report[k]] for k in names]))
