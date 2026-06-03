# RPower

RPower est notre projet de jeu développé en .NET, nous sommes trois développeurs juniors passionnés :  
- Quentin Cheze
- Axel de Gouyon
- Rayane Briki

Ce projet a pour objectif de nous permettre de monter en compétence en développement logiciel (architecture, UI, logique métier, travail en équipe) tout en créant un jeu jouable et évolutif.

## Contexte de l’application

RPower est une version personnalisée du jeu **Puissance 4**.

Le jeu reprend les règles classiques, auxquelles on ajoute des mécaniques supplémentaires créées par l’équipe afin de rendre les parties plus stratégiques et intéressantes.

L’application a été pensée comme un projet évolutif :
- d’abord une version console (logique métier)
- puis une intégration graphique
- puis une phase de persistance et d’améliorations avancées

### Objectifs pédagogiques

- Appliquer les principes de POO
- Concevoir une architecture logicielle propre et évolutive
- Travailler en équipe sur un projet long
- Mettre en place une CI/CD
- Gérer un projet complet de la conception à la livraison

### Planning du projet

- **Jalon 1 (28 mars)** : documents de conception
- **Jalon 2 (16 mai)** : application console + conception complète
- **Jalon 3 (30 mai)** : persistance + ajouts personnels
- **Jalon 4 (06 juin)** : application finale fonctionnelle
- **Jalon 5 (13 juin)** : vidéo de présentation

## Contexte de développement

### Technologies utilisées

- **Langage :** C#
- **Framework :** .NET
- **UI :** XAML / MAUI

### Outils tiers

- **PlantUML** : création des diagrammes (classes, séquences, paquetage…)
- **ChatGPT / Gemini / Claude** : debugging, création rapide des tests, aide à la compréhension
- **Git / GitLab** : gestion de version + CI
- **Discord** : communication et organisation de l’équipe

### CI / CD

La CI/CD est gérée via GitLab.

- [Wiki](https://codefirst.iut.uca.fr/gitlab/IUT_INF63/2026_1A_G12_MAUI/2026_1A_G2_DE-GOUYON_CHEZE_BRIKI/-/wikis/home)
- [Documentation](https://codefirst.iut.uca.fr/kubernetes/axdegouyon/doc-2026-1a-g2-de-gouyon-cheze-briki/)
- [SonarQube](https://codefirst.iut.uca.fr/sonarqube/dashboard?id=2026_1A_G2_DE-GOUYON_CHEZE_BRIKI)

## Launch

### Prérequis

- .NET SDK
- MAUI workload
- Git

### Commandes utiles

Cloner le projet :
```bash
git clone git@codefirst.iut.uca.fr:IUT_INF63/2026_1A_G12_MAUI/2026_1A_G2_DE-GOUYON_CHEZE_BRIKI.git
````

Restaurer les dépendances :

```bash
dotnet restore "Sources/RPower/RPower.csproj"
```

Compiler le projet :

```bash
dotnet build "Sources/RPower/RPower.csproj"
```

Lancer l’application :

```bash
dotnet run --project "Sources/RPower/RPower.csproj"
```

## État du projet

### Avancement global

- Application fonctionnelle en logique console
- Architecture et conception terminées
- UI en cours d’intégration
- Persistance en cours d’intégration

### Limitation

Le système de sauvegarde de partie et de classement n’est pas encore implémenté.

En attendant, un **stub de persistance** est utilisé.

### Solution

Pour activer la simulation ou tester les comportements liés à la persistance :

1. Ouvrir la classe correspondant au stub dans le projet
2. Repérer la variable / propriété booléenne d’activation
3. Modifier sa valeur : `false → true`

### Ce qu’il reste à faire

- Implémentation complète de la persistance XML
- Data Binding
- Navigation XAML
