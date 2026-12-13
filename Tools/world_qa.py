"""Blender batch QA with the optional blender-asset-qa skill installed."""
import bpy, pathlib,sys,json
root=pathlib.Path.cwd()
sys.path.insert(0,str(pathlib.Path.home()/'.codex/skills/blender-asset-qa/scripts'))
import qa_check
sys.path.insert(0,str(root/'Tools'))
from world_style import profiles
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
for tag in [a for a in args if not a.startswith('--')] or ['vietnam',*profiles]:
    path=root/'QA/world'/(tag+'.json')
    report=json.loads(path.read_text()) if path.exists() and ('--retry' in args or '--trim' in args or '--tank' in args) else {}
    for f in sorted((root/'ArtSource'/tag).glob('*.blend')):
        if '--tank' in args:
            if f.stem!='Tank':continue
        elif '--trim' in args:
            if f.stem not in ('Tank','Artillery','Guard','Missile','Plane'):continue
        elif not report.get(f.stem,{'errors':True})['errors']:continue
        bpy.ops.wm.open_mainfile(filepath=str(f))
        rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
        assert all(o.data.materials and len(o.data.materials)==1 and len(o.data.uv_layers)==2 for o in bpy.data.objects if o.type=='MESH')
        for node in bpy.data.objects[f.stem+'_LOD0'].data.materials[0].node_tree.nodes:
            if node.type=='TEX_IMAGE':assert node.image and pathlib.Path(bpy.path.abspath(node.image.filepath)).is_file(),node.image
        rig.data.pose_position='REST'
        bpy.context.view_layer.update()
        # Eyelid highlights and cloth seams are smaller than the 1 mm default.
        eps=.00005 if f.stem in ('Infantry','Militia','Engineer','Commander') else .001
        r=qa_check.run(eps=eps,objects=[f.stem+'_LOD0'],profile='game',max_tris=30000)
        r['plane_epsilon_m']=eps
        report[f.stem]=r
        (root/'QA/world'/(tag+'.json')).write_text(json.dumps(report,indent=1))
        print(tag,f.stem,r['errors'],flush=True)
