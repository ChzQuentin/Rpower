# Présentation du projet — RPower

## 1. Contexte

Le projet **RPower** est développé dans le cadre d’une évaluation de semestre du BUT Informatique. Il est réalisé sur une durée de deux mois par une équipe de trois développeurs juniors : Axel, Rayane et Quentin.

Le projet suit une organisation en plusieurs jalons :

- **Jalon 1 (28 mars 2026)** : Rendu des documents de conception initiale (contexte, règles du jeu, personas, user stories, maquettes, diagrammes…)
- **Jalon 2 (16 mai 2026)** : Application fonctionnelle en ligne de commande + conception technique
- **Jalon 3 (30 mai 2026)** : Conception de la persistance et fonctionnalités supplémentaires
- **Jalon 4 (06 juin 2026)** : Application finale complète avec persistance
- **Jalon 5 (13 juin 2026)** : Rendu final (vidéo et clôture du projet)

Le développement est réalisé en **.NET avec C# et XAML**, avec une compatibilité **Windows et MacOS**.

L’équipe travaille dans une simulation de startup, avec des outils collaboratifs :
- Dépôt de code partagé
- Organisation via Notion (Kanban)
- Communication via Discord
- Documentation via Google Docs

## 2. Origine du projet

Le choix du jeu s’inscrit dans une liste imposée, parmi laquelle le **Puissance 4** a été sélectionné.

Ce choix repose sur plusieurs éléments :
- Jeu connu et accessible
- Fort potentiel d’évolution
- Possibilités de personnalisation souvent sous-exploitées

L’objectif est de transformer un jeu classique en une expérience originale en y ajoutant :
- De nouvelles règles
- Une complexité accrue
- Une identité forte

Le jeu sera développé **en local uniquement**, sans mode en ligne, afin de rester cohérent avec les contraintes de temps et de complexité.

## 3. Présentation du jeu

RPower est une version revisitée du **Puissance 4**, enrichie par des mécaniques inédites et une ambiance immersive.

### Modes de jeu
- **Joueur vs Joueur (local)**
- **Joueur vs IA** (intelligence artificielle basique)

### Fonctionnalités principales
- Système de **replay de partie**
- **Historique des parties**
- **Classement des joueurs**

### Univers et direction artistique
Le jeu se déroule dans un **paquebot abandonné**, où des combats à mort ont lieu entre différents groupes.

L’ambiance est :
- Sombre
- Métallique
- Oppressante

Le style graphique est en **pixel art**, inspiré de jeux indépendants, favorisant l’immersion et l’identité visuelle.

### Particularité du gameplay
En plus des règles classiques du Puissance 4, des **événements aléatoires** viendront perturber les parties :
- Cases rouillées inutilisables
- Déplacement des jetons
- Perturbations environnementales (ex : le bateau vacille)

## 4. Objectifs de l’application

Le projet poursuit plusieurs objectifs :

### Objectifs pédagogiques
- Apprendre à développer une application complète
- Comprendre la conception logicielle
- Travailler l’architecture et l’organisation du code

### Objectifs techniques
- Maîtriser l’environnement **.NET / C# / XAML**
- Créer une **interface utilisateur fluide (UX)**
- Implémenter une logique de jeu robuste

### Objectifs produit
- Concevoir un jeu unique malgré une base classique
- Proposer une expérience différenciante

### Objectifs organisationnels
- Simuler le fonctionnement d’une startup
- Travailler en équipe efficacement
- Améliorer la communication et la gestion de projet

## 5. Perspectives d’évolution

Le projet RPower possède de nombreuses possibilités d’évolution :

### Extensions techniques
- Version **mobile**
- Mode **multijoueur en ligne**

### Améliorations du gameplay
- IA avancée (ex : intégration de modèles type LLM)
- Nouvelles variantes de jeu (2v2, règles avancées)
- Ajout d’autres jeux dans le même univers

### Fonctionnalités sociales
- Chat entre joueurs
- Explication des décisions de l’IA

### Systèmes de progression
- Classement global
- Récompenses quotidiennes
- Système de points et skins

### Contenu narratif
- Ajout de **factions**
- Mode histoire

## 6. Différenciation et concurrence

RPower se distingue fortement des autres adaptations du Puissance 4.

### Identité unique
- Univers sombre et original : **paquebot abandonné**
- Thématique forte :
  > *"Le jeu de la survie — Alignez 4 ou mourez"*

### Innovations de gameplay
- Introduction d’**événements aléatoires**
- Dynamique de jeu non statique
- Complexification stratégique

### Direction artistique
- Style **pixel art**
- Ambiance immersive et marquée

Contrairement aux versions classiques souvent simples et épurées, RPower propose une **expérience narrative et stratégique enrichie**.

## 7. Organisation de l’équipe

L’équipe est composée de :

- **Quentin** : conception des idées et mécaniques
- **Rayane** : design UX et interface utilisateur
- **Axel** : organisation et gestion du projet

Tous participent également au développement technique.

### Méthodologie
- Travail collaboratif
- Organisation via Kanban
- Suivi des tâches et avancement régulier

## 8. Cible et identité

### Cible
Le jeu s’adresse à :
- Joueurs occasionnels
- Passionnés de jeux de stratégie
- Amateurs de jeux indépendants

### Identité visuelle
- Pixel art
- Univers inspiré de jeux narratifs
- Atmosphère immersive et sombre

---

# Règles du jeu

## 1. Règles générales

RPower est basé sur le **jeu classique Puissance 4**, avec quelques éléments uniques pour rendre le jeu plus stratégique et immersif.

- **Objectif** : Alignier 4 pions de sa couleur avant son adversaire.  
- **Conséquence visuelle** : Si un joueur échoue, son personnage subit une animation où l’adversaire le neutralise.
- **Grille** : 6 rangées x 7 colonnes.
- **Joueurs** : 2
- **Pions** : 21 par joueur (pions métal pour l'un et cuivre pour l'autre)

### Déroulement d’une partie

1. Les joueurs jouent **à tour de rôle**.
2. À son tour, un joueur choisit une colonne et y insère un pion.
3. Le pion tombe jusqu’à la position la plus basse disponible dans la colonne.
4. Le tour passe ensuite à l’autre joueur.

### Règles importantes

- Les pions ne peuvent être placés que dans des colonnes **non pleines**.
- Les pions **ne flottent pas** : ils tombent toujours sur le fond ou sur un autre pion (sauf évènements contraires).
- Un alignement de 4 pions peut être **horizontal, vertical ou diagonal**.

## 2. Événements aléatoires

Pour rendre chaque partie unique, des événements aléatoires peuvent survenir à chaque tour.  

- **Probabilité** : chaque tour, il y a 30% de chance que survienne un évènement.  
- **Effets** : un événement peut affecter le plateau, un joueur ou les deux, et durer un ou plusieurs tours.

### Événements environnementaux

| Événement           | Effet                                                                 | Probabilité | Nombre de tours |
|---------------------|---------------------------------------------------------------------|------------|----------------|
| Passage de rats      | Un rat traverse la grille et éjecte 1 à 3 pions aléatoires          | 14%        | 1              |
| Vibration du moteur  | Tous les pions descendent d’une case si possible                     | 10%        | 1              |
| Vague interne        | Tous les pions se décalent d’une case vers la droite                | 10%        | 1              |
| Coupure de courant   | La grille devient invisible (mode mémoire)                           | 8%         | 2              |
| Fuite de vapeur      | Une zone 3x3 devient inaccessible                                     | 8%         | 2              |
| Plancher instable    | Une colonne aléatoire tremble : tous ses pions descendent d’une case (le dernier est éjecté) | 8% | 1 |
| Tempête              | Une colonne entière est vidée                                        | 4%         | 1              |

### Événements liés aux joueurs

| Événement           | Effet                                                                 | Probabilité | Nombre de tours |
|---------------------|---------------------------------------------------------------------|------------|----------------|
| Main tremblante      | Le joueur actif peut faire tomber son pion dans la case à côté de celle visée | 8% | 3 |
| Adrénaline           | Le joueur peut jouer 2 fois d’affilée                                | 6%         | 1              |
| Panique              | Le joueur ne peut pas jouer dans les colonnes centrales              | 8%         | 3              |
| Visée parfaite       | Le joueur choisit exactement la case où tombe son pion               | 8%         | 1              |
| Fatigue              | Le coup du joueur est retardé (appliqué au tour suivant)             | 6%         | 1              |

### Événements en cas de match nul

| Événement           | Effet                                                                 | Probabilité | Nombre de tours |
|---------------------|---------------------------------------------------------------------|------------|----------------|
| Mort subite          | La grille est réinitialisée et le prochain alignement de 3 pions gagne la partie | 33,3% | 1 |
| Jugement du navire   | Le jeu supprime aléatoirement des pions jusqu’à ce qu’un gagnant émerge | 33,3% | 1 |
| Reset partiel        | La moitié haute de la grille est vidée                               | 33,3%     | 1              |

## 3. Gestion des pions et événements

- Un événement peut **déplacer ou détruire des pions** selon son effet.
- Si une case affectée est vide, l’événement n’a aucun impact.
- **Important** : un événement ne valide pas directement un alignement de pions. L’alignement est vérifié **après le tour complet du joueur**.

## 4. Mode contre IA

- L’IA respecte les mêmes règles que les joueurs humains.
- Elle **ne prédit pas le jeu**.
