"""Collect only current Blender checks. Run at the repository root."""
import csv,json,hashlib
from pathlib import Path

src=Path('ArtSource/Highlands')
out=Path('Assets/Highlands')
reviews=Path('QA/VN13-1')
rows=[]
max_gap=0
sockets=0
hashes=set()
for folder in sorted(d for d in src.iterdir() if d.is_dir()):
    tag=folder.name
    data=Path('QA/tmp/world13')/tag
    metrics=json.loads((folder/'metrics.json').read_text())
    acting=json.loads((data/'gestures.json').read_text())
    motion=json.loads((data/'motion.json').read_text())
    fleet=json.loads((data/'fleet.json').read_text())
    assert len(metrics)==11 and len(acting)==4 and acting.keys()==motion.keys() and len(fleet)==6
    assert set(acting).isdisjoint(fleet) and set(acting).union(fleet)<=metrics.keys()
    for name,counts in metrics.items():
        blend=folder/(name+'.blend')
        asset=out/tag/('Rain'+name+'.fbx')
        path=data/('check-'+name+'.json')
        assert path.stat().st_mtime_ns>=max(asset.stat().st_mtime_ns,blend.stat().st_mtime_ns)
        r=json.loads(path.read_text())
        assert r['qa']['pass'] and r['stats']==counts
        assert len(r['import'])==len(r['clips'])==(8 if name in acting else 1)
        assert counts[0]<=30000 and counts[2]<=3000
        digest=hashlib.sha256(asset.read_bytes()).hexdigest()
        assert digest not in hashes
        hashes.add(digest)
        slip=''
        gap=loop=ports=''
        if name in fleet:
            assert (data/'fleet.json').stat().st_mtime_ns>=blend.stat().st_mtime_ns
            loop=fleet[name]['loopError']
            ports=len(fleet[name]['sockets'])
            sockets+=ports
            assert fleet[name]['frames']==145 and loop<.0001
        if name in acting:
            for check in ['gestures','motion']:
                assert (data/(check+'.json')).stat().st_mtime_ns>=blend.stat().st_mtime_ns,(tag,name,check)
            assert len(motion[name])==8
            gap=round(1000*max(map(abs,motion[name]['Fall']['contacts'].values())),2)
            assert gap<4
            max_gap=max(max_gap,gap)
            assert len(acting[name])==7
            slip=max(max(v['slipMM']) for v in acting[name].values())
            assert slip<.1
        rows.append([tag,name,*counts,len(r['import']),slip,gap,ports,loop,' | '.join(r['qa']['warnings']),digest])
assert len(rows)==110
with (reviews/'geometry.csv').open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.writer(f,lineterminator='\n')
    writer.writerow(['Đội','Mẫu','LOD0','LOD1','LOD2','Clip FBX','Sai lệch điểm bám tay (mm)','Sai lệch tiếp đất khi ngã (mm)','Điểm gắn khói','Sai lệch vòng lặp xe và tàu bay','Cảnh báo Blender LOD0','SHA-256 FBX'])
    writer.writerows(rows)
print('Fall max (mm)',max_gap,'Vapor',sockets)
print(len(rows),sum(r[5] for r in rows),max(r[2] for r in rows),max(r[4] for r in rows),max(r[6] or 0 for r in rows))
