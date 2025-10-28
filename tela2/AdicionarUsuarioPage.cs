
// Remova a linha abaixo, pois ela é inválida em arquivos .cs e está causando todos os erros listados:
// <? Xml version = "1.0" encoding = "utf-8" ?>

// O restante do código C# deve permanecer como está.
// O cabeçalho XML só é permitido em arquivos .xaml, nunca em arquivos .cs.
// Se você precisa de um cabeçalho XML, coloque-o apenas no arquivo .xaml correspondente.
public partial class AdicionarUsuarioPage : ContentPage
{
    public AdicionarUsuarioPage()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }

    private void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        // Lógica para voltar
        Navigation?.PopAsync();
    }

    private void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        // Lógica para salvar usuário
    }
}
