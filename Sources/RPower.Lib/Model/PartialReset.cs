namespace RPower.Lib.Events
{
    /// <summary>
    /// Model representant les arguments d'un evenement de reset partiel, incluant la ligne a partir de laquelle les jetons doivent etre effaces.
    /// Cet evenement est declenche lorsqu'une action de reset partiel est effectuee,
    /// indiquant que les jetons a partir de la ligne specifiee doivent etre effaces du plateau de jeu. 
    /// </summary>
    public class PartialResetEventArgs : EventArgs
    {
        public int StartingRowToClear { get; } 

        public PartialResetEventArgs(int startingRow)
        {
            StartingRowToClear = startingRow;
        }
    }
}