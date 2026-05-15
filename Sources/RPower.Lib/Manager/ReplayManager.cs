using RPower.Lib.Model;
using System; 

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de l'enregistrement et de la lecture des parties,
    /// permettant aux joueurs de revoir les mouvements effectués pendant une partie après qu'elle soit terminée.
    /// Ce manager est responsable de fournir des méthodes pour enregistrer les mouvements effectués par les joueurs au cours d'une partie,
    /// de stocker ces mouvements dans un format approprié, et de fournir une méthode pour lire ces mouvements et les afficher d'une manière compréhensible
    /// pour les joueurs. Il peut également inclure des fonctionnalités pour réinitialiser l'enregistrement des mouvements ou pour gérer plusieurs
    /// enregistrements de parties différentes.
    /// </summary>
    public class ReplayManager : IReplayManager
    {
        private readonly List<Move> moves = new List<Move>();

        public void RecordMove(Move move)
        {
            moves.Add(move);
            
        }

        public void ReplayGame(Game g, Move[] moves)
        {
            if (moves.Length == 0)
            {
                System.Console.WriteLine("No moves to replay.");
                return;
            }
            System.Console.WriteLine("\n=== Replay ===");
            for (int i = 0; i < moves.Length; i++)
                System.Console.WriteLine($"Turn {i + 1} — {moves[i].PlayerName} : column {moves[i].PlayerChoiceColumn + 1}");
            System.Console.WriteLine("==============");
        }

        public void Reset()
        {
            moves.Clear();
        }

        public Move[] GetMoves() => moves.ToArray();
    }
}
