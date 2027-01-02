[English](CONFIDENTIALITE.md) | Français | [Deutsch](CONFIDENTIALITE.de.md) | [Nederlands](CONFIDENTIALITE.nl.md) | [Español](CONFIDENTIALITE.es.md)

# Politique de confidentialité de Persienne

Dernière mise à jour : 2 janvier 2027.

Cette politique est publiée par l'éditeur de Persienne (compte GitHub
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Elle vaut pour l'application Persienne,
quelle que soit la façon de l'installer, et pour sa ligne de commande.

## En résumé

- Vos documents sont traités sur votre ordinateur. Persienne ne les envoie nulle part.
- L'application n'utilise Internet que pour deux choses : télécharger son modèle d'IA, et
  rechercher puis télécharger une mise à jour sur GitHub. La seconde n'a pas lieu au lancement tant
  que vous ne l'avez pas acceptée.
- Persienne n'a ni compte utilisateur, ni télémétrie, ni statistiques d'usage, ni publicité.
- L'éditeur de Persienne ne reçoit aucune donnée de l'application.

## Vos documents

Un PDF peut contenir des informations personnelles (noms, adresses, numéros). Persienne les lit
sur votre ordinateur pour vous proposer ce qu'il faut censurer, y compris avec son modèle d'IA,
puis écrit la copie censurée à l'endroit que vous choisissez. Votre fichier d'origine n'est pas
modifié.

L'application ne garde ni historique ni copie de vos documents. La ligne de commande peut, à
votre demande, écrire un fichier qui liste les passages repérés : il contient ces passages en
clair. Il reste sur votre ordinateur, et c'est à vous de le supprimer.

## Les deux accès à Internet

### Le modèle d'IA

Pour trouver les noms et les adresses, Persienne a besoin d'un modèle d'IA (environ 476 Mo). Il
n'est téléchargé que si vous le demandez : dans l'application, après avoir cliqué sur
**Télécharger** ; en ligne de commande, avec la commande d'installation du modèle. Il vient du
site [huggingface.co](https://huggingface.co) et des serveurs vers lesquels ce site redirige.

Comme pour tout téléchargement, ces serveurs voient alors votre **adresse IP** et les
informations techniques de la connexion. Persienne ne leur envoie ni document, ni extrait de
document. Le traitement de ces informations par Hugging Face est décrit dans sa
[politique de confidentialité](https://huggingface.co/privacy).

### Les mises à jour

L'application peut demander à GitHub s'il existe une version plus récente de Persienne. La ligne de
commande ne le fait jamais.

- **Au lancement**, seulement si vous l'acceptez. La vérification est désactivée d'ici là : Persienne
  vous pose la question une fois, et vous pouvez changer de réponse à tout moment dans les
  **Réglages**, avec **Vérifier au lancement**.
- **À la demande**, avec le bouton **Rechercher une mise à jour** des Réglages. Il interroge aussi
  GitHub, même si la vérification au lancement est désactivée.
- **Téléchargement** : une nouvelle version n'est téléchargée qu'après un clic sur **Télécharger et
  installer**, depuis l'adresse donnée par sa publication GitHub (GitHub redirige vers ses serveurs
  de fichiers).

GitHub voit alors votre **adresse IP** et les informations de connexion, dont le nom de
l'application, Persienne. Aucun document, aucun extrait de document et aucun identifiant n'est
envoyé. Le traitement de ces informations par GitHub est décrit dans sa
[déclaration de confidentialité](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
Le bouton **Ouvrir la page des versions**, lorsqu'il
s'affiche, ouvre GitHub dans votre navigateur.

La version du Microsoft Store ne fait pas cette recherche et ne télécharge aucune mise à jour : le
Store s'en charge.

En dehors de ces deux accès, l'application fonctionne hors ligne.

## Ce qui est enregistré sur votre ordinateur

Dans un dossier `Persienne` de vos données d'application :

- le modèle d'IA, si vous l'avez téléchargé. Vous pouvez le désinstaller dans les Réglages, à la
  rubrique **IA locale**, avec **Désinstaller** ;
- le thème de couleurs que vous avez choisi ;
- la langue que vous avez choisie dans les Réglages ;
- votre choix sur la vérification des mises à jour au lancement ;
- le fichier de mise à jour téléchargé, dans le sous-dossier `telechargements`. Sous Linux, il est
  supprimé une fois la mise à jour installée ; sous Windows, ou si l'installation n'aboutit pas, il
  y reste.

Vous pouvez supprimer ce dossier à tout moment. Le [README](README.fr.md) explique où le trouver.

## Ce qui ne dépend pas de Persienne

Le Microsoft Store, Windows et GitHub peuvent collecter leurs propres informations (par exemple
lors d'un téléchargement, d'une installation ou d'un plantage), selon leurs règles et vos
réglages. Persienne ne leur transmet pas vos documents.

## Vos droits et contact

L'éditeur ne détenant aucune donnée issue de l'application, il n'a rien à consulter, corriger ou
effacer de son côté. Pour toute question, ouvrez un message sur la page
[Issues du dépôt](https://github.com/Alexis-VS-CSharp/Persienne/issues). Cette page est
publique : n'y joignez aucun document et n'y écrivez aucune information personnelle.

Si le fonctionnement de Persienne change, cette page et sa date seront mises à jour.
