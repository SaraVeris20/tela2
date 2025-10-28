namespace tela2
{
    public partial class AppShell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("adicionarusuario", typeof(AdicionarUsuarioPage));
        }
    }

    public partial class AdicionarUsuarioPage : ContentPage
    {
    }
}