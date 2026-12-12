"""Blender batch QA with the optional blender-asset-qa skill installed."""
import bpy, pathlib,sys,json
root=pathlib.Path.cwd()
sys.path.insert(0,str(pathlib.Path.home()/'.codex/skills/blender-asset-qa/scripts'))
import qa_check
report={}
for f in sorted((root/'ArtSource/vietnam').glob('*.blend')):
    bpy.ops.wm.open_mainfile(filepath=str(f))
    rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
    rig.data.pose_position='REST'
    bpy.context.view_layer.update()
    r=qa_check.run(objects=[f.stem+'_LOD0'],profile='game',max_tris=30000)
    report[f.stem]=r
    (root/'QA/vietnam-models.json').write_text(json.dumps(report,indent=1))
    print(f.stem,len(r['errors']),len(r['warnings']))
