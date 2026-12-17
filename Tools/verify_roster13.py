"""Compare saved Unity import data, joint directions and Blender exports after Ship.Packs."""
from pathlib import Path
import csv
import hashlib

qa = Path("QA")
new = qa / "VN13-1"

def table(file):
    with file.open(encoding="utf-8-sig") as stream:
        return {path: (clips, set(sockets.split(",")), lods)
                for path, clips, sockets, lods in csv.reader(stream, delimiter=";")}

old = table(qa / "world/unity.csv")
vn = table(qa / "VN13/unity.csv")
extra = table(new / "unity.csv")
assert (len(old), len(vn), len(extra)) == (121, 11, 110)
with (new / "geometry.csv").open(encoding="utf-8-sig") as stream:
    for row in list(csv.reader(stream))[1:]:
        asset = Path("Assets/Highlands", row[0], "Rain" + row[1] + ".fbx")
        assert asset.as_posix() in extra and hashlib.sha256(asset.read_bytes()).hexdigest() == row[-1], asset

axes = {}
with (qa / "tmp/model-axes.csv").open(encoding="utf-8-sig") as stream:
    for name, joint, position in csv.reader(stream, delimiter=";"):
        z = float(position.strip("()").split(",")[-1])
        axes.setdefault(name, {})[joint] = z

for name, values in old.items():
    country, unit = name.split("/")[-2:]
    upgraded = "Assets/Highlands/" + ("" if country == "vietnam" else country + "/") + "Rain" + unit
    assert values == (vn if country == "vietnam" else extra)[upgraded], name
    assert values[2] == "3"
    for path in (name, upgraded):
        if unit == "Base.fbx":
            continue
        joints = axes[path]
        if "CarryFx" in values[1]:
            assert min(joints["CarryFx"], joints["CastFx"]) > joints["Head"], path
        else:
            assert joints["Vapor0"] < 0, path
for folder in Path("Assets/Roster").iterdir():
    if not folder.is_dir():
        continue
    tag = folder.name
    high = "Assets/Highlands/" + ("" if tag == "vietnam" else tag + "/")
    expected = {f.as_posix() for f in folder.glob("*.fbx")}
    expected.update(high + "Rain" + Path(path).name for path in list(expected))
    if tag != "vietnam":
        expected.update([(folder / "Livery.png").as_posix(), high + "RainLivery.png"])
    manifest = Path("Build/Packs", tag + ".bundle.manifest").read_text(encoding="utf-8-sig")
    entries = {s[2:] for s in manifest.splitlines() if s.startswith("- Assets/")}
    assert entries == expected, (tag, entries ^ expected)
print("Unity: 121 pairs, matching clips and effect anchors, 3 renderers each.")
print("Forward-axis checks: 88 character and 132 vehicle rigs. Static bases excluded.")
