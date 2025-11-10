using tela2.Services;
using tela2.Models;

namespace tela2
{
    public partial class MainPage : ContentPage
    {
        private readonly UsuarioService _usuarioService;

        public MainPage()
        {
            InitializeComponent();
            _usuarioService = UsuarioService.Instance;
            CarregarUsuarios();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CarregarUsuarios();
        }

        private void CarregarUsuarios()
        {
            var usuarios = _usuarioService.ObterTodos();
            collectionUsuarios.ItemsSource = usuarios;
            AtualizarContador();
        }

        private void AtualizarContador()
        {
            var total = _usuarioService.ObterTodos().Count;
            lblContador.Text = total == 1
                ? "1 usuário cadastrado"
                : $"{total} usuários cadastrados";
        }

        private async void OnAdicionarUsuarioClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("adicionarusuario");
        }

        private async void OnRemoverUsuario(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var usuarioId = button.CommandParameter?.ToString();

            if (string.IsNullOrEmpty(usuarioId))
                return;

            var usuario = _usuarioService.ObterPorId(usuarioId);
            if (usuario == null)
                return;

            bool confirmacao = await DisplayAlert(
                "Confirmar Exclusão",
                $"Deseja realmente remover o usuário '{usuario.NomeCompleto}'?",
                "Sim",
                "Não");

            if (confirmacao)
            {
                bool sucesso = await _usuarioService.RemoverUsuario(usuarioId);

                if (sucesso)
                {
                    await DisplayAlert("Sucesso", "Usuário removido com sucesso!", "OK");
                    CarregarUsuarios();
                }
                else
                {
                    await DisplayAlert("Erro", "Não foi possível remover o usuário.", "OK");
                }
            }
        }

        private async void OnLimparTodosClicked(object sender, EventArgs e)
        {
            var total = _usuarioService.ObterTodos().Count;

            if (total == 0)
            {
                await DisplayAlert("Aviso", "Não há usuários para remover.", "OK");
                return;
            }

            bool confirmacao = await DisplayAlert(
                "Confirmar Limpeza",
                $"Deseja realmente remover TODOS os {total} usuários?",
                "Sim",
                "Não");

            if (confirmacao)
            {
                await _usuarioService.LimparTodos();
                await DisplayAlert("Sucesso", "Todos os usuários foram removidos!", "OK");
                CarregarUsuarios();
            }
        }
    }
}