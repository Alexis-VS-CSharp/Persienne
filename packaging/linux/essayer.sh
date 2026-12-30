#!/usr/bin/env bash
# Installe un paquet sur un système neuf (conteneur Docker) et vérifie que la fenêtre de Persienne s'ouvre.
# Usage : packaging/linux/essayer.sh deb|rpm|appimage <image Docker> <dossier des paquets> [x64|arm64]
# L'architecture, x64 par défaut, doit être celle de la machine : rien n'est émulé.
# Demande docker, Xvfb, xdotool et xwininfo. Le serveur X virtuel tourne hors du conteneur : rien d'autre que le
# paquet et ses dépendances n'y est installé, ce qui éprouve la liste qu'il déclare.
set -euo pipefail

if [ $# -lt 3 ] || [ $# -gt 4 ]; then
  echo "Usage : $0 deb|rpm|appimage <image Docker> <dossier des paquets> [x64|arm64]" >&2
  exit 2
fi
format=$1
image=$2
paquets=$(cd "$3" && pwd)
arch=${4-x64}
case $arch in
  x64 | arm64) paquet=Persienne-linux-$arch ;;
  *)
    echo "Architecture « $arch » inconnue : attendu x64 ou arm64." >&2
    exit 2 ;;
esac

# Exécuté dans le conteneur : les bibliothèques chargées à l'exécution doivent être présentes,
# « Ouvrir… » et le téléchargement du modèle ne les demandant qu'après le démarrage.
controle='
for bibliotheque in libX11.so libICE.so libSM.so libXext.so libXi.so libXrandr.so libXcursor.so libXfixes.so \
    libfontconfig.so libGL.so libicuuc.so libssl.so; do
  ldconfig -p | grep -q "$bibliotheque" || { echo "$bibliotheque absente : dépendance non déclarée." >&2; exit 1; }
done'
# liblttng-ust ne sert qu'au traçage de .NET, facultatif et dans une version que les distributions n'ont plus.
controle_installe="$controle"'
if ldd /usr/lib/persienne/Persienne.Gui /usr/lib/persienne/*.so | grep "not found" | grep -v liblttng-ust; then
  echo "Bibliothèques introuvables après installation (ci-dessus)." >&2
  exit 1
fi
exec persienne'

case $format in
  deb)
    script="apt-get update -qq
apt-get install -y -qq --no-install-recommends /paquets/$paquet.deb
$controle_installe" ;;
  rpm)
    script="dnf install -y -q --setopt=install_weak_deps=False /paquets/$paquet.rpm
$controle_installe" ;;
  appimage)
    # Une AppImage ne déclare rien : on n'installe que ce que tout bureau Debian ou Ubuntu possède déjà.
    # Image attendue : ubuntu:24.04, à cause des noms d'ICU et d'OpenSSL.
    script="apt-get update -qq
apt-get install -y -qq --no-install-recommends ca-certificates libfontconfig1 libgl1 libice6 libsm6 libicu74 libssl3t64 \
  libx11-6 libxcursor1 libxext6 libxfixes3 libxi6 libxrandr2
$controle
cp /paquets/$paquet.AppImage /opt/
chmod 755 /opt/$paquet.AppImage
# Un conteneur n'a pas FUSE : l'AppImage se décompresse au lieu de se monter.
APPIMAGE_EXTRACT_AND_RUN=1 exec /opt/$paquet.AppImage" ;;
  *)
    echo "Format « $format » inconnu : attendu deb, rpm ou appimage." >&2
    exit 2 ;;
esac

export DISPLAY=:99
Xvfb "$DISPLAY" -ac -nolisten tcp >/dev/null 2>&1 &
serveur=$!
conteneur=
terminer() {
  if [ -n "$conteneur" ]; then
    docker logs "$conteneur" || true
    docker rm -f "$conteneur" >/dev/null || true
  fi
  kill "$serveur" || true
}
trap terminer EXIT
for _ in $(seq 30); do
  [ -S /tmp/.X11-unix/X99 ] && break
  sleep 1
done

conteneur=$(docker run -d --ipc=host -e DISPLAY -e DEBIAN_FRONTEND=noninteractive \
  -v /tmp/.X11-unix:/tmp/.X11-unix -v "$paquets:/paquets:ro" "$image" bash -euc "$script")
en_marche() { [ "$(docker inspect -f '{{.State.Running}}' "$conteneur")" = true ]; }
# La classe de fenêtre est celle que déclare persienne.desktop (StartupWMClass).
# xdotool search n'accepte qu'un motif : la classe d'abord, puis le titre de chaque fenêtre trouvée.
# Ses erreurs restent visibles dans le journal : les masquer ferait passer une commande fautive pour une fenêtre absente.
fenetre() {
  local id
  for id in $(xdotool search --onlyvisible --class '^Persienne\.Gui$'); do
    [ "$(xdotool getwindowname "$id")" = Persienne ] && return 0
  done
  return 1
}

# Ce que le serveur X et docker voient au moment d'un échec : sans cela, une fenêtre absente, mal nommée
# ou refermée donnent le même journal.
diagnostic() {
  echo "Fenêtre détectée avant l'échec : $vue"
  docker inspect -f 'Conteneur : {{.State.Status}}, code de sortie {{.State.ExitCode}}' "$conteneur" || true
  xwininfo -root -tree || true
}

# Dix minutes : l'installation des dépendances est comprise.
vue=non
for _ in $(seq 600); do
  if fenetre; then
    vue=oui
    break
  fi
  if ! en_marche; then
    echo "::error::$format sur $image : l'installation ou Persienne s'est arrêté avant l'ouverture de la fenêtre."
    diagnostic
    exit 1
  fi
  sleep 1
done
# Une application qui plante juste après avoir ouvert sa fenêtre ne doit pas passer.
sleep 10
if ! fenetre || ! en_marche; then
  echo "::error::$format sur $image : la fenêtre de Persienne ne s'est pas ouverte, ou s'est refermée."
  diagnostic
  exit 1
fi
echo "$format sur $image : Persienne démarre."
