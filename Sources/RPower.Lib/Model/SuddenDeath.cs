namespace RPower.Lib.Events
{
    /// <summary>
    /// modelisant les arguments d'un evenement de debut de sudden death, incluant la nouvelle condition de victoire (alignement de 3) et le reset de la grille.
    /// </summary>
    public class SuddenDeathStartedEventArgs : EventArgs
    {
        public int NewWinningCondition { get; } = 3; // Prochain alignement de 3 gagne
        public bool GridReset { get; } = true;
    }
}