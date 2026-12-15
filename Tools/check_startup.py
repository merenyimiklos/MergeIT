"""Reject an Android bundle missing MergeIT's JNI startup bridge."""
import re
import sys
import zipfile


def check_startup(path):
    with zipfile.ZipFile(path) as bundle:
        dex = [bundle.read(name) for name in bundle.namelist()
               if re.fullmatch(r"base/dex/classes[0-9]*\.dex", name)]
        dynamic = any(b"MainActivity, MergeIT" in data and
                      b"n_onCreate:(Landroid/os/Bundle;)V:GetOnCreate_Landroid_os_Bundle_Handler" in data
                      for data in dex)
        if not dex:
            raise SystemExit("Missing Android bytecode")
        for abi in ("arm64-v8a", "x86_64"):
            native = bundle.read(f"base/lib/{abi}/libxamarin-app.so")
            if not dynamic and b"MainActivity_n_1onCreate" not in native:
                raise SystemExit(f"Missing MergeIT startup bridge for {abi}. Rebuild and test the release AAB.")
        print("Startup bridge present for ARM64 and x86_64")


if __name__ == "__main__":
    check_startup(sys.argv[1])
