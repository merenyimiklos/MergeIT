"""Stage a locally signed MergeIT AAB privately and start the Alpha workflow."""
import hashlib
from check_startup import check_startup
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
REPO = "merenyimiklos/MergeIT"
EXPECTED = "9B:35:31:56:9C:BA:7E:E6:4F:BB:CB:34:B2:C7:6C:C1:1B:DB:77:4F:7C:F1:71:A7:9F:F8:0B:A6:10:3C:3D:D6"


def run(*args):
    return subprocess.check_output(args, cwd=ROOT, encoding="utf-8", errors="replace").strip()


def main():
    ver = ET.parse(ROOT / "Android/MergeIT.csproj").findtext(".//ApplicationDisplayVersion")
    file = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / f"Builds/MergeIT-{ver}-play.aab"
    file = file.resolve(strict=True)
    if file.suffix.lower() != ".aab":
        raise SystemExit("Only a signed .aab file can be used.")
    jdk = Path("C:/jdk/bin")
    if not (jdk / "java.exe").exists():
        jdk = Path(os.environ["JAVA_HOME"]) / "bin"
    packs = Path(os.environ["ProgramFiles"]) / "dotnet/packs/Microsoft.Android.Sdk.Windows"
    tool = max(packs.glob("*/tools/bundletool.jar"), key=lambda f: f.stat().st_mtime)
    def field(name):
        return run(jdk / "java.exe", "-jar", tool, "dump", "manifest",
                   f"--bundle={file}", f"--xpath=/manifest/@{name}")
    code = field("android:versionCode")
    if field("package") != "hu.mergeit.techempire" or not re.fullmatch("[1-9][0-9]*", code):
        raise SystemExit("Wrong Android package or version.")
    run(jdk / "jarsigner.exe", "-verify", file)
    if EXPECTED not in run(jdk / "keytool.exe", "-printcert", "-jarfile", file):
        raise SystemExit("Wrong upload certificate.")
    check_startup(file)
    digest = hashlib.sha256(file.read_bytes()).hexdigest()
    tag = "play-alpha-" + code
    print(f"MergeIT / Alpha / {code} / {file}\nSHA-256 {digest}")
    print("1 - Ellenorzes, Play-modositas nelkul")
    print("2 - Uj piszkozat a Playen")
    print("3 - Kuldes zart Alpha tesztre, Google-felulvizsgalattal")
    mode = {"1": "check", "2": "draft", "3": "completed"}.get(input("1 / 2 / 3, Enter = kilepes: ").strip())
    if not mode:
        return
    def release():
        return json.loads(run("gh", "release", "view", tag, "-R", REPO, "--json", "isDraft,assets"))
    try:
        staged = release()
    except subprocess.CalledProcessError:
        if mode == "check":
            raise SystemExit("No draft found. Check gh login and the release tag.")
        run("gh", "release", "create", tag, file, "-R", REPO, "--target", "main", "--draft",
            "--title", f"MergeIT Play Alpha {code}", "--notes", "Closed testing only. Keep as draft.")
        staged = release()
    matches = [a for a in staged["assets"] if a["digest"] == "sha256:"+digest and a["state"] == "uploaded"]
    if not staged["isDraft"] or len(matches) != 1:
        raise SystemExit("Draft missing or checksum mismatch. No upload to Play.")
    asset = matches[0]["apiUrl"].split("/")[-1]
    if not asset.isdigit():
        raise SystemExit("Invalid asset ID")
    print(f"GitHub asset {asset} / {mode}")
    print(run("gh", "workflow", "run", "play-alpha.yml", "-R", REPO, "--ref", "main",
              "-f", f"target={mode}", "-f", f"asset_id={asset}", "-f", f"sha256={digest}"))
    print("Eredmeny: https://github.com/merenyimiklos/MergeIT/actions/workflows/play-alpha.yml")


if __name__ == "__main__":
    main()
