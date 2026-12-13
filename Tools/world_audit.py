"""Check VN-07 against the shared animation contract and Unity importer."""
from pathlib import Path
import json, hashlib
root=Path(__file__).resolve().parents[1]
qa=root/'QA/world'
data=json.loads((root/'QA/reimport.json').read_text())
def signature(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

unity={}
for line in (qa/'unity.csv').read_text(encoding='utf-8-sig').splitlines():
    file,actions,fx,lods=line.split(';')
    key=Path(file).parent.name+'/'+Path(file).stem
    unity[key]=(actions,sorted(fx.split(',')),int(lods))
assert len(unity)==len(data)==121
tags=sorted({key.split('/')[0] for key in unity}-{'vietnam'})
assert len(tags)==10
assert len({signature(root/'Assets/Roster'/tag/'Livery.png') for tag in tags})==10
fbx=set()
summary={}
for tag in ['vietnam',*tags]:
    report=json.loads((qa/(tag+'.json')).read_text())
    assert len(report)==11
    acting=json.loads((qa/(tag+'-acting.json')).read_text())
    fleet=json.loads((qa/(tag+'-fleet.json')).read_text())
    assert len(acting)==4 and len(fleet)==6
    for item in acting.values():
        assert item['keys']==97 and len(item['localMatrixDelta'])==17 and min(item['localMatrixDelta'].values())>1e-5
    for item in fleet.values():
        assert item['frames']==145 and item['loopError']<.0001
    totals=[0]*3
    for name,mesh in report.items():
        key=tag+'/'+name
        ref='vietnam/'+name
        assert mesh['pass'] and not mesh['errors'] and not mesh['floating'],(key,mesh['errors'])
        assert unity[key]==unity[ref] and unity[key][2]==3,(key,unity[key])
        actual=data[key]
        assert actual['passed'],key
        assert actual['samples']==data[ref]['samples'],(key,actual['samples'],data[ref]['samples'])
        for j in range(3):
            count,uv,bones,bad,dims=actual['meshes'][name+'_LOD'+str(j)]
            assert count<=(30000,30000,3000)[j] and uv==2 and bones>0 and not bad,key
            totals[j]+=count
        fbx.add(signature(root/'Assets/Roster'/(key+'.fbx')))
    summary[tag]=dict(models=len(report),totalTriangles=totals,warnings=sum(len(m['warnings']) for m in report.values()))
assert len(fbx)==121
print('Verified',len(fbx),'unique FBX files with matching clip samples and Unity bindings')
(qa/'summary.json').write_text(json.dumps(summary,indent=2))
