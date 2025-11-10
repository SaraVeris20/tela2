namespace tela2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("adicionarusuario", typeof(AdicionarUsuarioPage));
        }
    }
}