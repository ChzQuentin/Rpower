namespace RPower.Lib.Model
{
    public class PanicEvent : GameEvent
    {
        public override int Weight => 10;

        public override void Trigger(string s) { }

        public int Execute(Grid g, int playerChoiceColumn)
        {
            const int centralColumn = 3;
            if (playerChoiceColumn != centralColumn)
                return playerChoiceColumn;
            for (int i = 0; i < Grid.COLS; i++)
            {
                if (i != centralColumn && !g.IsColumnFull(i))
                    return i;
            }
            return playerChoiceColumn;
        }
    }
}