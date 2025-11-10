using tela2.Models;
using tela2.Services;

namespace tela2
{
    public partial class AdicionarUsuarioPage : ContentPage
    {
        private readonly UsuarioService _usuarioService;

        public AdicionarUsuarioPage()
        {
            InitializeComponent();
            _usuarioService = UsuarioService.Instance;

            // Adicionar itens ao Picker programaticamente
            pickerCargo.Items.Add("Gerente");
            pickerCargo.Items.Add("Supervisor");
            pickerCargo.Items.Add("Analista");
            pickerCargo.Items.Add("Assistente");
            pickerCargo.Items.Add("Desenvolvedor");
        }

        private async void BtnVoltar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void BtnSalvar_Clicked(object sender, EventArgs e)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(txtNomeCompleto.Text))
            {
                await DisplayAlert("Atenção", "Por favor, digite o nome completo", "OK");
                txtNomeCompleto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                await DisplayAlert("Atenção", "Por favor, digite o e-mail", "OK");
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                await DisplayAlert("Atenção", "Por favor, digite um e-mail válido", "OK");
                txtEmail.Focus();
                return;
            }

            if (pickerCargo.SelectedIndex == -1)
            {
                await DisplayAlert("Atenção", "Por favor, selecione um cargo", "OK");
                return;
            }

            // Criar novo usuário
            var novoUsuario = new Usuario
            {
                NomeCompleto = txtNomeCompleto.Text.Trim(),
                Email = txtEmail.Text.Trim().ToLower(),
                Cargo = pickerCargo.Items[pickerCargo.SelectedIndex]
            };

            // Salvar no serviço
            bool sucesso = await _usuarioService.AdicionarUsuario(novoUsuario);

            if (sucesso)
            {
                await DisplayAlert(
                    "Sucesso! 🎉",
                    $"Usuário '{novoUsuario.NomeCompleto}' cadastrado com sucesso!",
                    "OK");

                // Limpar campos
                LimparCampos();

                // Voltar para tela anterior
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert(
                    "Erro",
                    "Não foi possível cadastrar o usuário. Tente novamente.",
                    "OK");
            }
        }

        private void LimparCampos()
        {
            txtNomeCompleto.Text = string.Empty;
            txtEmail.Text = string.Empty;
            pickerCargo.SelectedIndex = -1;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}