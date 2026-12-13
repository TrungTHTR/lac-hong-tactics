"""Offline preview players. Run from Windows with an existing WebGL build."""
import gzip
import os
import shutil
import subprocess
import sys
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZIP_STORED, ZipFile
from PIL import Image, ImageDraw
import math

root = Path(__file__).resolve().parents[1]
os.chdir(root)
base = Path(os.getenv("LH_TOOLS", "D:/Software/LacHong"))
out = root / "BuildPreview"
stage = out / "Game"
stage.mkdir(parents=True, exist_ok=True)
for k, sub in (("NUGET_PACKAGES","nuget"),("NUGET_HTTP_CACHE_PATH","nuget-http"),
               ("DOTNET_CLI_HOME","dotnet"),("TEMP","tmp"),("TMP","tmp")):
    (base/sub).mkdir(parents=True, exist_ok=True)
    os.environ[k] = str(base/sub)
os.environ["DOTNET_CLI_TELEMETRY_OPTOUT"]="1"

def run(*args):
    subprocess.run([str(a) for a in args], check=True)

def assets():
    for file in Path("Web").rglob("*"):
        if file.is_file():
            yield file.relative_to("Web"), file
    builds = list(Path("Build/Build").glob("Build.*"))
    packs = list(Path("Build/Packs").glob("*.bundle"))
    assert len(packs)==11
    assert {x.name for x in builds}=={"Build.data.gz","Build.framework.js.gz","Build.wasm.gz","Build.loader.js"}
    for file in builds+packs:
        yield file.relative_to("Build"), file

def prepare():
    current = []
    for rel, source in assets():
        target = stage / rel
        compressed = source.suffix==".gz"
        if compressed:
            target=target.with_suffix("")
        current.append(target)
        target.parent.mkdir(parents=True,exist_ok=True)
        if compressed:
            with gzip.open(source) as src, target.open("wb") as dest:
                shutil.copyfileobj(src,dest)
        else:
            shutil.copyfile(source,target)
    assert set(f for f in stage.rglob("*") if f.is_file())==set(current), "Unexpected files in staging"
    # The game crest in launcher icon sizes.
    icon = Image.new("RGB",(512,512),"#0b202b")
    d=ImageDraw.Draw(icon)
    d.polygon([(95,109),(256,67),(417,109),(417,318),(256,444),(95,318)],fill="#183842",outline="#eac381",width=15)
    d.line([(105,246),(256,362),(407,246)],fill="#eac381",width=15)
    d.polygon([(256+math.sin(i*math.pi/5)*(105 if i%2==0 else 46),
                210-math.cos(i*math.pi/5)*(105 if i%2==0 else 46)) for i in range(10)],fill="#f4d698")
    icon.save(out/"crest.ico",sizes=[(n,n) for n in (16,32,48,64,128,256)])
    drawable=out/"res/drawable"
    drawable.mkdir(parents=True,exist_ok=True)
    icon.resize((192,192),Image.Resampling.LANCZOS).save(drawable/"crest.png")

def android():
    sdk=Path(os.environ.get("ANDROID_HOME","D:/Dev/Android/Sdk"))
    tools=sdk/"build-tools/36.0.0"
    library=sdk/"platforms/android-36/android.jar"
    classes=out/"classes"
    classes.mkdir(exist_ok=True)
    java=Path(os.environ["JAVA_HOME"])/"bin"
    run(java/"javac.exe","--release","11","-encoding","UTF-8","-classpath",library,
        "-d",classes,"Players/Android/GameActivity.java")
    run(java/"java.exe","-cp",tools/"lib/d8.jar","com.android.tools.r8.D8","--lib",library,
        "--min-api","29","--output",out,*classes.rglob("*.class"))
    aapt=tools/"aapt2.exe"
    run(aapt,"compile","--dir",out/"res","-o",out/"res.zip")
    run(aapt,"link","-I",library,"--manifest","Players/Android/AndroidManifest.xml",
        "-o",out/"raw.apk",out/"res.zip")
    with ZipFile(out/"raw.apk","a") as apk:
        apk.write(out/"classes.dex","classes.dex",compress_type=ZIP_DEFLATED)
        for file in stage.rglob("*"):
            if file.is_file():
                apk.write(file, "assets/"+file.relative_to(stage).as_posix(),
                          compress_type=ZIP_STORED if file.suffix in (".bundle",".wav",".png") else ZIP_DEFLATED)
    run(tools/"zipalign.exe","-f","4",out/"raw.apk",out/"aligned.apk")
    # Preview identity only, distinct from any future Play upload key.
    key=base/"Signing/lac-hong-preview.jks"
    key.parent.mkdir(parents=True,exist_ok=True)
    if not key.exists():
        run(java/"keytool.exe","-genkeypair","-keystore",key,"-alias","preview","-keyalg","RSA",
            "-keysize","3072","-validity","3650","-storepass","android","-keypass","android",
            "-dname","CN=Lac Hong Local Preview")
    target=out/"LacHong-Android-Preview.apk"
    signer=[java/"java.exe","-jar",tools/"lib/apksigner.jar"]
    run(*signer,"sign","--ks",key,"--ks-pass","pass:android","--out",target,out/"aligned.apk")
    run(*signer,"verify","--verbose",target)
    run(tools/"zipalign.exe","-c","4",target)
    print(target,target.stat().st_size)

def windows():
    win=out/"Windows"
    run("dotnet","publish","Players/Windows","-r","win-x64","-c","Release","--self-contained","true",
        "-p:PublishSingleFile=true","-p:IncludeNativeLibrariesForSelfExtract=true","-p:DebugType=None","-o",win)
    shutil.copytree(stage,win/"Game",dirs_exist_ok=True)
    (win/"HUONG-DAN.txt").write_text("Giải nén toàn bộ thư mục, chạy LacHong.exe trên Windows 10/11 x64. Giữ thư mục Game cạnh file EXE. Cần Microsoft Edge WebView2 Runtime. Chơi thử ngoại tuyến. Esc mở menu, Space bỏ qua hoạt cảnh. Dùng Lịch sử để xuất bản lưu JSON.", encoding="utf-8-sig")
    target=out/"LacHong-Windows-x64-Preview.zip"
    with ZipFile(target,"w",compression=ZIP_DEFLATED,compresslevel=2) as archive:
        for file in [win/"LacHong.exe",win/"HUONG-DAN.txt",*(win/"Game").rglob("*")]:
            if file.is_file():
                archive.write(file,"LacHong/"+file.relative_to(win).as_posix())
    print(target,target.stat().st_size)

prepare()
if len(sys.argv)==1 or "android" in sys.argv: android()
if len(sys.argv)==1 or "windows" in sys.argv: windows()
