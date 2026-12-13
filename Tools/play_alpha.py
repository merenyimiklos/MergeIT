"""Only Google Play closed Alpha. Verification never commits an edit."""
import hashlib
import os
from pathlib import Path
import google.auth
from google.auth.transport.requests import AuthorizedSession

package = "hu.mergeit.techempire"
mode = os.environ["MODE"]
if mode not in ("check", "draft", "completed"):
    raise SystemExit("Unsupported target")
bundle = Path("MergeIT-play.aab")
digest = hashlib.sha256(bundle.read_bytes()).hexdigest()
creds, _ = google.auth.default(scopes=["https://www.googleapis.com/auth/androidpublisher"])
session = AuthorizedSession(creds)
base = "https://androidpublisher.googleapis.com/androidpublisher/v3/applications/" + package + "/edits"

def request(method, url, **kwargs):
    response = session.request(method, url, timeout=300, **kwargs)
    if not response.ok:
        error = response.json().get("error", {})
        raise RuntimeError(f"Play API {response.status_code}: {error.get('message', 'request failed')}")
    return response.json() if response.content else {}

edit_id = request("POST", base, json={})["id"]
edit = base + "/" + edit_id
committed = False
try:
    track = request("GET", edit + "/tracks/alpha")
    if track.get("track") != "alpha":
        raise RuntimeError("Unexpected track")
    active = [str(c) for r in track.get("releases", []) for c in r.get("versionCodes", [])]
    print("Play Alpha version codes:", active)
    bundles = request("GET", edit + "/bundles").get("bundles", [])
    matches = [str(b["versionCode"]) for b in bundles if b.get("sha256", "").lower() == digest]
    if mode == "check":
        if not matches:
            raise RuntimeError("The signed AAB is not in this Play application's bundle library.")
        print("Signed AAB SHA-256 verified in Play:", matches)
        if not set(active).intersection(matches):
            print("This bundle is not yet visible as an active release on the Alpha track.")
    else:
        if matches:
            raise RuntimeError("Bundle already present in Play. Use a new version code.")
        upload = edit.replace("/androidpublisher/v3/", "/upload/androidpublisher/v3/") + "/bundles"
        with bundle.open("rb") as stream:
            info = request("POST", upload, params={"uploadType": "media"}, data=stream,
                           headers={"Content-Type": "application/octet-stream"})
        if info["sha256"].lower() != digest:
            raise RuntimeError("Uploaded AAB digest mismatch")
        code = str(info["versionCode"])
        if active and int(code) <= max(map(int, active)):
            raise RuntimeError("Not a newer Alpha version")
        notes = Path("Play/notes/whatsnew-hu-HU").read_text(encoding="utf-8").strip()
        release = {"versionCodes": [code], "status": mode,
                   "releaseNotes": [{"language": "hu-HU", "text": notes}]}
        request("PUT", edit + "/tracks/alpha", json={"track": "alpha", "releases": [release]})
        request("POST", edit + ":validate", json={})
        request("POST", edit + ":commit", json={})
        committed = True
        print("Committed Alpha", code, mode)
finally:
    if not committed:
        response = session.delete(edit, timeout=60)
        if response.status_code not in (200, 204, 404):
            print("Uncommitted Play edit will expire.")
