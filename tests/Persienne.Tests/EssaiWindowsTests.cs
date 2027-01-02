using Xunit;

namespace Persienne.Tests;

/// <summary>packaging/windows/essayer.sh, avec un faux registre, un faux installeur et de faux outils Windows.</summary>
public sealed class EssaiWindowsTests : IDisposable
{
    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-essai-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    // L'installeur crée la clé .pdf pour s'inscrire dans « Ouvrir avec » : cela ne change pas sa valeur par défaut.
    [TheorieSousLinux]
    [InlineData(null, null, false, null)]
    [InlineData("AcroExch.Document", null, false, null)]
    [InlineData(null, "Persienne.pdf", false, "l'installation a changé la valeur par défaut de .pdf.")]
    [InlineData("AcroExch.Document", "Persienne.pdf", false, "l'installation a changé la valeur par défaut de .pdf.")]
    [InlineData(null, null, true, "l'installation a laissé l'ancien nom que Windows avait retenu.")]
    public async Task The_trial_fails_when_the_installation_touches_the_pdf_default_or_keeps_the_old_name(
        string? avant, string? ecrit, bool nomGarde, string? erreur)
    {
        // Le registre est un dossier : une clé est un sous-dossier, une valeur un fichier, « @ » celle par défaut.
        var registre = Path.Combine(_dossier, "registre");
        Directory.CreateDirectory(registre);
        if (avant is not null)
        {
            var pdf = Directory.CreateDirectory(Path.Combine(registre, "HKCU/Software/Classes/.pdf"));
            File.WriteAllText(Path.Combine(pdf.FullName, "@"), avant);
        }

        Outil("cygpath", """echo "$2" """);
        Outil("sleep", "");
        Outil("taskkill", "");
        // Comme le vrai : une clé sans valeur par défaut répond quand même à /ve, par une ligne REG_SZ.
        Outil("reg", """
            cle=$REGISTRE/${2//\\//}
            # Un nom de valeur peut être un chemin.
            nom=${4-}
            nom=${nom//\//_}
            if [ "$1" = add ]; then mkdir -p "$cle"; echo "$6" > "$cle/$nom"; exit; fi
            [ -d "$cle" ] || exit 1
            case ${3-} in
              /ve) echo "    (Default)    REG_SZ    $(cat "$cle/@" 2>/dev/null || echo '(value not set)')" ;;
              /v) [ -f "$cle/$nom" ] || exit 1; echo "    $4    REG_SZ    $(cat "$cle/$nom")" ;;
            esac
            """);
        // [Microsoft.Win32.Registry]::GetValue ne rend rien pour une clé absente, une ligne vide faute de valeur.
        Outil("powershell", """
            case "$*" in
              *MainWindowTitle*) printf 'Persienne\r\n' ;;
              *"GetValue('HKEY_CURRENT_USER\\"*)
                commande=$*
                cle=${commande#*HKEY_CURRENT_USER\\}
                cle=$REGISTRE/HKCU/${cle%%\'*}
                cle=${cle//\\//}
                if [ -d "$cle" ]; then printf '%s\r\n' "$(cat "$cle/@" 2>/dev/null)"; fi ;;
              *) echo "commande inconnue : $*" >&2; exit 1 ;;
            esac
            """);

        var installeur = Path.Combine(_dossier, "Persienne-windows-x64-setup.exe");
        Outil(Path.GetFileName(installeur), """
            application=$LOCALAPPDATA/Programs/Persienne
            menu="$APPDATA/Microsoft/Windows/Start Menu/Programs"
            mkdir -p "$application" "$menu" "$USERPROFILE/Desktop"
            touch "$menu/Persienne.lnk" "$USERPROFILE/Desktop/Persienne.lnk"
            printf '#!/usr/bin/env bash\n' > "$application/Persienne.exe"
            cp "$OUTILS/desinstalleur" "$application/unins000.exe"
            chmod +x "$application/Persienne.exe" "$application/unins000.exe"

            hkcu=$REGISTRE/HKCU/Software
            mkdir -p "$hkcu/Classes/Persienne.pdf/shell/open/command" "$hkcu/Classes/.pdf/OpenWithProgids" \
              "$hkcu/Persienne/Capabilities/FileAssociations" "$hkcu/RegisteredApplications" \
              "$hkcu/Microsoft/Windows/CurrentVersion/Uninstall/{A665E980-D00D-4429-B80E-5BF58CB988E0}_is1"
            echo '"C:\Persienne.exe" "%1"' > "$hkcu/Classes/Persienne.pdf/shell/open/command/@"
            touch "$hkcu/Classes/.pdf/OpenWithProgids/Persienne.pdf" "$hkcu/RegisteredApplications/Persienne"
            echo Persienne.pdf > "$hkcu/Persienne/Capabilities/FileAssociations/.pdf"
            if [ -z "$NOM_GARDE" ]; then
              rm -f "$hkcu/Classes/Local Settings/Software/Microsoft/Windows/Shell/MuiCache/"*FriendlyAppName
            fi
            if [ -n "$ECRIT" ]; then echo "$ECRIT" > "$hkcu/Classes/.pdf/@"; fi
            """);
        // Comme Inno : la clé .pdf, qu'il a pu créer, reste après la désinstallation.
        Outil("desinstalleur", """
            hkcu=$REGISTRE/HKCU/Software
            rm -r "$LOCALAPPDATA/Programs/Persienne" "$APPDATA/Microsoft/Windows/Start Menu/Programs/Persienne.lnk" \
              "$USERPROFILE/Desktop/Persienne.lnk" "$hkcu/Classes/Persienne.pdf" "$hkcu/Classes/.pdf/OpenWithProgids" \
              "$hkcu/Persienne" "$hkcu/RegisteredApplications/Persienne" "$hkcu/Microsoft/Windows/CurrentVersion/Uninstall"
            """);

        var (code, journal) = await EssaiLinuxTests.Lancer(_dossier, "packaging/windows/essayer.sh", [installeur], new()
        {
            ["LOCALAPPDATA"] = Path.Combine(_dossier, "local"),
            ["APPDATA"] = Path.Combine(_dossier, "roaming"),
            ["USERPROFILE"] = Path.Combine(_dossier, "profil"),
            ["REGISTRE"] = registre,
            ["OUTILS"] = _dossier,
            ["ECRIT"] = ecrit ?? "",
            ["NOM_GARDE"] = nomGarde ? "oui" : "",
        });

        Assert.True(code == (erreur is null ? 0 : 1), journal);
        Assert.Contains(erreur ?? "installation, démarrage et désinstallation réussis.", journal);
    }

    private void Outil(string nom, string script) => EssaiLinuxTests.Ecrire(Path.Combine(_dossier, nom), script);
}
