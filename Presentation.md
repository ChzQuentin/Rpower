# Présentation du projet — RPower

## 1. Contexte

Le projet **RPower** est développé dans le cadre d’une évaluation de semestre du BUT Informatique. Il est réalisé sur une durée de deux mois par une équipe de trois développeurs juniors : Quentin Cheze, Axel de Gouyon et Rayane Briki.

Le projet suit une organisation en plusieurs jalons :

- **Jalon 1 (28 mars 2026)** : Rendu des documents de conception initiale (contexte, règles du jeu, personas, user stories, maquettes, diagrammes…)
- **Jalon 2 (16 mai 2026)** : Application fonctionnelle en ligne de commande + conception technique
- **Jalon 3 (30 mai 2026)** : Conception de la persistance et fonctionnalités supplémentaires
- **Jalon 4 (06 juin 2026)** : Application finale complète avec persistance
- **Jalon 5 (13 juin 2026)** : Rendu final (vidéo et clôture du projet)

Le développement est réalisé en **.NET avec C# et XAML**, avec une compatibilité **Windows**.

L’équipe travaille dans une simulation de startup, avec des outils collaboratifs :
- Dépôt de code partagé
- Organisation via Notion (Kanban)
- Communication via Discord

## 2. Origine du projet

Le choix du jeu s’inscrit dans une liste imposée, parmi laquelle le **Puissance 4** a été sélectionné.

Ce choix repose sur plusieurs éléments :
- Jeu connu et accessible
- Fort potentiel d’évolution
- Possibilités de personnalisation souvent sous-exploitées

L’objectif est de transformer un jeu classique en une expérience originale en y ajoutant de nouvelles règles. Le jeu sera développé en local uniquement, sans mode en ligne, afin de rester cohérent avec les contraintes de temps et de complexité.

## 3. Présentation du jeu

RPower est une version revisitée du **Puissance 4**, enrichie par des mécaniques et une ambiance immersive.

### Modes de jeu
- Joueur vs Joueur (local)
- Joueur vs IA (intelligence artificielle basique)

### Fonctionnalités principales
- Sauvegarde et restauration (persistance au démarage de l'application)
- Système de replay de partie
- Historique des parties
- Classement des joueurs

### Fonctionnalités facultatives
- difficultés variables (Easy, Medium, Hard)

### Univers
Le jeu se déroule dans un paquebot abandonné, où des combats à mort ont lieu entre différents groupes.

L’ambiance est :
- Sombre
- Métallique
- Oppressante

Le style graphique est en pixel art, pour une question de simplicité et favorisant l’immersion.

### Particularité du gameplay
En plus des règles classiques du Puissance 4, des **événements aléatoires** viendront perturber les parties :
- Cases inutilisables
- Déplacement de jeton

## 4. Objectifs de l’application
Le projet poursuit plusieurs objectifs :

### Objectifs pédagogiques
- Apprendre à développer une application complète
- Travailler l’architecture et l’organisation du code
- Maîtriser l’environnement **.NET / C# / XAML**
- Créer une **interface utilisateur fluide (UX)**

### Objectifs produit
- Concevoir un jeu Puissance 4 unique
- Proposer une expérience différenciante des autres

### Objectifs organisationnels
- Simuler le fonctionnement d’une startup
- Travailler en équipe efficacement

## 5. Perspectives d’évolution
On peut proposer de nombreuses possibilités d’évolution :

### Extensions techniques
- Version mobile
- Mode multijoueur en ligne

### Améliorations du gameplay
- IA avancée (intégration de modèles type LLM)
- 2v2

### Fonctionnalités sociales
- Chat entre joueurs
- Explication des décisions de l’IA

### Systèmes de progression
- Classement global
- Récompenses quotidiennes
- Système de points et skins

### Contenu narratif
- Ajout de factions
- Mode histoire

## 6. Différenciation et concurrence
RPower se distingue des autres Puissance 4 par :

### Identité unique
- Univers sombre et original dans un paquebot abandonné
- Thématique forte :
  > *"CONNECT 4 OR DIE"*

### Innovations de gameplay
- Introduction d’événements aléatoires
- Dynamique de jeu non statique
- Complexification stratégique

## 7. Cible
Le jeu s’adresse à :
- Joueurs occasionnels
- Passionnés de jeux de stratégie
- Amateurs de jeux indépendants
