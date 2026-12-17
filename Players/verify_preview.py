"""Compare every offline game file inside both archives to the staging directory."""
from pathlib import Path
from zipfile import ZipFile
import hashlib
import sys
from preview_release import NAMES, parse_version


def sha(stream):
    with stream:
        return hashlib.file_digest(stream, "sha256").digest()


version = parse_version(sys.argv[1])
folder = Path(sys.argv[2]) if len(sys.argv) > 2 else Path("BuildPreview")
stage = Path("BuildPreview/Game")
assert f"VN · {version.label} ·" in (stage / "game.js").read_text(encoding="utf8")
assert len(list((stage / "Packs").glob("*.bundle"))) == 11
expected = {f.relative_to(stage).as_posix(): sha(f.open("rb")) for f in stage.rglob("*") if f.is_file()}
for name, prefix, exe in zip(NAMES, ["assets/", "LacHong/Game/"], ["classes.dex", "LacHong/LacHong.exe"]):
    with ZipFile(folder / name) as archive:
        files = archive.namelist()
        assert exe in files and len(set(files)) == len(files)
        assert {key[len(prefix):] for key in files if key.startswith(prefix)} == set(expected)
        for key, digest in expected.items():
            assert digest == sha(archive.open(prefix + key)), key
        print(name, len(expected), "game files verified via SHA-256")
