# ProjectFlow

ProjectFlow est une application de gestion de projet composée de :

- un backend API C# (`backend/ProjectFlow`) qui expose une API REST pour charger et analyser des fichiers CSV de tâches,
- un frontend Angular (`frontend/AngularPortfolio`) qui affiche les données et interagit avec l'API.

## Structure du projet

- `backend/ProjectFlow` : application ASP.NET Core Web API en .NET 10.
- `frontend/AngularPortfolio` : application Angular 21 pour l'affichage côté client.
- `pdf.csv`, `pdfex.csv`, `pdfexo1.csv`, `pdfexo2.csv` : jeux de données de tâches au format CSV.

## Backend API

L'API backend reçoit un fichier CSV par requête `POST` à l'endpoint :

- `POST /api/ProjectFlow` avec un formulaire multipart contenant `formFile`

Elle retourne le résultat de l'analyse du projet au format JSON. Le backend est configuré pour autoriser les requêtes CORS depuis `http://localhost:4200`.

### Lancer le backend

Depuis la racine du projet :

```powershell
cd backend\ProjectFlow
dotnet run
```

## Frontend Angular

Le frontend utilise une application Angular pour afficher les informations de projet et envoyer le fichier CSV au backend.

### Lancer le frontend

Depuis le dossier `frontend/AngularPortfolio` :

```bash
npm install
npm start
```

Le frontend est accessible par défaut sur `http://localhost:4200`.

## Format des fichiers CSV

Chaque fichier utilise le séparateur `;` et contient les colonnes suivantes :

- `Tâches` : identifiant de la tâche.
- `Descriptions` : description de l'activité.
- `Durée(j)` : durée de la tâche en jours.
- `Contraintes` : dépendances ou contraintes liées à la tâche.

Les contraintes peuvent être :

- `début` : tâche sans prérequis, point de départ.
- une ou plusieurs lettres : identifiants de tâches précédentes séparés par des virgules.

## Utilisation des données

Vous pouvez utiliser les fichiers CSV pour :

- tester le backend API en uploadant les fichiers,
- visualiser et analyser les tâches depuis l'application Angular,
- étudier la planification, le chemin critique et l'ordonnancement des tâches.
