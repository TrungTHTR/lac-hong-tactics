"""Versioned previews, called after both players finish building."""
import hashlib
import json
import re
import shutil
import subprocess
from pathlib import Path
from zipfile import ZipFile
from typing import NamedTuple

REPO = "TrungTHTR/lac-hong-tactics"
BRANCH = "codex/unity-tactical-game"
NAMES = ("LacHong-Android-Preview.apk", "LacHong-Windows-x64-Preview.zip")
README = Path("README.md")


def output(*args):
    return subprocess.check_output(args, encoding="utf8").strip()


def run(*args):
    subprocess.run(args, check=True)


def check(ok, reason):
    if not ok:
        raise SystemExit(reason)


def digest(path):
    with path.open("rb") as handle:
        return "sha256:" + hashlib.file_digest(handle, "sha256").hexdigest()


class Version(NamedTuple):
    number: int
    patch: int = 0

    @property
    def label(self):
        if self == Version(15, 2):
            return "15B"
        return f"{self.number:02}" + (f"-{self.patch}" if self.patch else "")

    @property
    def android_code(self):
        # Published builds through VN-13 used their milestone as versionCode.
        if self <= Version(13):
            return self.number
        return self.number * 1000 + self.patch

    @property
    def android_name(self):
        return f"0.{self.number}.{self.patch}-preview"


def parse_version(name):
    # VN-15B is the public label of 0.15.2. Never allocate its code twice.
    if name == "VN-15B":
        return Version(15, 2)
    if name == "VN-15-2":
        raise ValueError("15002 is reserved for VN-15B")
    match = re.fullmatch(r"VN-([0-9]{2}|[1-9][0-9]{2,5})(?:-([1-9][0-9]{0,2}))?", name)
    if not match:
        raise ValueError("Use VN-15B, VN-16 or VN-13-1")
    n = Version(int(match[1]), int(match[2] or 0))
    if not n.number or (n.patch and n.number < 13):
        raise ValueError("Patch releases start with VN-13-1")
    return n


def versions():
    return sorted((parse_version(p.name) for p in Path("Releases").glob("VN-*")
                   if p.is_dir() and re.fullmatch(r"VN-(?:15B|\d+(?:-\d+)?)", p.name)), reverse=True)


def tag(n):
    return "vn15-1-preview-2" if n.label=="15-1" else f"vn{n.label.lower()}-preview-1"


def render(text):
    rows = ["| Phiên bản | Android | Windows x64 |", "|---|---|---|"]
    for n in versions():
        version = f"VN-{n.label}"
        folder = Path("Releases", version)
        latest = "" if len(rows) > 2 else " · Mới nhất"
        row = f"| [{version}]({folder.as_posix()}/){latest} |"
        for name in NAMES:
            size = (folder/name).stat().st_size
            check(size > 1024, f"Missing LFS data in {folder}. Run git lfs pull.")
            url = f"https://github.com/{REPO}/releases/download/{tag(n)}/{name}"
            row += f" [Tải {name.split('.')[-1].upper()}]({url}) · {size/1048576:.0f} MiB |"
        rows.append(row)
    start = "<!-- previews:start -->"
    end = "<!-- previews:end -->"
    check(text.count(start) == text.count(end) == 1 and text.index(start) < text.index(end),
          "README preview markers missing")
    text = text[:text.index(start)] + start + "\n\n" + "\n".join(rows) + "\n\n" + text[text.index(end):]
    return re.sub(r"\*\*VN-(?:15B|\d+(?:-\d+)?) · Bản thử nghiệm", f"**VN-{versions()[0].label} · Bản thử nghiệm", text, count=1)


def preflight(n, resume=False, public_preview=False):
    check(output("git","branch","--show-current") == BRANCH, f"Use {BRANCH}")
    check(not output("git","status","--porcelain"), "Commit changes before publishing or use --local.")
    check(output("git","remote","get-url","--push","origin") in
          (f"https://github.com/{REPO}.git", f"git@github.com:{REPO}.git"), "Unexpected origin")
    visibility = "PUBLIC" if public_preview else "PRIVATE"
    check(output("gh","repo","view",REPO,"--json","visibility","--jq",".visibility") == visibility,
          f"Expected {visibility} GitHub repository. Use --public-preview for public releases.")
    output("git","lfs","version")
    if not resume:
        check(n > max(versions(), default=Version(0)), "Version already archived. Use --local to rebuild.")
        check(not output("git","ls-remote","origin","refs/tags/"+tag(n)), "Tag already exists")
        render(README.read_text(encoding="utf8"))


def archive(n):
    folder = Path("Releases", f"VN-{n.label}")
    for name, entry in zip(NAMES, ("classes.dex","LacHong/LacHong.exe")):
        with ZipFile(Path("BuildPreview",name)) as package:
            check(entry in package.namelist() and package.testzip() is None, "Invalid "+name)
    incoming = Path("BuildPreview", f"archive-{n.label}")
    incoming.mkdir(exist_ok=True)
    for name in NAMES:
        shutil.copyfile(Path("BuildPreview",name), incoming/name)
    check(not folder.exists() and set(p.name for p in incoming.iterdir()) == set(NAMES), "Archive conflict")
    incoming.rename(folder)
    README.write_text(render(README.read_text(encoding="utf8")),encoding="utf8")
    paths = [(folder/name).as_posix() for name in NAMES]
    run("git","add","--","README.md",*paths)
    for path in paths:
        check(int(output("git","cat-file","-s",":"+path)) < 256 and
              digest(Path(path)) in output("git","show",":"+path), "Check Git LFS filters")
    run("git","commit","--only","-m",f"Archive VN-{n.label} Android and Windows previews","--","README.md",*paths)


def release_notes(n):
    intro = "Bản chơi thử ngoại tuyến. Cài APK trên Android hoặc giải nén ZIP và chạy LacHong.exe trên Windows x64."
    if n.label == "15-4":
        return ("Nhấn Đi lại hoặc Ctrl+Z để lùi một lệnh. Khi đấu máy, phần đáp trả của AI cũng được hoàn tác. "
                "Hỗ trợ huấn luyện và giải thế cờ. Không áp dụng cho phòng IP.\n\n"
                + intro + " Android 0.15.4-preview (15004). Windows cần WebView2. "
                f"[Ảnh và mã SHA-256](https://github.com/{REPO}/tree/{tag(n)}/QA/Undo)")
    if n.label == "15-3":
        return ("HUD mới cho cả bốn bộ luật, dự báo vòng sau và kỹ năng theo quân đang chọn. "
                "Cập nhật luật thế chỗ, bảo vệ Tư lệnh trong đồn, 17 bài huấn luyện và 33 thế cờ.\n\n"
                + intro + " Android 0.15.3-preview (15003). Windows cần WebView2. "
                f"[Ảnh và kiểm thử](https://github.com/{REPO}/tree/{tag(n)}/QA/VN15-3)")
    if n.label != "15B":
        return intro
    base = f"https://github.com/{REPO}/blob/{tag(n)}"
    return (
        "Chiến thuật nâng cao có đủ 11 học thuyết quốc gia. Thao trường có 22 lệnh với hoạt cảnh, thoại và gợi ý khắc chế. "
        "AI Ấn Độ tìm đường lên đồi để mở lối đi chéo. AI Israel đưa pháo tới gần công sự đã phát hiện.\n\n"
        + intro + " Windows cần WebView2. Android dùng mã 15002 (0.15.2-preview). "
        "Hãy xuất ván lưu trước khi gỡ ứng dụng.\n\n"
        f"[Hướng dẫn]({base}/README.md) · [Thiết kế]({base}/GDD.md) · [Kiểm thử AI]({base}/QA/VN15B/RECHECK.md)"
    )


def publish(n):
    folder = Path("Releases", f"VN-{n.label}")
    paths = [folder/name for name in NAMES]
    sha = output("git","log","-1","--format=%H","--",folder.as_posix())
    check(sha and sha == output("git","rev-parse","HEAD"), "Resume from the archive commit")
    expected = {p.name:digest(p) for p in paths}
    run("git","lfs","push","origin",BRANCH)
    run("git","push","origin",f"HEAD:refs/heads/{BRANCH}")
    gh = ["gh","release"]
    opts = ["--repo",REPO]
    if tag(n) not in json.loads(output(*gh,"list",*opts,"--limit","100","--json","tagName","--jq","map(.tagName)")):
        run(*gh,"create",tag(n),*opts,"--target",sha,"--draft","--prerelease",
            "--title",f"Lạc Hồng · VN-{n.label} · Android và Windows Preview" + (" 2 · Luật thế chỗ" if n.label=="15-1" else ""),
            "--notes",release_notes(n))
    def view():
        data = json.loads(output(*gh,"view",tag(n),*opts,"--json","assets,targetCommitish,isDraft,isPrerelease"))
        check(data["targetCommitish"] == sha and data["isPrerelease"], "Unexpected release target")
        return data, {a["name"]:a["digest"] for a in data["assets"]}
    data, assets = view()
    for p in paths:
        if p.name not in assets and data["isDraft"]:
            run(*gh,"upload",tag(n),*opts,str(p))
    check(view()[1] == expected, "Release SHA-256 mismatch")
    if data["isDraft"]:
        run(*gh,"edit",tag(n),*opts,"--draft=false","--prerelease")
    check(not view()[0]["isDraft"], "Release still draft")
