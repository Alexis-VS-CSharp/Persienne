# Signe une copie du paquet du Store avec un certificat d'essai, l'installe, vérifie que la fenêtre de Persienne
# s'ouvre, puis désinstalle. La copie signée et le certificat ne sont publiés nulle part.
# Usage : packaging/windows/store/essayer.ps1 <msixbundle>
# Demande Windows PowerShell 5.1, le SDK Windows et les droits d'administrateur. Fait confiance au certificat
# d'essai à l'échelle de la machine : à réserver à une machine jetable.
param([Parameter(Mandatory = $true)][string]$Paquet)
$ErrorActionPreference = 'Stop'

$travail = Join-Path ([IO.Path]::GetTempPath()) ([IO.Path]::GetRandomFileName())
$copie = Join-Path $travail 'essai.msixbundle'
$public = Join-Path $travail 'essai.cer'
$certificat = $null
$confiance = $null

# Le titre de la fenêtre, et non le seul processus : une boîte d'erreur au démarrage le garderait en vie.
function Test-Fenetre {
    @(Get-Process Persienne -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowTitle -ceq 'Persienne' }).Count -gt 0
}

try {
    New-Item -ItemType Directory $travail | Out-Null
    Copy-Item $Paquet $copie

    # Le certificat doit avoir pour sujet le Publisher du manifeste, qui dépend des variables du dépôt.
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::OpenRead($copie)
    try {
        $lecteur = New-Object IO.StreamReader($archive.GetEntry('AppxMetadata/AppxBundleManifest.xml').Open())
        $identite = ([xml]$lecteur.ReadToEnd()).Bundle.Identity
        $lecteur.Dispose()
    }
    finally {
        $archive.Dispose()
    }

    $certificat = New-SelfSignedCertificate -Type Custom -Subject $identite.Publisher -KeyUsage DigitalSignature `
        -CertStoreLocation Cert:\CurrentUser\My -TextExtension '2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}'
    Export-Certificate -Cert $certificat -FilePath $public | Out-Null
    $confiance = Import-Certificate -FilePath $public -CertStoreLocation Cert:\LocalMachine\TrustedPeople

    $signtool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" |
        Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
    if (-not $signtool) { throw 'signtool.exe introuvable : le SDK Windows manque sur cette machine.' }
    & $signtool.FullName sign /fd SHA256 /sha1 $certificat.Thumbprint $copie
    if ($LASTEXITCODE -ne 0) { throw "signtool a échoué (code $LASTEXITCODE)." }

    Add-AppxPackage -Path $copie
    $installe = Get-AppxPackage -Name $identite.Name
    if (-not $installe) { throw "le paquet « $($identite.Name) » n'apparaît pas après l'installation." }

    # Comme depuis le menu Démarrer : c'est l'application installée, avec l'identité du paquet, qui démarre.
    Start-Process "shell:AppsFolder\$($installe.PackageFamilyName)!Persienne"
    foreach ($essai in 1..60) {
        if (Test-Fenetre) { break }
        Start-Sleep -Seconds 1
    }
    # Une application qui plante juste après avoir ouvert sa fenêtre ne doit pas passer.
    Start-Sleep -Seconds 10
    if (-not (Test-Fenetre)) { throw "la fenêtre de Persienne ne s'est pas ouverte, ou s'est refermée." }
    Get-Process Persienne | Stop-Process -Force
    Get-Process Persienne -ErrorAction SilentlyContinue | Wait-Process -Timeout 30

    Remove-AppxPackage -Package $installe.PackageFullName
    if (Get-AppxPackage -Name $identite.Name) { throw 'le paquet reste installé après la désinstallation.' }
    Write-Host "$(Split-Path $Paquet -Leaf) : installation, démarrage et désinstallation réussis."
}
catch {
    Write-Host "::error::$(Split-Path $Paquet -Leaf) : $_"
    # L'application n'a pas de console : une erreur de démarrage ne se lit que dans les journaux de Windows.
    Get-WinEvent -FilterHashtable @{ LogName = 'Application'; ProviderName = '.NET Runtime', 'Application Error' } `
        -MaxEvents 5 -ErrorAction SilentlyContinue | Format-List TimeCreated, Message | Out-String | Write-Host
    foreach ($journal in 'Microsoft-Windows-AppXDeploymentServer/Operational', 'Microsoft-Windows-AppModel-Runtime/Admin') {
        Write-Host "--- $journal"
        Get-WinEvent -LogName $journal -MaxEvents 15 -ErrorAction SilentlyContinue |
            Format-List TimeCreated, Message | Out-String | Write-Host
    }
    exit 1
}
finally {
    if ($confiance) { Remove-Item "Cert:\LocalMachine\TrustedPeople\$($confiance.Thumbprint)" }
    if ($certificat) { Remove-Item "Cert:\CurrentUser\My\$($certificat.Thumbprint)" }
    Remove-Item $travail -Recurse -Force -ErrorAction SilentlyContinue
}
