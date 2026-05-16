using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class SaveManagerTests
    {
        [Fact]
        public void SaveGame_PuisLoadGame_RetourneMemePart()
        {
            var sm = new SaveManager();
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            sm.SaveGame(1, game);
            Assert.Same(game, sm.LoadGame(1));
        }

        [Fact]
        public void LoadGame_SlotInexistant_RetourneNull()
        {
            var sm = new SaveManager();
            Assert.Null(sm.LoadGame(99));
        }

        [Fact]
        public void SaveGame_ÉcraseSlotExistant()
        {
            var sm = new SaveManager();
            var game1 = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            var game2 = new Game(2, "A", "B", "Red", "Yellow", false, false);
            sm.SaveGame(1, game1);
            sm.SaveGame(1, game2);
            Assert.Same(game2, sm.LoadGame(1));
        }

        [Fact]
        public void SaveGame_PlusieursSlots_IndépendantsEntrEux()
        {
            var sm = new SaveManager();
            var g1 = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            var g2 = new Game(2, "A", "B", "Red", "Yellow", false, false);
            sm.SaveGame(1, g1);
            sm.SaveGame(2, g2);
            Assert.Same(g1, sm.LoadGame(1));
            Assert.Same(g2, sm.LoadGame(2));
        }

        [Fact]
        public void SaveGame_SlotZero_FonctioneCommeAutresSlots()
        {
            var sm = new SaveManager();
            var game = new Game(0, "X", "Y", "Red", "Yellow", false, false);
            sm.SaveGame(0, game);
            Assert.Same(game, sm.LoadGame(0));
        }

        [Fact]
        public void LoadGame_AprèsRien_SlotInexistant_RetourneNull()
        {
            var sm = new SaveManager();
            Assert.Null(sm.LoadGame(0));
        }

        [Fact]
        public void SaveGame_SlotMaximum_FonctioneCorrectement()
        {
            var sm = new SaveManager();
            var game = new Game(5, "J1", "J2", "Red", "Yellow", false, false);
            sm.SaveGame(GameManager.SAVE_MAX_SLOTS, game);
            Assert.Same(game, sm.LoadGame(GameManager.SAVE_MAX_SLOTS));
        }
    }
}
