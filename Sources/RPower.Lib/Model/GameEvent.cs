using RPower.Lib.Events;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Modele abstrait representant un evenement de jeu, avec une methode Execute qui prend en parametre une instance de Game et effectue les actions associees 
    /// a cet evenement. Chaque evenement a un poids (Weight) qui peut etre utilise pour determiner la probabilite d'apparition 
    /// de cet evenement dans le jeu.
    /// </summary>
    public abstract class GameEvent 
    {
        public  int Weight { get; set; }
        public int id { get; set; }    
        protected GameEvent(int Weight, int id)
        {
            this.Weight = Weight;
            this.id = id;

        }
        public abstract void Execute(Game game);
    }
}
