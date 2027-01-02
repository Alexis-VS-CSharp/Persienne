English | [Français](README.fr.md) | [Deutsch](README.de.md) | [Nederlands](README.nl.md) | [Español](README.es.md)

# Persienne

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/persienne-en-dark.png">
    <img alt="Persienne: redact your PDFs for good. Local processing, free software." src="docs/images/persienne-en-light.png" width="100%">
  </picture>
</p>

Persienne redacts a PDF file on your computer. You choose what must disappear, and Persienne
writes a **copy** in which what lies under the black boxes is removed for good: it is not just a
drawing placed on top. **Your original file is never modified.**

![Hiding is not removing: under a simple black cover, the name “Camille Verdelais” can still be found; in the redacted copy, it is gone.](docs/images/comparaison-en.png)

## Download Persienne

<p>
  <a href="https://apps.microsoft.com/detail/9nw4k8wnr379"><img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get it from Microsoft" height="56"></a>
</p>

**On Windows, install Persienne from the Microsoft Store (recommended)**, without any warning
screen; see [From the Microsoft Store](#from-the-microsoft-store). The direct downloads below
remain available, for Windows and for Linux.

Open the releases page: <https://github.com/Alexis-VS-CSharp/Persienne/releases>.
If the page cannot be found, sign in to GitHub with an account that has access to this
repository. If it does not offer any version yet, see [Publish a new version](#publish-a-new-version).

Under the most recent version, click **a single** file, the one for your computer:

| Your computer | File to download |
|---|---|
| Windows, x64 processor (AMD64: Intel or AMD) | **Persienne-windows-x64-setup.exe** (recommended) or **Persienne-windows-x64.zip** |
| Windows, ARM64 processor | **Persienne-windows-arm64-setup.exe** (recommended) or **Persienne-windows-arm64.zip** |
| Linux, Debian or Ubuntu (x64) | **Persienne-linux-x64.deb** |
| Linux, Fedora (x64) | **Persienne-linux-x64.rpm** |
| Other Linux distribution (x64) | **Persienne-linux-x64.AppImage** |
| Linux, Debian or Ubuntu (ARM64) | **Persienne-linux-arm64.deb** |
| Linux, Fedora (ARM64) | **Persienne-linux-arm64.rpm** |
| Other Linux distribution (ARM64) | **Persienne-linux-arm64.AppImage** |

None of these files is signed (Persienne has no publisher certificate).

## Install on Windows

You need a PC running 64-bit Windows. To find out which processor it has, open
**Settings**, **System**, **About**, and read the **System type** line:

- “x64-based processor” (also called AMD64): take an **x64** file;
- “ARM-based processor”: take an **arm64** file.

### From the Microsoft Store

On Windows, this is the recommended way. Click the button above, or search for Persienne in the
**Microsoft Store** app in Windows (Windows 10 version 1809 at least):

- without the “Windows protected your PC” screen, because Microsoft signs the application;
- the Store chooses the version suited to your processor and updates Persienne;
- uninstalling this version may **also delete the downloaded AI model**, which you would then
  have to download again after reinstalling (this behaviour has not been checked).

The instructions that follow are about the files downloaded from GitHub.

### With the installer

1. Download **Persienne-windows-x64-setup.exe** or **Persienne-windows-arm64-setup.exe**.
2. In your “Downloads” folder, double-click the file. If Windows shows
   “Windows protected your PC”, this is expected: click
   **More info**, then **Run anyway**.
3. If you want a shortcut on the desktop, tick **Create a desktop shortcut**.
   Click **Next**, then **Install**, then **Finish**.
4. Open **Persienne** from the Start menu.

The installation is for your account only, without administrator rights.

**Update.** Persienne can do it from its [Settings](#the-settings). You can also do it by hand:
close it, download the new installer and run it. It replaces the old version, with nothing to
uninstall first.

**Uninstall.** Close Persienne, open **Settings**, **Apps**, then
**Installed apps** (or **Apps & features**), and uninstall
**Persienne** (shown with its version number). The AI model stays on the PC: see
[Delete the AI model on Windows](#delete-the-ai-model-on-windows).

### Without installing, with the zip

1. Download **Persienne-windows-x64.zip** or **Persienne-windows-arm64.zip**.
2. In your “Downloads” folder, right-click the file, then
   **Extract All…**, and choose where to put Persienne. Do not open the program from inside the
   zip: it needs all the extracted files.
3. Open the extracted folder and double-click **Persienne.exe**. It sits among many other files,
   which must stay with it. Windows may hide the end of the name: in that case look for
   “Persienne”, of type “Application”.
4. On first launch, if Windows shows “Windows protected your PC”, click
   **More info**, then **Run anyway**.

There is nothing else to install. To find Persienne again easily, right-click
**Persienne.exe** and create a shortcut on the desktop, or pin it to the Start menu.

**Update.** From the [Settings](#the-settings), the update runs the installer: Persienne is then
installed on the computer, and you have to delete the extracted folder yourself (and your old
shortcut). To keep using it without installing, download the new zip, extract it into a new
folder, then delete the old one (and create your shortcut again). In both cases, the AI model
already downloaded is stored separately and stays in place.

**Uninstall.** Delete the folder where you extracted Persienne, and your shortcut. The AI model
stays on the PC.

### Delete the AI model on Windows

While Persienne is installed, the easiest way is the **Uninstall the local AI** button in the
[Settings](#the-settings). Otherwise, paste `%LOCALAPPDATA%` into the address bar of File
Explorer, press Enter, then delete the `Persienne` folder (it also holds your settings).

## Install on Linux

You need a computer with an x64 (Intel or AMD) or 64-bit ARM (ARM64) processor, with a graphical
desktop and the glibc system library in version 2.28 at least (the `ldd --version` command shows
yours). Distributions without glibc, such as Alpine, are not suitable.

To find out which processor you have, open a terminal and run `uname -m`:

- `x86_64`: take an **x64** file;
- `aarch64`: take an **arm64** file.

32-bit ARM processors (answer `armv7l`, for example) are not supported.

The packages are not signed, and there is no online repository: your update manager will never
offer a new version of Persienne. Persienne itself, however, can look
for the new version and install it from its [Settings](#the-settings).

**A limitation specific to Linux: you cannot drag a PDF into the window.** The welcome screen
there says “Open a PDF”: use the **Open a PDF…** or **Open…** button.

### Debian and Ubuntu (.deb)

Open a terminal in the folder where the downloaded file is, then run:

```sh
sudo apt install ./Persienne-linux-x64.deb      # x64 processor
sudo apt install ./Persienne-linux-arm64.deb    # ARM64 processor
```

Run only the line that matches your processor.

Then open **Persienne** from the applications menu.

- **Update**: download the new file and run the same command again.
- **Uninstall**: `sudo apt remove persienne`

### Fedora (.rpm)

Open a terminal in the folder where the downloaded file is, then run:

```sh
sudo dnf install ./Persienne-linux-x64.rpm      # x64 processor
sudo dnf install ./Persienne-linux-arm64.rpm    # ARM64 processor
```

Run only the line that matches your processor.

Be sure to use `dnf`: recent Fedora releases refuse this unsigned package with `rpm -i`. Then
open **Persienne** from the applications menu.

- **Update**: download the new file and run the same command again.
- **Uninstall**: `sudo dnf remove persienne`

### Other distributions (.AppImage)

The AppImage is a single file, which does not get installed.

1. Put **Persienne-linux-x64.AppImage** (or **Persienne-linux-arm64.AppImage**) wherever you
   like.
2. Make it executable: right-click, **Properties**, then the option that allows running it as a
   program (its name varies with the desktop). Or, in a terminal opened in its folder:
   `chmod +x Persienne-linux-x64.AppImage`, or
   `chmod +x Persienne-linux-arm64.AppImage`
3. Double-click it, or run `./Persienne-linux-x64.AppImage`, or
   `./Persienne-linux-arm64.AppImage`.

The AppImage does not install what is missing from the system. It needs:

- the libraries that a Debian or Ubuntu desktop usually has (X11 display, OpenGL, fontconfig,
  ICU, OpenSSL, certificates);
- FUSE (the `fusermount` or `fusermount3` command). Without it, run
  `./Persienne-linux-x64.AppImage --appimage-extract-and-run`, or
  `./Persienne-linux-arm64.AppImage --appimage-extract-and-run`.

It adds nothing to the applications menu.

- **Update**: replace the file with the new one, and make it executable in turn.
- **Uninstall**: delete the file.

### Delete the AI model on Linux

Uninstalling Persienne leaves the AI model in place. Before uninstalling, the easiest way is the
**Uninstall the local AI** button in the [Settings](#the-settings). Otherwise, erase the
`~/.local/share/Persienne` folder (in your home folder; `.local` is a hidden folder, which
Ctrl+H shows in most file managers); it also holds your settings.

## The AI model (to download once)

To find people's names and addresses, Persienne uses an AI model that is in none of the files to
download. The application guides you:

1. Open a PDF, then click **Detect names and addresses**.
2. The first time, a window asks for your agreement. Click **Download (476 MB)**
   (or **Not now** to give up).
3. About **476 MB** are downloaded from the huggingface.co site, **only once**. A bar shows the
   progress. The **Stop** button stops everything; an interrupted download starts again from
   scratch the next time.

**Your documents are never sent**: detection happens entirely on your computer. Apart from this
download, Persienne uses the Internet only for updates: looking for a new version (at startup
if you accepted it, or when you ask) and downloading it when you click. See [The
Settings](#the-settings). Detection itself works offline.

## Redact a PDF

![Everything happens on your computer: original PDF, selection and detection, review, redacted copy. The original stays intact.](docs/images/fonctionnement-en.png)

1. **Open**: click **Open…** (or **Open a PDF…** on the welcome screen). On Windows, you can
   also drag the PDF into the window; on Linux, this does not work. A PDF protected by a
   password, or whose permissions are restricted, is refused: first save a copy of it without
   protection.
2. **Mark what must disappear**, with one or more of these methods:
   - **Text**: drag the mouse over the text, as in a word processor.
   - **Rectangle**: draw a frame over any part of the page (photo, signature, stamp, scanned
     page).
   - Search for a word: type it in the “Word to redact” box, then click
     **Search**. All whole-word occurrences are found, with or without capitals and accents.
   - **Find sensitive data**: e-mail addresses, phone numbers, IBANs, bank cards, social security
     numbers, SIREN and SIRET.
   - **Detect names and addresses**: by the AI (see above).
3. **Review the list**, on the right. Click a line to see the place on the page. A ticked line
   will be redacted; untick it to keep the passage. The bin (or the Del key) removes the
   selected line. The **Undo** (Ctrl+Z) and **Redo** (Ctrl+Y) arrows go back over your actions.
   **All**, **To redact** and **Rejected** filter the list without changing anything in the
   redaction. **Reject all** unticks all the results found automatically, **Restore all** ticks
   them again; the areas you drew by hand do not change.
4. **After an AI detection, the review is mandatory**: check the list, add what is missing, then
   click **Confirm review**. Export stays blocked until this is done, and any change to the list
   requires confirming again.
5. **Export**: click **Export redacted copy…** and choose where to save it. The suggested name is
   that of the original followed by “-redacted”. Persienne reads the copy back before keeping it;
   if any content remains under a black box, no copy is written.
6. **Check**: open the copy and read it all again before sharing it.

Under the page, a floating bar lets you change page and display size. On the left, the thumbnails
lead to each page and show in black what will be redacted.

Persienne does not save your work in progress: the list of areas is lost on closing. If some
areas have not been exported, it asks you first (**Discard the areas** or
**Back to the document**).

### The Settings

At the top right, the round **Settings** button opens the settings screen. **Close** takes you
back to your document, as you left it.

- **Theme**: **Light** or **Dark**, and six colour sets (**Shutter blue**, the starting one,
  **Olive**, **Wisteria**, **Basque red**, **Slate** and **High contrast**). Your choice is
  remembered at the next launch. The pages of the document stay white.
- **Language**: **English**, **Français**, **Deutsch**, **Nederlands** or **Español**. At first,
  Persienne follows the language of the computer. **The new language applies the next time you
  start Persienne.**
- **Local AI**: the screen says whether the AI model is installed. **Uninstall the local AI**
  deletes its files (476 MB) after confirmation (**Uninstall** or **Keep it**). The rest of
  Persienne does not change, and the next detection will offer to download the model again.
- **Installed version**: the number of your Persienne.
- **Updates**: see below.

**Looking for a new version.** The check at startup is off until you accept it. From the first
launch, a banner offers it: **Accept** or **Decline**. It comes back at each launch until you answer. You can change your mind with the
**Check at startup** switch. The **Check for updates** button works even if this check is off.
Persienne then asks GitHub for the latest version, without sending any document or identifier.
When the check at startup finds a newer version, a banner announces it, with the **See the
update** button. Without an Internet connection, Persienne starts as usual, with no error
message.

**Installing the new version.** Click **Download and install** (the button shows the size of the
file). Nothing is downloaded before this click. What follows depends on your installation:

- **Windows, with the installer**: the installer starts and Persienne closes. Follow its steps,
  then open Persienne again from the Start menu. If some areas have not been exported, Persienne
  first asks whether to discard them.
- **Windows, with the zip**: the same, but the installer installs Persienne on this computer.
  The extracted folder stays where it is: delete it yourself.
- **AppImage**: the file is replaced. Close Persienne and open it again.
- **.deb and .rpm**: the system asks for your password. Then close Persienne and open it again.
- **Microsoft Store**: updates come through the Store; Persienne neither looks for nor installs
  anything itself.

If Persienne cannot offer a file suited to your installation, the **Open the releases page**
button takes its place.

## Limitations to know

- **The AI can miss names or addresses**, and suggest some wrongly. It looks for nothing else (no
  dates of birth or file numbers, for example).
- **Finding sensitive data only recognises the list above**, from the shape of the numbers,
  mostly French ones. It can miss some.
- **Images and scanned pages are not analysed**: neither the search, nor the finding of
  sensitive data, nor the AI sees anything in them if there is no text. Redact them with the
  **Rectangle** tool.
- **Only what is marked is redacted.** A name marked in one place may remain elsewhere: look for
  it with **Search**.
- **The file name is not redacted.** If it contains a name or a number, change it when
  exporting.
- Persienne removes hidden information from the copy (author and other document properties,
  comments, attachments). However, **hidden layers, links, bookmarks and scripts of the PDF may
  remain**, with their content. For a sensitive document, check them in your PDF reader.
- In the copy, form fields can no longer be edited, and an electronic signature is no longer
  valid.

## If something goes wrong

- **“The AI engine (ONNX Runtime) cannot be loaded on this system”**: a Windows component may be
  missing. You can try installing the “Microsoft Visual C++ Redistributable” that matches the
  installed version of Persienne, then restarting Persienne: x64 version
  <https://aka.ms/vs/17/release/vc_redist.x64.exe>, ARM64 version
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. The message shown gives the right link.
- **“The model could not be installed”**: check your Internet connection and the free space on
  the disk, then click **Detect names and addresses** again.
- **“The AI model in … cannot be loaded”**: delete the folder named in the message, then click
  **Detect names and addresses** again: Persienne will offer to download it again.
- **“A small image … is only partly covered”**: enlarge the rectangle to cover the whole image.

## The command line

Persienne also exists as a command line, for people used to the terminal (project
`src/Persienne`, help with `persienne --help`). It is **in neither the zips, nor the installers,
nor the Linux packages**: you have to build it from the source code. The `persienne` command
installed by the .deb and the .rpm opens the graphical application.

## Publish a new version

The files to download are built by GitHub, on request. **This is needed at least once for the
very first version to exist.**

1. On the GitHub page of the repository, open the **Actions** tab.
2. In the list on the left, choose **Publication**.
3. Click **Run workflow**, enter a version number never used before (for example
   `1.0.0`), then confirm with the **Run workflow** button.
4. When the run is over (green tick), the version appears on the releases page, with its ten
   files:
   - **Persienne-windows-x64-setup.exe** and **Persienne-windows-x64.zip**;
   - **Persienne-windows-arm64-setup.exe** and **Persienne-windows-arm64.zip**;
   - **Persienne-linux-x64.deb**, **Persienne-linux-x64.rpm** and **Persienne-linux-x64.AppImage**;
   - **Persienne-linux-arm64.deb**, **Persienne-linux-arm64.rpm** and
     **Persienne-linux-arm64.AppImage**.

Before publishing, GitHub installs and starts the Windows installers and the Linux packages
(Debian 12, Ubuntu 26.04, Fedora 45, and the AppImage on Ubuntu 24.04), the latter in x64 on an
x64 machine and in arm64 on an ARM64 machine. If one test fails, nothing is published.

The same run builds the Microsoft Store package, **store-windows**, which does not appear on the
releases page: it is downloaded at the bottom of the run's page, then sent to the Store by hand.
It is tested separately (**essai-store**). **Its failure does not block the GitHub release**:
check this test before sending anything.

## Privacy

Persienne processes your documents on your computer. The details are in the
[privacy policy](CONFIDENTIALITE.md).

## Licence

Persienne is distributed under the [GNU AGPL, version 3](LICENSE) licence.
