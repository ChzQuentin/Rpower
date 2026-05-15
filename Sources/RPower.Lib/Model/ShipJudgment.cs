using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Model représentant les arguments d'un événement d'jugement de navire, incluant la liste des pièces retirées.
    /// </summary>
    public class ShipJudgmentExecutedEventArgs : EventArgs
    {
        public List<(int Column, int Row)> RemovedPieces { get; }

        public ShipJudgmentExecutedEventArgs(List<(int Column, int Row)> removedPieces)
        {
            RemovedPieces = removedPieces;
        }
    }
}