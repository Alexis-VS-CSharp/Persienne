English | [Français](CONFIDENTIALITE.fr.md) | [Deutsch](CONFIDENTIALITE.de.md) | [Nederlands](CONFIDENTIALITE.nl.md) | [Español](CONFIDENTIALITE.es.md)

# Persienne privacy policy

Last updated: 2 January 2027.

This policy is published by the publisher of Persienne (GitHub account
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). It applies to the Persienne application,
however you install it, and to its command line.

## In short

- Your documents are processed on your computer. Persienne does not send them anywhere.
- The application uses the Internet for two things only: downloading its AI model, and looking for
  and downloading an update from GitHub. The second does not happen at startup unless you accept it.
- Persienne has no user account, no telemetry, no usage statistics and no advertising.
- The publisher of Persienne receives no data from the application.

## Your documents

A PDF may contain personal information (names, addresses, numbers). Persienne reads it on your
computer to suggest what should be redacted, including with its AI model, then writes the redacted
copy wherever you choose. Your original file is not modified.

The application keeps no history and no copy of your documents. The command line can, at your
request, write a file listing the passages found: it contains those passages in clear text. It
stays on your computer, and it is up to you to delete it.

## The two Internet accesses

### The AI model

To find names and addresses, Persienne needs an AI model (about 476 MB). It is downloaded only if
you ask for it: in the application, after clicking **Download**; on the command line, with the
model installation command. It comes from the site [huggingface.co](https://huggingface.co) and
from the servers that site redirects to.

As with any download, those servers then see your **IP address** and the technical details of the
connection. Persienne sends them no document and no extract from a document. How Hugging Face
processes this information is described in its
[privacy policy](https://huggingface.co/privacy).

### Updates

The application can ask GitHub whether a newer version of Persienne exists. The command line never
does.

- **At startup**, only if you accept. The check is off until then: Persienne asks you once, and you
  can change your answer at any time in **Settings**, with **Check at startup**.
- **On request**, with the **Check for updates** button in Settings. It asks GitHub too, even if the
  check at startup is off.
- **Download**: a newer version is downloaded only after you click **Download and install**, from
  the address given by its GitHub release (GitHub redirects to its file servers).

GitHub then sees your **IP address** and the connection information, including the name of the
application, Persienne. No document, no extract from a document and no identifier is sent. How
GitHub processes this information is described in its [privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
The **Open the releases page** button, when shown, opens GitHub in your web browser.

The Microsoft Store version does not do this check and downloads no update: the Store takes care of
updates.

Apart from these two accesses, the application works offline.

## What is stored on your computer

In a `Persienne` folder within your application data:

- the AI model, if you downloaded it. You can uninstall it in Settings, under **Local AI**, with
  **Uninstall**;
- the colour theme you chose;
- the language you chose in Settings;
- your choice about checking for updates at startup;
- the update file you downloaded, in the `telechargements` subfolder. On Linux it is deleted once
  the update is installed; on Windows, or if the installation does not complete, it stays there.

You can delete this folder at any time. The [README](README.md) explains where to find it.

## What does not depend on Persienne

The Microsoft Store, Windows and GitHub may collect their own information (for example during a
download, an installation or a crash), according to their rules and your settings. Persienne does
not pass your documents on to them.

## Your rights and contact

As the publisher holds no data from the application, there is nothing for it to access, correct or
erase on its side. For any question, open a message on the
[repository's Issues page](https://github.com/Alexis-VS-CSharp/Persienne/issues). This page is
public: do not attach any document and do not write any personal information there.

If the way Persienne works changes, this page and its date will be updated.
