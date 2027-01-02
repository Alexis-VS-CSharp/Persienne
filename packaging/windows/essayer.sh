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
# Ce que persienne.iss inscrit pour les PDF : une clé et, s'il y a lieu, la valeur qu'elle doit porter.
associations=(
  'HKCU\Software\Classes\Persienne.pdf\shell\open\command|/ve'
  'HKCU\Software\Classes\.pdf\OpenWithProgids|/v Persienne.pdf'
  'HKCU\Software\Persienne\Capabilities\FileAssociations|/v .pdf'
  'HKCU\Software\RegisteredApplications|/v Persienne'
)
inscrite() { # <entrée de associations>
  # Sans guillemets : l'option et son nom sont deux arguments.
  reg query "${1%|*}" ${1#*|} >/dev/null 2>&1
}
# La valeur par défaut de .pdf pour ce compte, vide si elle n'existe pas. Pas « reg query /ve » : il répond
# « (value not set) » dès que la clé existe, et l'installeur la crée pour s'inscrire dans « Ouvrir avec ».
# tr : une clé sans valeur donne une ligne vide, une clé absente rien du tout.
defaut_pdf() {
  powershell -NoProfile -Command "[Microsoft.Win32.Registry]::GetValue('HKEY_CURRENT_USER\Software\Classes\.pdf', '', '')" |
    tr -d '\r'
}
# Le titre de la fenêtre, et non le seul processus : une boîte d'erreur au démarrage le garderait en vie.
fenetre() {
  [ "$(powershell -NoProfile -Command '(Get-Process Persienne -ErrorAction SilentlyContinue).MainWindowTitle' | tr -d '\r')" = Persienne ]
}
# Le nom que Windows garde d'une version installée au même endroit : l'installation doit le faire oublier.
nom_retenu='HKCU\Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache'
valeur_nom="$(cygpath -w "$application/Persienne.exe").FriendlyAppName"

mkdir -p "$(dirname "$temoin")"
touch "$temoin"

avant=$(defaut_pdf)
reg add "$nom_retenu" /v "$valeur_nom" /d Persienne.Gui /f >/dev/null
silencieux "$installeur" /TASKS=bureau || echec "l'installation a échoué."
for fichier in "$application/Persienne.exe" "$menu" "$bureau"; do
  [ -f "$fichier" ] || echec "« $fichier » manque après l'installation."
done
declaree || echec "la désinstallation n'est pas déclarée à Windows."
for association in "${associations[@]}"; do
  inscrite "$association" || echec "« ${association%|*} » manque après l'installation."
done
reg query 'HKCU\Software\Classes\Persienne.pdf\shell\open\command' /ve | grep -qF 'Persienne.exe" "%1"' ||
  echec "la commande d'ouverture des PDF ne transmet pas le fichier entre guillemets."
[ "$(defaut_pdf)" = "$avant" ] || echec "l'installation a changé la valeur par défaut de .pdf."
if reg query "$nom_retenu" /v "$valeur_nom" >/dev/null 2>&1; then
  echec "l'installation a laissé l'ancien nom que Windows avait retenu."
fi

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
for association in "${associations[@]}"; do
  if inscrite "$association"; then
    echec "« ${association%|*} » reste après la désinstallation."
  fi
done
for cle in 'HKCU\Software\Classes\Persienne.pdf' 'HKCU\Software\Persienne'; do
  if reg query "$cle" >/dev/null 2>&1; then
    echec "« $cle » reste après la désinstallation."
  fi
done
[ "$(defaut_pdf)" = "$avant" ] || echec "la désinstallation a changé la valeur par défaut de .pdf."
[ -f "$temoin" ] || echec "la désinstallation a supprimé le modèle d'IA."
echo "$(basename "$installeur") : installation, démarrage et désinstallation réussis."
