using RPower.Lib.Model;
using System;
using System.Collections.Generic;
using System.Text;


namespace RPower.Lib.Manager
{
    public class AdhrenalineEventManager : PlayerEventManager
    {
        Pawn PlayerPawn { get; set;  }

        public void Adhrenaline(Pawn p)
        {
            PlayerPawn = p;
        }


        public override int Execute(Grid g, int col)
        {
            // 1. Sécurité : si la colonne est hors grille, on ne fait rien
            if (col < 0 || col >= Grid.COLS) return col;

            // 2. On cherche la toute première ligne VIDE
            int row = 0;
            while (row < Grid.ROWS && g.Get(col, row) != null)
            {
                row++;
            }

            // 3. Si on a trouvé une ligne vide (la grille n'est pas pleine)
            if (row < Grid.ROWS && PlayerPawn != null)
            {
                // On pose le deuxième pion
                Pawn bonusPawn = new Pawn(PlayerPawn.Color);
                g.Set(col, row, bonusPawn);
            }

            return col;
        }
    }
}
