import argparse
import hashlib
import json
import subprocess
import sys
import xml.etree.ElementTree as ET
import zipfile
from pathlib import Path


PROJECTS = ("Senparc.NeuChar", "Senparc.NeuChar.App", "Senparc.NeuChar.AspNet")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("directory", type=Path)
    args = parser.parse_args()
    directory = args.directory.resolve()
    expected = set()

    for project in PROJECTS:
        project_path = Path("src") / project / f"{project}.csproj"
        result = subprocess.run(
            [
                "dotnet", "msbuild", str(project_path), "-p:Configuration=Release",
                "-getProperty:PackageId,PackageVersion,TargetFrameworks",
            ],
            check=True,
            capture_output=True,
            text=True,
            encoding="utf-8-sig",
        )
        properties = json.loads(result.stdout)["Properties"]
        package_id = properties["PackageId"]
        version = properties["PackageVersion"]
        frameworks = properties["TargetFrameworks"].split(";")
        if package_id != project or not version or not all(frameworks):
            raise ValueError(f"Unexpected package properties for {project}: {properties}")

        package = directory / f"{package_id}.{version}.nupkg"
        symbols = directory / f"{package_id}.{version}.snupkg"
        expected.update((package.name, symbols.name))
        with zipfile.ZipFile(package) as archive:
            if archive.testzip() is not None:
                raise ValueError(f"{package.name}: corrupt package")
            names = archive.namelist()
            nuspecs = [name for name in names if name.endswith(".nuspec") and "/" not in name]
            if len(nuspecs) != 1:
                raise ValueError(f"{package.name}: expected exactly one root nuspec")
            root = ET.fromstring(archive.read(nuspecs[0]))
            metadata = next(child for child in root if child.tag.split("}")[-1] == "metadata")
            values = {child.tag.split("}")[-1]: child.text for child in metadata}
            if values.get("id") != package_id or values.get("version") != version:
                raise ValueError(f"{package.name}: nuspec ID or version does not match the project")
            for framework in frameworks:
                assembly = f"lib/{framework}/{project}.dll"
                if assembly not in names:
                    raise ValueError(f"{package.name}: missing {assembly}")
        with zipfile.ZipFile(symbols) as archive:
            if archive.testzip() is not None:
                raise ValueError(f"{symbols.name}: corrupt symbol package")
            for framework in frameworks:
                pdb = f"lib/{framework}/{project}.pdb"
                if pdb not in archive.namelist():
                    raise ValueError(f"{symbols.name}: missing {pdb}")
        print(f"Validated {package.name}: {', '.join(frameworks)}")

    actual = {file.name for file in directory.iterdir() if file.is_file()}
    if actual != expected:
        raise ValueError(f"Unexpected package files: missing={expected - actual}, extra={actual - expected}")

    manifest = directory / "SHA256SUMS"
    with manifest.open("w", encoding="utf-8", newline="\n") as output:
        for name in sorted(expected):
            digest = hashlib.sha256((directory / name).read_bytes()).hexdigest()
            output.write(f"{digest}  {name}\n")
    print(f"Created checksum manifest for {len(expected)} package files.")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, KeyError, StopIteration, zipfile.BadZipFile, subprocess.CalledProcessError) as error:
        print(f"Package validation failed: {error}", file=sys.stderr)
        sys.exit(1)
