#!/usr/bin/env python3
"""
Poll PixelLab jobs and download completed character spritesheets + tilesets.
Run periodically until all jobs complete (~3-5 min per character).

Usage: python3 tools/pixellab_download.py
"""
import json, os, time, base64, sys
from pathlib import Path
import urllib.request, urllib.error

JOBS_FILE = Path(__file__).parent / "pixellab_jobs.json"
OUT_CHARS  = Path(__file__).parent.parent / "assets/generated"
OUT_TILES  = Path(__file__).parent.parent / "assets/tilesets"
OUT_TILES.mkdir(parents=True, exist_ok=True)
MCP_URL = "https://api.pixellab.ai/mcp"

jobs = json.loads(JOBS_FILE.read_text())
API_KEY = jobs["api_key"]

def mcp_call(method, params, req_id=1):
    body = json.dumps({"jsonrpc": "2.0", "method": method, "params": params, "id": req_id}).encode()
    req = urllib.request.Request(MCP_URL, data=body, headers={
        "Content-Type": "application/json",
        "Accept": "*/*",
        "Authorization": f"Bearer {API_KEY}"
    }, method="POST")
    with urllib.request.urlopen(req, timeout=30) as r:
        raw = r.read().decode()
    # SSE envelope: "event: message\ndata: {...}"
    for line in raw.splitlines():
        if line.startswith("data: "):
            return json.loads(line[6:])
    return {}

def get_character(char_id):
    resp = mcp_call("tools/call", {"name": "get_character", "arguments": {"character_id": char_id}})
    return resp.get("result", {}).get("content", [{}])[0].get("text", "")

def get_tileset(tileset_id):
    resp = mcp_call("tools/call", {"name": "get_topdown_tileset", "arguments": {"tileset_id": tileset_id}})
    return resp.get("result", {}).get("content", [{}])[0].get("text", "")

def download_character_zip(char_id, out_dir, prefix):
    """Download character ZIP and extract south-facing sprite as the portrait."""
    import zipfile, io, re
    zip_url = f"https://api.pixellab.ai/mcp/characters/{char_id}/download"
    req = urllib.request.Request(zip_url, headers={"Authorization": f"Bearer {API_KEY}", "Accept": "*/*"})
    try:
        with urllib.request.urlopen(req, timeout=60) as r:
            data = r.read()
        if len(data) < 500:
            return []
        with zipfile.ZipFile(io.BytesIO(data)) as z:
            saved = []
            # Save south rotation as the portrait (used by DialogueUI)
            south_matches = [n for n in z.namelist() if "south.png" in n.lower()]
            if south_matches:
                out_path = out_dir / f"{prefix}.png"
                out_path.write_bytes(z.read(south_matches[0]))
                saved.append(str(out_path))
            # Also save all rotations for use as walk-cycle sprites
            for direction in ["south", "west", "east", "north"]:
                matches = [n for n in z.namelist() if f"{direction}.png" in n.lower()]
                if matches:
                    out_path = out_dir / f"{prefix}_{direction}.png"
                    out_path.write_bytes(z.read(matches[0]))
                    saved.append(str(out_path))
            return saved
    except Exception as e:
        print(f"    ZIP download failed: {e}")
        return []

def save_b64_images(text, out_dir, prefix):
    """Fallback: extract inline base64 images from response text."""
    import re
    b64_pattern = r'!\[[^\]]*\]\(data:image/png;base64,([A-Za-z0-9+/=\n]+)\)'
    saved = []
    for i, b64 in enumerate(re.findall(b64_pattern, text)):
        out_path = out_dir / f"{prefix}_{i:02d}.png"
        out_path.write_bytes(base64.b64decode(b64.replace('\n', '')))
        saved.append(str(out_path))
    return saved

def make_import(png_path):
    """Create a minimal .import sidecar so Godot recognises the PNG."""
    imp = Path(str(png_path) + ".import")
    if imp.exists():
        return
    imp.write_text(f"""[remap]
importer="texture"
type="CompressedTexture2D"
uid=""
path=".godot/imported/{Path(png_path).name}.ctex"

[deps]
source_file="res://assets/generated/{Path(png_path).name}"
dest_files=[".godot/imported/{Path(png_path).name}.ctex"]

[params]
compress/mode=0
compress/high_quality=false
compress/lossy_quality=0.7
compress/normal_map=0
compress/channel_pack=0
mipmaps/generate=false
mipmaps/limit=-1
roughness/mode=0
roughness/src_normal=""
process/fix_alpha_border=true
process/premult_alpha=false
process/normal_map_invert_y=false
process/hdr_as_srgb=false
process/hdr_clamp_exposure=false
process/size_limit=0
detect_3d/compress_to=1
svg/scale=1.0
editor/scale_with_editor_scale=false
editor/convert_colors_with_editor_theme=false
""")

pending_chars   = dict(jobs["characters"])
pending_tiles   = dict(jobs["tilesets"])
done_chars      = {}
done_tiles      = {}

print(f"Polling {len(pending_chars)} characters + {len(pending_tiles)} tilesets…")

while pending_chars or pending_tiles:
    for name, cid in list(pending_chars.items()):
        text = get_character(cid)
        if "✅" in text or "Rotation Images" in text:
            char_id = jobs["characters"][name]
            paths = download_character_zip(char_id, OUT_CHARS, name)
            if not paths:
                paths = save_b64_images(text, OUT_CHARS, name)
            if paths:
                for p in paths:
                    make_import(p)
                done_chars[name] = paths
                del pending_chars[name]
                print(f"  ✓ {name}: saved {len(paths)} image(s)")
            else:
                print(f"  ⏳ {name}: complete but download failed — will retry")
        elif "error" in text.lower() or "failed" in text.lower() or "❌" in text:
            print(f"  ✗ {name}: {text[:80]}")
            del pending_chars[name]
        else:
            print(f"  ⏳ {name}: {text[:60]}…")

    for name, tid in list(pending_tiles.items()):
        text = get_tileset(tid)
        if "✅" in text:
            # Download tileset PNG (4×4 sheet) and metadata
            import re
            png_match = re.search(r'\[PNG file\]\((https://[^\)]+)\)', text)
            if png_match:
                png_url = png_match.group(1)
                out_path = OUT_TILES / f"{name}.png"
                try:
                    req = urllib.request.Request(png_url, headers={
                        "Authorization": f"Bearer {API_KEY}", "Accept": "*/*"})
                    with urllib.request.urlopen(req, timeout=30) as r:
                        out_path.write_bytes(r.read())
                    make_import(out_path)
                    done_tiles[name] = [str(out_path)]
                    del pending_tiles[name]
                    print(f"  ✓ tileset {name}: saved {out_path.name}")
                except Exception as e:
                    print(f"  ✗ tileset {name} download error: {e}")
            else:
                print(f"  ✓ tileset {name}: complete but no PNG URL found")
        elif "error" in text.lower() or "failed" in text.lower():
            print(f"  ✗ tileset {name}: {text[:80]}")
            del pending_tiles[name]
        else:
            print(f"  ⏳ tileset {name}: {text[:60]}…")

    if pending_chars or pending_tiles:
        print(f"\n  [{len(done_chars)}/{len(jobs['characters'])} chars done, "
              f"{len(done_tiles)}/{len(jobs['tilesets'])} tilesets done] — sleeping 30s…\n")
        time.sleep(30)

print("\n=== All jobs complete ===")
print(f"Characters: {list(done_chars.keys())}")
print(f"Tilesets:   {list(done_tiles.keys())}")
print(f"\nAssets saved to: {OUT_CHARS} and {OUT_TILES}")
print("Re-import in Godot to use the new sprites.")
