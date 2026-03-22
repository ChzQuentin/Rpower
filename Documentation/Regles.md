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

- **Probabilité** : chaque tour, un événement peut survenir selon une probabilité définie (par exemple 30%).  
- **Effets** : un événement peut affecter le plateau, un joueur ou les deux, et durer un ou plusieurs tours.

### Événements environnementaux

| Événement           | Effet                                                                 | Probabilité |
|---------------------|---------------------------------------------------------------------|------------|
| Passage de rats      | Un rat traverse la grille et éjecte 1 à 3 pions aléatoires          | 14%        |
| Vibration du moteur  | Tous les pions descendent d’une case si possible                     | 10%        |
| Vague interne        | Tous les pions se décalent d’une case vers la droite                | 10%        |
| Coupure de courant   | La grille devient invisible pendant 2 tours (mode mémoire)           | 8%         |
| Fuite de vapeur      | Une zone 3x3 devient inaccessible pendant 2 tours                    | 8%         |
| Plancher instable    | Une colonne aléatoire tremble : tous ses pions descendent d’une case (le dernier est éjecté) | 8% |
| Tempête              | Une colonne entière est vidée                                        | 4%         |

### Événements liés aux joueurs

| Événement           | Effet                                                                 | Probabilité |
|---------------------|---------------------------------------------------------------------|------------|
| Main tremblante      | Le joueur actif peut faire tomber son pion dans la case à côté de celle visée pendant 3 tours | 8% |
| Adrénaline           | Le joueur peut jouer 2 fois d’affilée pendant 1 tour                 | 6%         |
| Panique              | Le joueur ne peut pas jouer dans les colonnes centrales pendant 3 tours | 8% |
| Visée parfaite       | Le joueur choisit exactement la case où tombe son pion pendant 1 tour | 8% |
| Fatigue              | Le coup du joueur est retardé (appliqué au tour suivant) pendant 1 tour | 6% |

### Événements en cas de match nul

| Événement           | Effet                                                                 | Probabilité |
|---------------------|---------------------------------------------------------------------|------------|
| Mort subite          | La grille est réinitialisée et le prochain alignement de 3 pions gagne la partie | 33,3% |
| Jugement du navire   | Le jeu supprime aléatoirement des pions jusqu’à ce qu’un gagnant émerge | 33,3% |
| Reset partiel        | La moitié haute de la grille est vidée                               | 33,3% |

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

## 6. Conclusion

Les règles de RPower combinent les mécanismes classiques du Puissance 4 avec une dimension stratégique et dynamique grâce aux **événements aléatoires**. Chaque partie est donc unique et nécessite de s’adapter aux imprévus pour remporter la victoire.
