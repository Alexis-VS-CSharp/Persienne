#!/usr/bin/env bash
# Fabrique Persienne-linux-<architecture>.deb, .rpm et .AppImage à partir d'une publication autonome.
# Usage : packaging/linux/construire.sh <dossier publié> <version> [<dossier de sortie, dist par défaut> [x64|arm64]]
# Les paquets arm64 se fabriquent aussi sur une machine x64 : les outils restent x86_64, l'amorce AppImage change.
set -euo pipefail
export LC_ALL=C
umask 022

if [ $# -lt 2 ] || [ $# -gt 4 ]; then
  echo "Usage : $0 <dossier publié> <version> [<dossier de sortie> [x64|arm64]]" >&2
  exit 2
fi
ici=$(cd "$(dirname "$0")" && pwd)
depot=$(cd "$ici/../.." && pwd)
publie=$1
export VERSION=$2
if ! [[ $VERSION =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$ ]]; then
  echo "Version « $VERSION » refusée : attendu trois nombres, par exemple 1.0.0." >&2
  exit 2
fi
arch=${4-x64}
# architecture : nom Debian, que nfpm traduit pour rpm (aarch64). machine : e_machine de l'en-tête ELF.
case $arch in
  x64)
    export ARCHITECTURE=amd64
    arch_appimage=x86_64
    machine=3e00
    empreinte_amorce=2fca8b443c92510f1483a883f60061ad09b46b978b2631c807cd873a47ec260d ;;
  arm64)
    export ARCHITECTURE=arm64
    arch_appimage=aarch64
    machine=b700
    empreinte_amorce=00cbdfcf917cc6c0ff6d3347d59e0ca1f7f45a6df1a428a0d6d8a78664d87444 ;;
  *)
    echo "Architecture « $arch » inconnue : attendu x64 ou arm64." >&2
    exit 2 ;;
esac
for fichier in Persienne.Gui libonnxruntime.so libpdfium.so libSkiaSharp.so; do
  if [ ! -f "$publie/$fichier" ]; then
    echo "$fichier manque dans « $publie » : publiez avec dotnet publish src/Persienne.Gui -c Release -r linux-$arch --self-contained." >&2
    exit 1
  fi
done
if [ "$(od -An -j18 -N2 -tx1 "$publie/Persienne.Gui" | tr -d ' ')" != "$machine" ]; then
  echo "« $publie » n'est pas une publication $arch : publiez avec dotnet publish src/Persienne.Gui -c Release -r linux-$arch --self-contained." >&2
  exit 1
fi
mkdir -p "${3:-$depot/dist}"
sortie=$(cd "${3:-$depot/dist}" && pwd)

# Outils d'empaquetage, épinglés par version et empreinte.
outils=${PERSIENNE_OUTILS:-${XDG_CACHE_HOME:-$HOME/.cache}/persienne-outils}
mkdir -p "$outils"
telecharger() { # <fichier> <empreinte sha256> <url>
  if [ ! -f "$outils/$1" ] || [ "$(sha256sum < "$outils/$1" | cut -d' ' -f1)" != "$2" ]; then
    curl -sSfL --retry 3 -o "$outils/$1" "$3"
    local obtenue
    obtenue=$(sha256sum < "$outils/$1" | cut -d' ' -f1)
    if [ "$obtenue" != "$2" ]; then
      echo "Empreinte de $3 inattendue : $obtenue au lieu de $2. Fichier refusé." >&2
      exit 1
    fi
  fi
}
telecharger nfpm-2.49.2.tar.gz 494554fc9105c0bcea5c5e8e6cb9b4ac155ff5b22f27501c9e9e8d8803ca1c15 \
  https://github.com/goreleaser/nfpm/releases/download/v2.49.2/nfpm_2.49.2_Linux_x86_64.tar.gz
telecharger appimagetool-1.9.1.AppImage ed4ce84f0d9caff66f50bcca6ff6f35aae54ce8135408b3fa33abfc3cb384eb0 \
  https://github.com/AppImage/appimagetool/releases/download/1.9.1/appimagetool-x86_64.AppImage
# Sans ce fichier, appimagetool télécharge lui-même la dernière version de l'amorce, non vérifiée.
telecharger "runtime-20251108-$arch_appimage" "$empreinte_amorce" \
  "https://github.com/AppImage/type2-runtime/releases/download/20251108/runtime-$arch_appimage"
chmod +x "$outils/appimagetool-1.9.1.AppImage"

# Dans le dossier de sortie et non dans /tmp, souvent trop petit pour deux copies de l'application.
travail=$(mktemp -d "$sortie/.travail.XXXXXX")
trap 'find "$travail" -delete' EXIT
tar -xzf "$outils/nfpm-2.49.2.tar.gz" -C "$travail" nfpm

application=$travail/application
cp -R "$publie" "$application"
find "$application" -name '*.pdb' -delete
cp "$depot/LICENSE" "$application/"
# La publication laisse des fichiers en 744, illisibles ou presque pour un autre utilisateur que root.
find "$application" -type d -exec chmod 755 {} +
find "$application" -type f -exec chmod 644 {} +
chmod 755 "$application/Persienne.Gui" "$application/createdump"

cp "$ici/persienne.desktop" "$travail/"
# L'icône .ico contient déjà des PNG : on en sort celui de 256 px (noté 0 dans l'en-tête).
python3 -I - "$depot/src/Persienne.Gui/Persienne.ico" "$travail/persienne.png" <<'PYTHON'
import struct, sys
ico = open(sys.argv[1], "rb").read()
for i in range(struct.unpack_from("<H", ico, 4)[0]):
    largeur, _, _, _, _, _, taille, debut = struct.unpack_from("<BBBBHHII", ico, 6 + 16 * i)
    image = ico[debut:debut + taille]
    if largeur == 0 and image.startswith(b"\x89PNG"):
        open(sys.argv[2], "wb").write(image)
        break
else:
    sys.exit(f"Pas de PNG de 256 px dans {sys.argv[1]}.")
PYTHON

for format in deb rpm; do
  (cd "$travail" && ./nfpm package --config "$ici/nfpm.yaml" --packager "$format" --target "$sortie/Persienne-linux-$arch.$format")
done

appdir=$travail/Persienne.AppDir
mkdir -p "$appdir/usr/lib" "$appdir/usr/bin"
cp -R "$application" "$appdir/usr/lib/persienne"
ln -s ../lib/persienne/Persienne.Gui "$appdir/usr/bin/persienne"
ln -s usr/lib/persienne/Persienne.Gui "$appdir/AppRun"
cp "$travail/persienne.desktop" "$travail/persienne.png" "$appdir/"
ln -s persienne.png "$appdir/.DirIcon"
# APPIMAGE_EXTRACT_AND_RUN : appimagetool est lui-même une AppImage, et FUSE manque souvent sur les serveurs.
APPIMAGE_EXTRACT_AND_RUN=1 ARCH=$arch_appimage "$outils/appimagetool-1.9.1.AppImage" --no-appstream \
  --runtime-file "$outils/runtime-20251108-$arch_appimage" "$appdir" "$sortie/Persienne-linux-$arch.AppImage"
