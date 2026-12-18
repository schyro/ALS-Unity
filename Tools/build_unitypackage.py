"""Build a .unitypackage from a folder of a Unity project without running Unity.

A .unitypackage is a gzipped tar archive with one directory per asset, named after the asset's GUID:

    <guid>/pathname    project-relative path of the asset (for example Assets/ALS/Prefabs/ALSCharacter.prefab)
    <guid>/asset.meta  the asset's .meta file
    <guid>/asset       the asset itself (files only, folders have none)

GUIDs come from the .meta files, so importing the package keeps every reference between the assets intact.

Usage:
    python Tools/build_unitypackage.py <folder> <output.unitypackage>
    python Tools/build_unitypackage.py Assets/ALS ALS-Unity-v0.1.0.unitypackage
"""

import gzip
import io
import re
import sys
import tarfile
from pathlib import Path

GUID_PATTERN = re.compile(r"^guid:\s*([0-9a-f]{32})\s*$", re.MULTILINE)
LFS_POINTER_PREFIX = b"version https://git-lfs.github.com/spec/"


def read_guid(meta_path: Path) -> str:
    match = GUID_PATTERN.search(meta_path.read_text(encoding="utf-8"))
    if match is None:
        raise SystemExit(f"No GUID found in {meta_path}")
    return match.group(1)


def collect_assets(project_root: Path, folder: Path) -> list[Path]:
    """The folder itself and every file and folder below it, without the .meta files."""
    assets = [folder]
    for path in sorted(folder.rglob("*")):
        if path.suffix == ".meta" or path.name.startswith("."):
            continue
        assets.append(path)
    return assets


def add_bytes(archive: tarfile.TarFile, name: str, data: bytes) -> None:
    info = tarfile.TarInfo(name)
    info.size = len(data)
    info.mode = 0o644
    info.mtime = 0
    archive.addfile(info, io.BytesIO(data))


def add_directory(archive: tarfile.TarFile, name: str) -> None:
    info = tarfile.TarInfo(name)
    info.type = tarfile.DIRTYPE
    info.mode = 0o755
    info.mtime = 0
    archive.addfile(info)


def build(folder_arg: str, output_arg: str) -> None:
    project_root = Path.cwd()
    folder = (project_root / folder_arg).resolve()
    if not folder.is_dir():
        raise SystemExit(f"Folder not found: {folder_arg}")

    entries = []
    seen = {}
    for asset in collect_assets(project_root, folder):
        meta = asset.with_name(asset.name + ".meta")
        if not meta.is_file():
            raise SystemExit(f"Missing .meta file for {asset.relative_to(project_root)}")
        guid = read_guid(meta)
        relative = asset.relative_to(project_root).as_posix()
        if guid in seen:
            raise SystemExit(f"Duplicate GUID {guid}: {seen[guid]} and {relative}")
        seen[guid] = relative
        if asset.is_file() and asset.read_bytes()[: len(LFS_POINTER_PREFIX)] == LFS_POINTER_PREFIX:
            raise SystemExit(f"{relative} is a Git LFS pointer; run 'git lfs pull' first")
        entries.append((guid, relative, asset, meta))

    output = Path(output_arg)
    output.parent.mkdir(parents=True, exist_ok=True)
    # No file name or time in the gzip header and a fixed entry order keep the archive identical for identical input.
    with open(output, "wb") as raw, gzip.GzipFile(filename="", fileobj=raw, mode="wb", mtime=0) as zipped:
        with tarfile.open(fileobj=zipped, mode="w", format=tarfile.GNU_FORMAT) as archive:
            for guid, relative, asset, meta in entries:
                add_directory(archive, guid)
                add_bytes(archive, f"{guid}/pathname", relative.encode("utf-8"))
                add_bytes(archive, f"{guid}/asset.meta", meta.read_bytes())
                if asset.is_file():
                    add_bytes(archive, f"{guid}/asset", asset.read_bytes())

    files = sum(1 for entry in entries if entry[2].is_file())
    print(f"Wrote {output} ({files} files, {len(entries) - files} folders, {output.stat().st_size / 1e6:.1f} MB)")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit(__doc__)
    build(sys.argv[1], sys.argv[2])
