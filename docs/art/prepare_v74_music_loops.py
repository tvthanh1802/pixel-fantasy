"""Prepare CC0 loops from the six pinned MP3 source files (no AI synthesis).
Run from repository root: python docs/art/prepare_v74_music_loops.py
Requires FFmpeg and NumPy. This is asset processing, not a Godot/game test.
"""
from pathlib import Path
import hashlib
import json
import subprocess
import numpy as np

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "assets/audio/music/licensed"
DEST = SOURCE / "loops"
RATE = 44100
BLOCK = RATE // 20
OVERLAP = int(RATE * 1.5)
NAMES = ("town_theme", "bards_tale", "medieval_exploration", "at_home", "cave_theme", "medieval_battle")


def decode(path):
    return np.frombuffer(subprocess.check_output(
        ["ffmpeg", "-v", "error", "-i", str(path), "-f", "f32le", "-ac", "2", "-ar", str(RATE), "-"]),
        dtype="<f4").reshape(-1, 2).copy()


def levels(x):
    frames = len(x) // BLOCK
    return np.sqrt(np.mean(x[:frames * BLOCK].reshape(frames, BLOCK, 2)**2, axis=(1, 2)))


def prepare(name):
    source = SOURCE / (name + ".mp3")
    x = decode(source)
    # Trim edge silence/fades ONLY, not internal musical pauses. Adaptive -32dB
    # from peak 50ms RMS, lower-bounded at -50dBFS.
    rms = levels(x)
    threshold = max(.003162, float(rms.max()) * 10**(-32/20))
    active = np.flatnonzero(rms >= threshold)
    if not len(active):
        raise ValueError(f"No audible music: {source}")
    start, end = int(active[0]) * BLOCK, min(len(x), (int(active[-1])+1)*BLOCK)
    x = x[start:end]
    # Raised-cosine crossfade at the head/tail. The last sample now joins the
    # sample immediately after the overlapped head; no zero-padding gap.
    n = min(OVERLAP, len(x)//5)
    weight = (.5 - .5*np.cos(np.linspace(0, np.pi, n, dtype=np.float64)))[:,None]
    overlap = x[-n:] * (1-weight) + x[:n]*weight
    y = np.concatenate((x[n:-n], overlap)).astype("<f4")
    peak = float(np.max(np.abs(y)))
    if peak > .95:
        y *= .95/peak
    dest = DEST / (name + ".ogg")
    subprocess.run(["ffmpeg","-v","error","-y","-f","f32le","-ac","2","-ar",str(RATE),"-i","-",
                    "-map_metadata","-1","-c:a","libvorbis","-q:a","4",str(dest)], input=y.tobytes(), check=True)
    # Inspect the ACTUAL encoded/decoded asset seam, not just pre-encode PCM.
    z = decode(dest)
    join = np.concatenate((z[-BLOCK:], z[:BLOCK]))
    db = lambda v: round(20*np.log10(max(float(v), 1e-9)), 2)
    return {"path": str(dest.relative_to(ROOT)), "source_mp3": str(source.relative_to(ROOT)),
            "source_sha256": hashlib.sha256(source.read_bytes()).hexdigest(),
            "sha256": hashlib.sha256(dest.read_bytes()).hexdigest(),
            "source_duration_seconds": round((len(decode(source)))/RATE, 3),
            "trim_start_seconds": round(start/RATE, 3), "trim_end_seconds": round(end/RATE, 3),
            "overlap_seconds": round(n/RATE, 3), "decoded_seconds": round(len(z)/RATE, 3),
            "decoded_samples": len(z), "sample_rate_hz": RATE, "channels": 2,
            "max_adjacent_sample_jump_at_seam_dbfs": db(np.max(np.abs(z[0]-z[-1]))),
            "seam_100ms_rms_dbfs": db(np.sqrt(np.mean(join**2))),
            "last_50ms_rms_dbfs": db(np.sqrt(np.mean(z[-BLOCK:]**2))),
            "first_50ms_rms_dbfs": db(np.sqrt(np.mean(z[:BLOCK]**2))),
            "decoded_peak_dbfs": db(np.max(np.abs(z))),
            "listening_approval": "PENDING_OWNER"}


if __name__ == "__main__":
    DEST.mkdir(parents=True, exist_ok=True)
    records = [prepare(n) for n in NAMES]
    evidence = ROOT / "docs/art/V74_MUSIC_LOOP_EVIDENCE.json"
    evidence.write_text(json.dumps({"method":"FFmpeg Vorbis; edge trim; 1.5s raised cosine overlap; decoded PCM seam metrics; not listening approval",
                                   "ffmpeg":subprocess.check_output(["ffmpeg","-version"],text=True).splitlines()[0],
                                   "tracks":records},indent=2)+"\n")
    for row in records:
        print(row)
