# Smurf Game

Jeu desktop `.NET 8` (WPF + couche Data EF Core) inspiré de l’univers des Schtroumpfs.

## Concept du jeu

Les Schtroumpfs partent en expédition dans une forêt magique pour trouver de la salsepareille, guidés par le Grand Schtroumpf.

Pendant la partie :
- Le joueur contrôle un Schtroumpf sur une grille.
- Des ennemis apparaissent : `Spider` et `BzzFly`.
- Des objets (items) sont disponibles :
  - `Berry` : soigne la créature qui marche dessus.
  - `Red Potion` : soin amplifié, réservé aux Schtroumpfs.
  - `Blue Potion` : soigne toutes les créatures de la forêt.
- Le but est de survivre, gérer la santé, éviter les bugs et progresser dans la forêt.

## Architecture du projet

- `SmurfGame.Presentation` : interface WPF (MVVM), vues, contrôles, assets.
- `SmurfGame.Data` : entités métier, logique de jeu, persistance EF Core.

## Prérequis

- `Windows 10/11`
- `.NET SDK 8.0`
- `Visual Studio 2022` (recommandé) avec workload `.NET desktop development`
- `SQL Server LocalDB` (pour la persistance locale)

## Installation

### 1) Cloner le dépôt

```bash
git clone <URL_DU_REPO>
cd <NOM_DU_DOSSIER>
```

### 2) Restaurer les dépendances

```bash
dotnet restore
```

### 3) Appliquer la base de données (optionnel mais recommandé)

Depuis Visual Studio (Package Manager Console) :

```powershell
Update-Database
```

Ou via CLI EF Core (si `dotnet-ef` est installé) :

```bash
dotnet ef database update --project SmurfGame.Data --startup-project SmurfGame.Presentation
```

### 4) Compiler

```bash
dotnet build
```

## Lancer le jeu

### Avec Visual Studio

1. Ouvrir la solution.
2. Définir `SmurfGame.Presentation` comme projet de démarrage.
3. Lancer avec `F5`.

### Avec CLI

```bash
dotnet run --project SmurfGame.Presentation/SmurfGame.Presentation.csproj
```

## Manuel d’utilisation

1. **Écran d’accueil** : démarrer une nouvelle session.
2. **Setup** : choisir difficulté et spécialité.
3. **Jeu** :
   - Déplacer le Schtroumpf avec les boutons directionnels (ou flèches selon l’écran actif).
   - Éviter les ennemis (`Spider`, `BzzFly`).
   - Ramasser les items pour récupérer des points de vie.
4. **Blue Potion** : peut aussi être activée depuis l’action dédiée.
5. **Objectif** : rester en vie et avancer dans l’exploration.

## Commandes Git utiles pour publier sur GitHub

```bash
git add .
git commit -m "Comment"
git branch -M main
git remote add origin https://github.com/dhieeddine/Smurf_Game.git
git push -u origin main
```

## Auteurs / Contribution

Les contributions sont bienvenues via `issues` et `pull requests`.
