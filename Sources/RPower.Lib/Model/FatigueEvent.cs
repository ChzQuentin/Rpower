namespace RPower.Lib.Model
{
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