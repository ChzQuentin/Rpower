# Règles du jeu — RPower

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
- Des niveaux de difficulté supplémentaires pourront être ajoutés ultérieurement.

## 5. Équilibrage

- Les événements peuvent **avantager ou désavantager** un joueur.
- Les événements majeurs ont **une probabilité plus faible** pour maintenir un équilibre.
- Des événements spécifiques sont prévus pour résoudre les matchs nuls.
