#!/usr/bin/env bash
set -euo pipefail
out=${1:?Provide new directory for synthetic test clips}
[[ ! -e "$out" ]] || { echo "Target must not exist"; exit 1; }
mkdir -p "$out"
python3 - "$out" "$(dirname "$0")/expected-fixture.json" <<'PY'
import json, pathlib, subprocess, sys
root, expected = pathlib.Path(sys.argv[1]), json.load(open(sys.argv[2]))
for folder, children in expected.items():
    for name in children:
        p = root / folder / name
        if (p.relative_to(root).as_posix()) in expected:
            p.mkdir(parents=True, exist_ok=True)
        else:
            p.parent.mkdir(parents=True, exist_ok=True)
            subprocess.run(["ffmpeg","-v","error","-nostdin","-f","lavfi","-i","testsrc2=size=320x180:rate=24","-t","2","-c:v","libx264","-pix_fmt","yuv420p",str(p)],check=True)
PY
