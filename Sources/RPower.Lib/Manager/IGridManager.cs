using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IGridManager
    {
        bool AddPawn(Grid grid, int yAxis);
        bool DropPawn(Grid grid, int xAxis, int yAxis);
        bool IsGridFull(Grid grid);
        bool IsColumnFull(Grid grid, int yAxis);
    }
}
