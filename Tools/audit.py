"""Release inventory and content consistency checks (run after Blender QA and Web build)."""
import json
import pathlib
import wave

root = pathlib.Path(__file__).resolve().parents[1]
roster = root/'Assets/Roster'
checks = json.loads((root/'QA/reimport.json').read_text())
rows = []
for path in sorted((root/'ArtSource').glob('*/metrics.json')):
    entries = json.loads(path.read_text())
    assert len(entries) == 11
    for name, counts in entries:
        key = path.parent.name + '/' + name
        assert checks[key]['passed'], key
        is_person = name in ('Commander', 'Infantry', 'Militia', 'Engineer')
        assert checks[key]['actions'] == (2 if is_person else 1), key
        for level,count in enumerate(counts):
            assert checks[key]['meshes'][name+'_LOD'+str(level)][0]==count, key
        assert (roster/(key+'.fbx')).is_file() and (root/'ArtSource'/(key+'.blend')).is_file()
        assert counts[2]<=3000, (key,counts)
        rows.append(counts)
assert len(rows)==121
effects = [f'{k}-{event}-{variation}.wav' for k in range(12) for event in range(5) for variation in range(3)]
audio = effects + ['ambient.wav','match.wav','lobby.wav']
for name in audio:
    with wave.open(str(root/'Web/audio'/name)) as f:
        assert f.getnframes()>3000 and any(f.readframes(f.getnframes())), name
packs = {f.name:f.stat().st_size for f in (root/'Build/Packs').glob('*.bundle')}
assert len(packs)==11
files = list((root/'Build/Build').glob('*'))+[root/'Build'/i for i in ['delta.png','game.js','ui.css','index.html']]
assert any(f.name.endswith('.wasm.gz') for f in files)
summary = dict(models=len(rows),lodRange=[[min(s),max(s)] for s in zip(*rows)],effects=len(effects),audio=len(audio),bundles=packs,coreBytes=sum(f.stat().st_size for f in files))
print(summary)
(root/'QA/content.json').write_text(json.dumps(summary,indent=2))
