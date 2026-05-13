using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IGridManager
    {
        bool AddPawn(Grid grid, int yAxis, bool isBot);
        bool DropPawn(Grid grid, int xAxis, int yAxis, int yAxis2);
        bool IsColumnFull(Grid grid);
        bool IsColumnFull(Grid grid, int yAxis, int xAxis);
    }
}
