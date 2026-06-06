using RPower.Lib.Managers;
using RPower.Lib.Persistence;
using RPower.Xml;

namespace RPower
{
    public partial class App : Application
    {
        public static new App Current => (App)Application.Current!;

        public readonly GameManager GameManager;

        public readonly ILoadManager LoadManager;

        public readonly ISaveManager SaveManager;

        public App()
        {
            InitializeComponent();

            GameManager = new GameManager();
            LoadManager = new XmlLoadManager();
            SaveManager = new XmlSaveManager();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}