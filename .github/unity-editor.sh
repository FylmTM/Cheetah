#!/usr/bin/env bash
# Unity's Linux editor from Unity's own downloads, for a version game-ci makes no image of (an alpha or a beta):
#
#   unity-editor.sh <version> <folder>        the editor in <folder>/Editor
#
# Validate runs it in the image of another version (.github/validate-plan.mjs), whose own editor it is mounted over.
# The address and the archive's hash are what Unity's release service says of the version.
set -euo pipefail

version=$1 folder=$2
mkdir -p "$folder"
curl -fsSL --retry 5 --retry-all-errors "https://services.api.unity.com/unity/editor/release/v1/releases?version=$version" -o "$folder/release.json"
read -r url hash < <(node -e '
    const [file, version] = process.argv.slice(1);
    const release = JSON.parse(require("node:fs").readFileSync(file, "utf8")).results.find((r) => r.version === version);
    const linux = release?.downloads.find((d) => d.platform === "LINUX" && d.architecture === "X86_64" && d.type === "TAR_XZ");
    if (!linux || !/^https:\/\/download\.unity3d\.com\//.test(linux.url) || !/^md5-/.test(linux.integrity ?? "")) {
        console.error(`::error::Unity has no Linux editor ${version} to download`);
        process.exit(1);
    }
    console.log(linux.url, linux.integrity.slice(4));
' "$folder/release.json" "$version") || exit 1

curl -fsSL --retry 5 --retry-all-errors "$url" -o "$folder/editor.tar.xz"
found=$(openssl dgst -md5 -binary "$folder/editor.tar.xz" | base64)
if [ "$found" != "$hash" ]; then
    echo "::error::$url has the hash $found, where Unity says $hash"
    exit 1
fi
XZ_DEFAULTS=-T0 tar -C "$folder" -xJf "$folder/editor.tar.xz"
rm "$folder/editor.tar.xz"
test -x "$folder/Editor/Unity"
echo "Unity $version from $url"
