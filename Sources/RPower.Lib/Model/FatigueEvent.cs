namespace RPower.Lib.Model
{
    public class FatigueEvent : GameEvent
    {
        public override int Weight => 12;

        public override void Trigger(string s) { }

        public void Execute(Game game) { }
    }
}