"""Release inventory and content consistency checks (run after Blender QA and Web build)."""
import json
import pathlib
import wave

root = pathlib.Path(__file__).resolve().parents[1]
roster = root/'Assets/Roster'
checks = json.loads((root/'QA/reimport.json').read_text())
rows = []
for path in sorted((root/'ArtSource').glob('*/metrics.json')):
    if path.parent.name == 'Highlands':
        continue
    entries = json.loads(path.read_text())
    assert len(entries) == 11
    for name, counts in entries:
        key = path.parent.name + '/' + name
        assert checks[key]['passed'], key
        is_person = name in ('Commander', 'Infantry', 'Militia', 'Engineer')
        assert checks[key]['actions'] == (8 if is_person else 1), key
        for level,count in enumerate(counts):
            assert checks[key]['meshes'][name+'_LOD'+str(level)][0]==count, key
        assert (roster/(key+'.fbx')).is_file() and (root/'ArtSource'/(key+'.blend')).is_file()
        assert counts[2]<=3000, (key,counts)
        rows.append(counts)
assert len(rows)==121
enhanced = []
for country in sorted(d.name for d in roster.iterdir() if d.is_dir()):
    variant = '' if country == 'vietnam' else country
    source = root/'ArtSource/Highlands'/variant
    folder = root/'Assets/Highlands'/variant
    models = json.loads((source/'metrics.json').read_text())
    assert set(models)=={file.stem for file in (roster/country).glob('*.fbx')}, country
    if variant:
        assert (folder/'RainLivery.png').is_file(), country
    for name, counts in models.items():
        assert (source/(name+'.blend')).is_file() and (folder/('Rain'+name+'.fbx')).is_file()
        assert len(counts)==3 and counts[0]<=30000 and counts[2]<=3000, (country,name,counts)
        enhanced.append(counts)
assert len(enhanced)==121
vn_meshes = json.loads((root/'QA/vietnam-models.json').read_text())
fleet = json.loads((root/'QA/fleet.json').read_text())
assert set(fleet)=={'Tank','Artillery','Guard','Missile','Plane','Navy'}
assert all(c['frames']==145 and c['loopError']<.0001 for c in fleet.values())
vn_motion = json.loads((root/'QA/motion.json').read_text())
assert set(vn_meshes) == {key.split('/')[1] for key in checks if key.startswith("vietnam/")}
for name, report in vn_meshes.items():
    assert not report["errors"] and report["pass"], name
    assert checks["vietnam/"+name]["meshes"][name+"_LOD0"][0] <= 30000
assert set(vn_motion)=={'Commander','Infantry','Militia','Engineer'}
for name, clips in vn_motion.items():
    for clip, count in [('Idle',97),('Signal',97),('Travel',25),('Burst',49),('Lob',49),('Climb',41),('Ride',73),('Fall',31)]:
        floors = clips[clip]['minZ']
        assert len(floors)==count and max(map(abs,floors)) <= .001, (name,clip)
        if clip in ('Idle','Travel','Signal','Ride'):
            assert clips[clip]['closure'] <= .0001
    contacts=clips['Fall']['contacts']
    assert set(contacts)=={'FootL','FootR','GloveL','GloveR','Body'}
    assert max(map(abs,contacts.values()))<.004, name
gestures = json.loads((root/'QA/gestures.json').read_text())
cloth = json.loads((root/'QA/cloth.json').read_text())
assert set(gestures) == set(cloth) == set(vn_motion)
for name, clips in gestures.items():
    assert set(clips) == set(cloth[name]) == set(vn_motion[name]) - {'Fall'}
    for clip, timing in clips.items():
        assert timing['frames'] == len(vn_motion[name][clip]['minZ'])
        assert max(timing['slipMM']) < .1
        sample = cloth[name][clip]
        assert sample['frames'] and not sample['sleevePairs'] and not sample['torsoPairs']
actions = json.loads((root/'QA/actions.json').read_text())
expected = {name+'-'+action for name in gestures for action in ('burst','lob')}
expected.update(name+'-strike' for name in fleet)
assert not actions['errors'] and len(actions['results']) == len(expected)
assert {scene['name'] for scene in actions['results']} == expected
assert [name for name,ms in actions['frames']] == [scene['name'] for scene in actions['results']]
for scene in actions['results']:
    assert scene['cues'] == [[scene['actor'],2],[scene['target'],4]], scene
    assert (root/'QA/vn'/(scene['name']+'.jpg')).is_file()
cargo = json.loads((root/'QA/transport.json').read_text())
assert not cargo['errors']
assert [name for name,t in cargo['frames']] == ['cargo-5-troop','cargo-9-lift','cargo-10-wingtank','cargo-10-wingtroop']
board = json.loads((root/'QA/transport-board.json').read_text())
assert not board['errors']
assert {run['key']:len(run['passengers']) for run in board['runs']} == {
    'tank':2, 'exit':1, 'air':3, 'sea':2, 'deck':4, 'airwing':4
}
for run in board['runs']:
    assert all(pos==parent for _,_,pos,parent in run['passengers'])
for host,loads in [(5,['troop']), (9,['troop','armor','lift']), (10,['troop','armor','wing','wingtank','wingtroop'])]:
    for manifest in loads:
        for suffix in ['','-board']:
            assert (root/'QA/vn'/f'cargo-{host}-{manifest}{suffix}.jpg').is_file()
effects = [f'{k}-{event}-{variation}.wav' for k in range(12) for event in range(5) for variation in range(3)]
audio = effects + ['ambient.wav','match.wav','lobby.wav']
for name in audio:
    with wave.open(str(root/'Web/audio'/name)) as f:
        assert f.getnframes()>3000 and any(f.readframes(f.getnframes())), name
packs = {f.name:f.stat().st_size for f in (root/'Build/Packs').glob('*.bundle')}
assert len(packs)==11
files = list((root/'Build/Build').glob('*'))+[root/'Build'/i for i in ['delta.png','game.js','ui.css','index.html']]
assert any(f.name.endswith('.wasm.gz') for f in files)
summary = dict(models=len(rows),enhancedModels=len(enhanced),enhancedLodRange=[[min(s),max(s)] for s in zip(*enhanced)],lodRange=[[min(s),max(s)] for s in zip(*rows)],effects=len(effects),audio=len(audio),bundles=packs,coreBytes=sum(f.stat().st_size for f in files))
print(summary)
(root/'QA/content.json').write_text(json.dumps(summary,indent=2))
