[English](CONFIDENTIALITE.md) | Français | [Deutsch](CONFIDENTIALITE.de.md) | [Nederlands](CONFIDENTIALITE.nl.md) | [Español](CONFIDENTIALITE.es.md)

# Politique de confidentialité de Persienne

Dernière mise à jour : 31 décembre 2026.

Cette politique est publiée par l'éditeur de Persienne (compte GitHub
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Elle vaut pour l'application Persienne,
quelle que soit la façon de l'installer, et pour sa ligne de commande.

## En résumé

- Vos documents sont traités sur votre ordinateur. Persienne ne les envoie nulle part.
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

## Le seul accès à Internet : le modèle d'IA

Pour trouver les noms et les adresses, Persienne a besoin d'un modèle d'IA (environ 476 Mo). Il
n'est téléchargé que si vous le demandez : dans l'application, après avoir cliqué sur
**Télécharger** ; en ligne de commande, avec la commande d'installation du modèle. Il vient du
site [huggingface.co](https://huggingface.co) et des serveurs vers lesquels ce site redirige.

Comme pour tout téléchargement, ces serveurs voient alors votre **adresse IP** et les
informations techniques de la connexion. Persienne ne leur envoie ni document, ni extrait de
document. Le traitement de ces informations par Hugging Face est décrit dans sa
[politique de confidentialité](https://huggingface.co/privacy).

Une fois le modèle téléchargé, Persienne fonctionne hors ligne.

## Ce qui est enregistré sur votre ordinateur

Dans un dossier `Persienne` de vos données d'application :

- le modèle d'IA, si vous l'avez téléchargé ;
- le thème de couleurs que vous avez choisi.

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
