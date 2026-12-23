# Déploiement

Clés à renseigner dans les variables d'environnement du site. Sur MonsterASP : panneau → site →
**Scripting → Environment variables**, puis **Restart application**. Selon MonsterASP, ces variables ne
sont pas stockées dans les fichiers publiés.

En production, le site refuse de démarrer tant qu'une clé marquée **obligatoire** manque. Le journal
stdout liste alors les clés à renseigner.

## Base de données

| Clé | Valeur |
|---|---|
| `ConnectionStrings__Default` | **obligatoire**. Chaîne SQL Server de l'hébergeur, avec identifiant et mot de passe SQL |
| `Database__Provider` | `SqlServer` |
| `Database__Initialization` | `Migrate` : le site applique les migrations en attente au démarrage. Indispensable sur une base neuve, qui n'a encore aucune table. `None` suppose que les migrations ont été appliquées à part, avant la publication. |

## Courriel

`Email__Host`, `Email__FromAddress` et `Email__SiteUrl` (en `https`) sont **obligatoires** :
sans eux, le site ne démarre pas.

Avec Gmail : `Email__Host` = `smtp.gmail.com`, `Email__UserName` et `Email__FromAddress` = l'adresse Gmail
complète, `Email__Password` = un **mot de passe d'application**, jamais celui du compte.

| Clé | Valeur |
|---|---|
| `Email__Host` | serveur SMTP |
| `Email__Port` | `587` |
| `Email__UseSsl` | `true` |
| `Email__UserName` | utilisateur SMTP |
| `Email__Password` | mot de passe SMTP |
| `Email__FromAddress` | adresse expéditeur |
| `Email__FromDisplayName` | `DotnetNiger` |
| `Email__SiteUrl` | `https://votre-domaine` |
| `Email__ContactAddress` | adresse de contact |

## Premier super administrateur

Base neuve, ou base sans aucun `SuperAdmin` : un administrateur existant à cette adresse reçoit alors le rôle.
À supprimer ensuite. L'adresse sert d'identifiant de connexion. Le mot de passe
doit compter 12 caractères au moins, avec majuscule, minuscule, chiffre et symbole. Sinon, le compte
n'est pas créé et le journal l'indique, mais le site démarre quand même.

| Clé | Valeur |
|---|---|
| `AdminBootstrap__Email` | adresse du compte |
| `AdminBootstrap__Password` | mot de passe initial |

## Connexion externe

Facultatif. Un fournisseur sans identifiant ou sans secret est ignoré, son bouton n'apparaît pas.

Adresse de retour à déclarer chez chaque fournisseur, à l'identique :

| Fournisseur | Adresse de retour |
|---|---|
| Google | `https://votre-domaine/connexion/google/retour` |
| GitHub (OAuth App) | `https://votre-domaine/connexion/github/retour` |

| Clé | Valeur |
|---|---|
| `ExternalProviders__Providers__Google__ClientId` | identifiant client |
| `ExternalProviders__Providers__Google__ClientSecret` | secret |
| `ExternalProviders__Providers__GitHub__ClientId` | identifiant client |
| `ExternalProviders__Providers__GitHub__ClientSecret` | secret |