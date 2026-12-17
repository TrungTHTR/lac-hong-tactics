"""Summarize the measured Blender and Unity import checks for this variant."""
from pathlib import Path
import json

data = Path('QA/tmp/vn13')
dest = Path('QA/VN13')

def read(name):
    return json.loads((data / (name + '.json')).read_text(encoding='utf8'))

def imported(table, prefix):
    return {s[len(prefix):].split('.')[0]: s.split(';')[1:] for s in
            Path(table).read_text(encoding='utf-8-sig').splitlines() if s.startswith(prefix)}

original = imported('QA/world/unity.csv', 'Assets/Roster/vietnam/')
models = imported(dest / 'unity.csv', 'Assets/Highlands/Rain')
assert len(original) == 11 and original == models
motion, gestures, fleet = map(read, ('motion', 'gestures', 'fleet'))
assert len(motion) == 4 and len(gestures) == 4 and len(fleet) == 6
report = {}
for name, (clips, sockets, lods) in models.items():
    src = read('check-' + name)
    assert not src['qa']['errors'] and len(src['stats']) == int(lods) == 3
    # A single Blender action is imported as Scene by Unity's FBX importer.
    expected = ['Travel'] if clips == 'Scene' else clips.split(',')
    assert sorted(src['clips']) == sorted(expected)
    assert src['stats'][0] <= 30000 and src['stats'][2] <= 3000
    result = dict(triangles=src['stats'], animation=src['clips'],
                  warnings=src['qa']['warnings'], errors=src['qa']['errors'])
    if name in motion:
        actions = motion[name]
        assert sorted(actions) == sorted(src['clips'])
        result.update(frames=sum(len(v['minZ']) for v in actions.values()),
            maxGroundErrorMM=round(1000*max(abs(z) for v in actions.values() for z in v['minZ']),4),
            maxPalmSlipMM=max(max(t['slipMM']) for t in gestures[name].values()),
            contactsM=actions['Fall']['contacts'])
    if name in fleet:
        result['loop'] = fleet[name]
    report[name] = result
(dest / 'geometry.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print('Validated', len(report),'models and',sum(len(d['animation']) for d in report.values()),'tracks')
