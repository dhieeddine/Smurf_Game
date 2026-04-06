# Relation entre `SmurfGame.Presentation` et `SmurfGame.Data`

## Vue d’ensemble
Le projet suit une séparation en couches :

- `SmurfGame.Presentation` : interface utilisateur (WPF, MVVM).
- `SmurfGame.Data` : modèle métier + logique de jeu + accès base de données (EF Core).

`SmurfGame.Presentation` consomme `SmurfGame.Data` via une référence de projet et des interfaces métier.

## 1) Référence de projet
Dans `SmurfGame.Presentation.csproj`, on trouve :

- `ProjectReference Include="..\SmurfGame.Data\SmurfGame.Data.csproj"`

Cela permet au projet UI d’utiliser les types du projet Data.

## 2) Injection au démarrage de l’application
Dans `App.xaml.cs` :

1. Création des options EF Core (`DbContextOptionsBuilder<SmurfGameContext>`)
2. Création du `SmurfGameContext`
3. Création du service métier `GameLogicService`
4. Injection de ce service dans `MainViewModel`

Ainsi, la couche UI parle à la logique métier via `IGameLogicService`.

## 3) Utilisation dans les ViewModels
Exemples d’utilisation de `SmurfGame.Data` dans la présentation :

- `DifficultyLevel`, `SmurfSpecialty` pour la configuration de session
- `IGameLogicService` pour les actions de jeu (`CreateSessionAsync`, etc.)

## 4) Bénéfice de cette relation
Cette relation apporte :

- séparation claire des responsabilités,
- meilleure maintenabilité,
- testabilité améliorée,
- possibilité d’évoluer la logique Data sans casser l’UI.

## Schéma rapide

`WPF Views` -> `ViewModels` -> `IGameLogicService` -> `GameLogicService` -> `SmurfGameContext` -> `SQL Server LocalDB`
