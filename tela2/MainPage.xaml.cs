namespace tela2
{
}
private async void AbrirAdicionarUsuario_Clicked(object sender, EventArgs e)
{
    await Navigation.PushAsync(new AdicionarUsuarioPage());
}
public partial class MainPage : ContentPage
{
    int count = 0;

    // Referência ao botão do contador
    private Button CounterBtn;

    public MainPage()
    {
        InitializeComponent();
        // Supondo que o botão tenha o nome "CounterBtn" no XAML
        CounterBtn = this.FindByName<Button>("CounterBtn");
    }

    // Corrigido: método de evento deve estar dentro da classe e sem modificador 'private' para eventos
    async void AbrirAdicionarUsuario_Clicked(object sender, EventArgs e)
    {
        // 'Navigation' está disponível dentro de ContentPage
        await Navigation.PushAsync(new AdicionarUsuarioPage());
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (CounterBtn != null)
        {
            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
