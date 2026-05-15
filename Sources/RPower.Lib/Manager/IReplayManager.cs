using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de l'enregistrement et de la lecture des parties,
    /// permettant de stocker les mouvements effectués par les joueurs pendant une partie et de les rejouer ultérieurement.
    /// Ce manager est responsable de maintenir une liste des mouvements effectués, de fournir une méthode pour enregistrer chaque mouvement,
    /// et de permettre la lecture d'une partie en reproduisant les mouvements dans l'ordre où ils ont été effectués.
    /// Il peut également inclure une méthode pour réinitialiser l'enregistrement, effaçant tous les mouvements précédemment enregistrés.
    /// </summary>
    public interface IReplayManager
    {
        void RecordMove(Move move);
        void ReplayGame(Game g, Move[] moves);
        void Reset();
    }
}
