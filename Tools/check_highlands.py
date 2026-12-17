"""Check Blender geometry and exported animation tracks against VN-12 sources."""
from pathlib import Path
import bpy as b, json,sys
root=Path.cwd()
sys.path.insert(0,str(Path.home()/'.codex/skills/blender-asset-qa/scripts'))
import qa_check
world='--world' in sys.argv
tag=sys.argv[sys.argv.index('--world')+1] if world else ''
src=root/'ArtSource/Highlands'/tag
out=root/'Assets/Highlands'/tag
reports=root/'QA/tmp'/('world13' if world else 'vn13')/tag
report={}
reports.mkdir(exist_ok=True,parents=True)
for name,counts in json.loads((src/'metrics.json').read_text()).items():
    path=reports/('check-'+name+'.json')
    latest=max((src/(name+'.blend')).stat().st_mtime_ns,
               (out/('Rain'+name+'.fbx')).stat().st_mtime_ns)
    previous=None
    if world and '--repair' in sys.argv and path.exists() and path.stat().st_mtime_ns>=latest:
        previous=json.loads(path.read_text())['qa']
        if previous['pass']:continue
    if not world and '--' in sys.argv and sys.argv[-1]!='--' and name not in sys.argv:continue
    b.ops.wm.open_mainfile(filepath=str(src/(name+'.blend')))
    rig=b.data.objects['Rig']
    rig.data.pose_position='REST'
    b.context.view_layer.update()
    assert counts[0]<=30000 and counts[2]<=3000
    clips={a.name:a.frame_range[:] for a in b.data.actions}
    r=previous or qa_check.run(eps=.00005 if len(clips)>1 else .0005,objects=[name+'_LOD0'],profile='game',max_tris=30000)
    if world and '--repair' in sys.argv and r['errors']:
        sys.path.insert(0,str(root/'Tools'))
        from world13 import touch_up
        touch_up(name,rig,src,out)
        rig.data.pose_position='REST'
        b.context.view_layer.update()
        r=qa_check.run(eps=.00005 if len(clips)>1 else .0005,objects=[name+'_LOD0'],profile='game',max_tris=30000)
    report[name]=dict(stats=counts,clips=clips,qa=r)
    if not world:assert not r['errors'], (name,r['errors'])
    if world:
        for level,count in enumerate(counts):
            obj=b.data.objects[name+'_LOD'+str(level)]
            assert len(obj.data.loop_triangles)==count and len(obj.data.uv_layers)==2
            assert all(0<len(v.groups)<=4 for v in obj.data.vertices)
            tex=next(node.image for node in obj.data.materials[0].node_tree.nodes if node.type=='TEX_IMAGE')
            assert Path(b.path.abspath(tex.filepath)).resolve()==out/'RainLivery.png'
        if name in ('Commander','Infantry','Militia','Engineer'):
            assert set(clips)=={'Idle','Signal','Travel','Burst','Lob','Climb','Ride','Fall'}
        else:assert len(clips)==1
    print(name,'QA',str(r['errors'])[:165],str(r['warnings'])[:150],flush=True)
    b.ops.wm.read_factory_settings(use_empty=True)
    b.ops.import_scene.fbx(filepath=str(out/('Rain'+name+'.fbx')))
    meshes=[o for o in b.data.objects if o.type=='MESH']
    assert len(meshes)==3 and all(len(o.data.uv_layers)==2 for o in meshes)
    report[name]['import']=[a.name for a in b.data.actions]
    assert len(b.data.actions)>=len(clips)
    if world and len(clips)>1:
        assert all(any(a.name.endswith(k) for a in b.data.actions) for k in clips)
    (reports/('check-'+name+'.json')).write_text(json.dumps(report[name],indent=1))

if world:
    errors={key:value['qa']['errors'] for key,value in report.items() if value['qa']['errors']}
    assert not errors,errors
    assert len(json.loads((src/'metrics.json').read_text()))==11, 'Incomplete national set'
