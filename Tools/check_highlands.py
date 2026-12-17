"""Check Blender geometry and exported animation tracks against VN-12 sources."""
from pathlib import Path
import bpy as b, json,sys
root=Path.cwd()
sys.path.insert(0,str(Path.home()/'.codex/skills/blender-asset-qa/scripts'))
import qa_check
src=root/'ArtSource/Highlands'
report={}
(root/'QA/tmp/vn13').mkdir(exist_ok=True,parents=True)
for name,counts in json.loads((src/'metrics.json').read_text()).items():
    if '--' in sys.argv and sys.argv[-1]!='--' and name not in sys.argv:continue
    b.ops.wm.open_mainfile(filepath=str(src/(name+'.blend')))
    rig=b.data.objects['Rig']
    rig.data.pose_position='REST'
    b.context.view_layer.update()
    assert counts[0]<=30000 and counts[2]<=3000
    clips={a.name:a.frame_range[:] for a in b.data.actions}
    r=qa_check.run(eps=.00005 if len(clips)>1 else .0005,objects=[name+'_LOD0'],profile='game',max_tris=30000)
    report[name]=dict(stats=counts,clips=clips,qa=r)
    assert not r['errors'], (name,r['errors'])
    print(name,'QA',str(r['errors'])[:165],str(r['warnings'])[:150],flush=True)
    b.ops.wm.read_factory_settings(use_empty=True)
    b.ops.import_scene.fbx(filepath=str(root/'Assets/Highlands'/('Rain'+name+'.fbx')))
    meshes=[o for o in b.data.objects if o.type=='MESH']
    assert len(meshes)==3 and all(len(o.data.uv_layers)==2 for o in meshes)
    report[name]['import']=[a.name for a in b.data.actions]
    assert len(b.data.actions)>=len(clips)
    (root/'QA/tmp/vn13'/('check-'+name+'.json')).write_text(json.dumps(report[name],indent=1))
