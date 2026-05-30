using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IBotManager
    {
        bool HasThreeInRow(Grid grid, Color botColor);
        bool OpponentHasThreeInRow(Grid grid, Color botColor);
        int ChooseColumn(Grid grid, Color botColor);
    }
}
