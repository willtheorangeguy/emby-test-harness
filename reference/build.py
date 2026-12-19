from pathlib import Path
import os, subprocess as sp, shutil

out = Path("runtime/build") / os.environ["RUN"]
out.mkdir(parents=True, exist_ok=True)
src = out.parent / (out.name + "-src")
shutil.copytree("reference", src, dirs_exist_ok=True)
image = os.getenv(
    "SERVER_IMAGE",
    "emby/embyserver:4.10.2.0@sha256:7082c63b10a2fcb3805a7eaebba407d5723bc57c085c9f0b29b7d0a702765cc1",
)
cid = sp.check_output(["docker", "create", image], text=True).strip()
try:
    (src / "refs").mkdir(exist_ok=True)
    for lib in ["MediaBrowser.Common", "MediaBrowser.Model", "MediaBrowser.Controller"]:
        sp.run(
            ["docker", "cp", cid + ":/system/" + lib + ".dll", str(src / "refs")],
            check=True,
        )
finally:
    sp.run(["docker", "rm", cid])
sp.run(["dotnet", "build", "-c", "Release"], cwd=src, check=True)
shutil.copy2(src / "bin/Release/net8.0/Orbit.dll", out)
