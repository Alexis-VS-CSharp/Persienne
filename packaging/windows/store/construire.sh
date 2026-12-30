#!/usr/bin/env bash
# Fabrique Persienne-windows-store.msixbundle, le paquet à envoyer au Microsoft Store, à partir des dossiers
# d'application préparés (le contenu des zip Windows). Il n'est pas signé : le Store le signe après certification.
# Usage : packaging/windows/store/construire.sh <dossier x64> <dossier arm64> <version> <dossier de sortie>
# Identité lue dans STORE_IDENTITE, STORE_EDITEUR et STORE_EDITEUR_AFFICHE (les valeurs de Partner Center),
# et STORE_NOM (« Persienne » par défaut). MAKEAPPX impose le chemin de makeappx.
set -euo pipefail
export LC_ALL=C
# Git Bash transformerait /d et /p en chemins de fichiers.
export MSYS_NO_PATHCONV=1
# Sans quoi bash 5.2 remplacerait les « & » des substitutions par le texte remplacé.
shopt -u patsub_replacement 2>/dev/null || true

if [ $# -ne 4 ]; then
  echo "Usage : $0 <dossier x64> <dossier arm64> <version> <dossier de sortie>" >&2
  exit 2
fi
ici=$(cd "$(dirname "$0")" && pwd)
x64=$1
arm64=$2
version=$3
for dossier in "$x64" "$arm64"; do
  if [ ! -f "$dossier/Persienne.exe" ]; then
    echo "Persienne.exe manque dans « $dossier » : décompressez-y Persienne-windows-<arch>.zip." >&2
    exit 1
  fi
done

if ! [[ $version =~ ^([0-9]+)\.([0-9]+)\.([0-9]+)(-[0-9A-Za-z.-]+)?$ ]]; then
  echo "Version « $version » refusée : attendu trois nombres, par exemple 1.0.0." >&2
  exit 2
fi
# Le quatrième nombre est réservé au Store. 10# : « 08 » n'est pas de l'octal, et MSIX refuse les zéros de tête.
numeros=("$((10#${BASH_REMATCH[1]}))" "$((10#${BASH_REMATCH[2]}))" "$((10#${BASH_REMATCH[3]}))")
suffixe=${BASH_REMATCH[4]}
version_msix=${numeros[0]}.${numeros[1]}.${numeros[2]}.0
if [ -n "$suffixe" ]; then
  echo "::warning::Le paquet du Store porte la version $version_msix : un paquet MSIX n'admet pas le suffixe « $suffixe »."
fi
if [ "${numeros[0]}" -eq 0 ]; then
  echo "::warning::Le Microsoft Store refusera la version $version_msix : son premier nombre doit être au moins 1."
fi

identite=${STORE_IDENTITE-}
editeur=${STORE_EDITEUR-}
editeur_affiche=${STORE_EDITEUR_AFFICHE-}
nom=${STORE_NOM:-Persienne}
manquantes=()
for variable in STORE_IDENTITE STORE_EDITEUR STORE_EDITEUR_AFFICHE; do
  [ -n "${!variable-}" ] || manquantes+=("$variable")
done
if [ ${#manquantes[@]} -eq 3 ]; then
  identite=Persienne.Essai
  editeur='CN=Persienne Essai'
  editeur_affiche='Persienne (essai)'
  echo "::warning::Paquet d'essai, que Partner Center refusera : définissez les variables STORE_IDENTITE, STORE_EDITEUR et STORE_EDITEUR_AFFICHE du dépôt."
elif [ ${#manquantes[@]} -gt 0 ]; then
  echo "::error::Identité du Store incomplète, il manque ${manquantes[*]}. Définissez les trois variables du dépôt avec les valeurs de Partner Center, ou aucune pour un paquet d'essai."
  exit 1
fi

# Les kits Windows ne sont pas dans le PATH : le plus récent qui est installé.
makeappx=${MAKEAPPX:-$(printf '%s\n' "/c/Program Files (x86)/Windows Kits/10/bin/"*/x64/makeappx.exe | sort -V | tail -n 1)}
if ! makeappx=$(command -v "$makeappx"); then
  echo "makeappx introuvable : installez le SDK Windows, ou donnez son chemin dans MAKEAPPX." >&2
  exit 1
fi
# Le script change de dossier plus bas.
case $makeappx in
  /* | ?:*) ;;
  *) makeappx=$PWD/$makeappx ;;
esac

echapper() { # <texte>, pour un attribut ou un élément XML
  local texte=${1//&/&amp;}
  texte=${texte//</&lt;}
  texte=${texte//>/&gt;}
  texte=${texte//\"/&quot;}
  printf '%s' "${texte//\'/&apos;}"
}

mkdir -p "$4"
sortie=$(cd "$4" && pwd)
# Dans le dossier de sortie et non dans /tmp, souvent trop petit pour deux copies de l'application.
travail=$(mktemp -d "$sortie/.travail.XXXXXX")
trap 'find "$travail" -delete' EXIT
mkdir "$travail/paquets"
for arch in x64 arm64; do
  cp -R "${!arch}" "$travail/$arch"
  cp "$ici"/*.png "$travail/$arch/"
  manifeste=$(< "$ici/AppxManifest.xml")
  manifeste=${manifeste//@ARCH@/$arch}
  manifeste=${manifeste//@VERSION@/$version_msix}
  manifeste=${manifeste//@IDENTITE@/$(echapper "$identite")}
  manifeste=${manifeste//@EDITEUR@/$(echapper "$editeur")}
  manifeste=${manifeste//@EDITEUR_AFFICHE@/$(echapper "$editeur_affiche")}
  manifeste=${manifeste//@NOM@/$(echapper "$nom")}
  printf '%s\n' "$manifeste" > "$travail/$arch/AppxManifest.xml"
done

# Des noms relatifs et sans séparateur : makeappx, programme Windows, ne lit pas les chemins de Git Bash.
cd "$travail"
for arch in x64 arm64; do
  "$makeappx" pack /o /d "$arch" /p "$arch.msix"
  mv "$arch.msix" paquets/
done
"$makeappx" bundle /o /bv "$version_msix" /d paquets /p Persienne-windows-store.msixbundle
mv Persienne-windows-store.msixbundle "$sortie/"
# Sous Windows, le dossier courant ne peut pas être supprimé.
cd "$sortie"
