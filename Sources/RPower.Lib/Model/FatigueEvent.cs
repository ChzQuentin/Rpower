namespace RPower.Lib.Model
{
    /// <summary>
    /// Modelise un événement de fatigue dans le jeu, qui se produit lorsque les joueurs n'ont plus de mouvements possibles (par exemple, lorsque la grille est pleine).
    /// </summary>
    public class FatigueEvent : GameEvent
    {


        public FatigueEvent() : base(14) { }

        public override void Execute(Game game)
        {
            
            game.LastMoveColumn = -1; // on dis just qu'il a choisi
                                      // une colonne qui n'éxiste pas donc comme si il avait pas joué 
        }
    }
}