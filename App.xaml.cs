namespace CadastroEventos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Habilita navegação entre páginas
            MainPage = new NavigationPage(new MainPage());
        }
    }
}