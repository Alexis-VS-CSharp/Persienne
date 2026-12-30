#!/usr/bin/env bash
# Installe Persienne avec un installeur, vérifie que sa fenêtre s'ouvre, puis désinstalle.
# Usage : packaging/windows/essayer.sh <installeur .exe>
# Demande Windows et Git Bash. Remplace puis retire le Persienne du compte : à réserver à une machine jetable.
set -euo pipefail
# Git Bash transformerait /VERYSILENT en chemin de fichier.
export MSYS_NO_PATHCONV=1

if [ $# -ne 1 ]; then
  echo "Usage : $0 <installeur .exe>" >&2
  exit 2
fi
installeur=$1
local=$(cygpath -u "$LOCALAPPDATA")
application=$local/Programs/Persienne
menu="$(cygpath -u "$APPDATA")/Microsoft/Windows/Start Menu/Programs/Persienne.lnk"
bureau=$(cygpath -u "$USERPROFILE")/Desktop/Persienne.lnk
# Tient la place du modèle d'IA, que la désinstallation doit laisser.
temoin=$local/Persienne/modeles/temoin
journal=$(mktemp)

echec() {
  echo "::error::$(basename "$installeur") : $1"
  cat "$journal"
  exit 1
}
silencieux() { "$1" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART "${@:2}" /LOG="$(cygpath -w "$journal")"; }
# La désinstallation apparaît dans les paramètres de Windows, pour ce compte.
# La clé porte l'AppId de persienne.iss.
declaree() {
  reg query 'HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\{A665E980-D00D-4429-B80E-5BF58CB988E0}_is1' >/dev/null 2>&1
}
# Le titre de la fenêtre, et non le seul processus : une boîte d'erreur au démarrage le garderait en vie.
fenetre() {
  [ "$(powershell -NoProfile -Command '(Get-Process Persienne -ErrorAction SilentlyContinue).MainWindowTitle' | tr -d '\r')" = Persienne ]
}

mkdir -p "$(dirname "$temoin")"
touch "$temoin"

silencieux "$installeur" /TASKS=bureau || echec "l'installation a échoué."
for fichier in "$application/Persienne.exe" "$menu" "$bureau"; do
  [ -f "$fichier" ] || echec "« $fichier » manque après l'installation."
done
declaree || echec "la désinstallation n'est pas déclarée à Windows."

# Sa sortie dans le journal : une erreur de démarrage s'y lira, et l'étape n'attendra pas un Persienne resté ouvert.
"$application/Persienne.exe" >"$journal" 2>&1 &
for _ in $(seq 60); do
  if fenetre; then
    break
  fi
  sleep 1
done
# Une application qui plante juste après avoir ouvert sa fenêtre ne doit pas passer.
sleep 10
fenetre || echec "la fenêtre de Persienne ne s'est pas ouverte, ou s'est refermée."
taskkill /F /IM Persienne.exe
wait || true

silencieux "$application/unins000.exe" || echec "la désinstallation a échoué."
# unins000.exe passe la main à une copie de lui-même et peut rendre avant qu'elle ait fini.
for _ in $(seq 60); do
  if [ ! -e "$application" ] && [ ! -e "$menu" ] && [ ! -e "$bureau" ] && ! declaree; then
    break
  fi
  sleep 1
done
for reste in "$application" "$menu" "$bureau"; do
  [ ! -e "$reste" ] || echec "« $reste » reste après la désinstallation."
done
if declaree; then
  echec "la désinstallation reste déclarée à Windows."
fi
[ -f "$temoin" ] || echec "la désinstallation a supprimé le modèle d'IA."
echo "$(basename "$installeur") : installation, démarrage et désinstallation réussis."
