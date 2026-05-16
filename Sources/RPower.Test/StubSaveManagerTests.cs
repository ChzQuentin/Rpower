//using RPower.Lib.Manager;
//using RPower.Lib.Model;

//namespace RPower.Stub
//{
//    public class StubSaveManager : SaveManager
//    {
//        private readonly Dictionary<int, Game> _slots = new Dictionary<int, Game>
//        {
//            [1] = new Game(4242, "MonsieurBattache", "RPowerIA", "Red", "Yellow", false, true)
//        };

//        public override Game? LoadGame(int slot)
//        {
//            _slots.TryGetValue(slot, out Game? game);
//            return game;
//        }

//        public override void SaveGame(int slot, Game game)
//        {
//            _slots[slot] = game;
//        }

//        public override bool UseStub() => true;
//    }
//}

///Pour faire les tests de stub manager, il faut mettre UseStub à true dans StubSaveManager.cs