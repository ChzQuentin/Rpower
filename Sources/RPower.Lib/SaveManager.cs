using System.Text.Json;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class SaveManager : ISaveManager, ISaveable
    {
        public int MaxSlots { get; } = 5;
        private readonly string saveDirectory = "saves";

        public SaveManager()
        {
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
        }

        public void Save(int slot)
        {
            if (slot < 1 || slot > MaxSlots)
            {
                Console.WriteLine($"Invalid Slot: it must be between 1 and {MaxSlots}.");
                return;
            }

            Console.WriteLine($"Saving to slot {slot}...");
            string path = GetPath(slot);
            File.WriteAllText(path, slot.ToString());
            Console.WriteLine($"Slot {slot} saved.");
        }

        public Game Load(int slot)
        {
            if (slot < 1 || slot > MaxSlots)
            {
                Console.WriteLine($"Invalid Slot: it must be between 1 and {MaxSlots}.");
                throw new ArgumentOutOfRangeException(nameof(slot));
            }

            string path = GetPath(slot);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Slot {slot} is empty.");
                throw new FileNotFoundException($"Slot {slot} not found.", path);
            }

            Console.WriteLine($"Loading slot {slot}...");
            throw new NotImplementedException("Load requires complete Player.cs to deserialize.");
        }

        public List<int> ListSlots()
        {
            List<int> slots = new List<int>();
            for (int i = 1; i <= MaxSlots; i++)
            {
                if (File.Exists(GetPath(i)))
                {
                    slots.Add(i);
                }
            }
            Console.WriteLine($"Occupied slots: [{string.Join(", ", slots)}]");
            return slots;
        }

        private string GetPath(int slot)
        {
            return Path.Combine(saveDirectory, $"save_slot_{slot}.json");
        }
    }
}