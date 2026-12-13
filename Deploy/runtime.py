"""Package only Unity's generated player and roster. Web/ comes from the current checkout."""
from hashlib import sha256
from pathlib import Path
from zipfile import ZipFile, ZipInfo
import sys

root = Path(__file__).resolve().parent
archive = root / "unity-webgl.zip"
checksum = root / "unity-webgl.sha256"
nations = "china france germany india israel japan south_korea soviet_union united_kingdom usa vietnam"
files = ["Build/Build." + ext for ext in ("data.gz", "wasm.gz", "framework.js.gz", "loader.js")]
files += ["Packs/" + nation + ".bundle" for nation in nations.split()]

if sys.argv[1:] == ["pack"]:
    with ZipFile(archive, "w") as z:
        for name in files:
            z.writestr(ZipInfo(name), (root.parent / "Build" / name).read_bytes())
    checksum.write_text(sha256(archive.read_bytes()).hexdigest() + "\n")
elif sys.argv[1:] == ["unpack"]:
    if sha256(archive.read_bytes()).hexdigest() != checksum.read_text().strip():
        sys.exit("Unity artifact hash mismatch")
    with ZipFile(archive) as z:
        if sorted(z.namelist()) != sorted(files):
            sys.exit("Unexpected Unity artifact contents")
        for name in files:
            z.extract(name, root / "runtime")
else:
    sys.exit("Use pack or unpack")
print(len(files), "files", checksum.read_text().strip())
