using Swashbuckle.Swagger;
using static System.Net.Mime.MediaTypeNames;

vxmlns = "http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns: x = "http://schemas.microsoft.com/winfx/2006/xaml"
             x: Class = "tela2.AdicionarUsuarioPage"
             Shell.NavBarIsVisible = "False"
             BackgroundColor = "White" >

    < Grid >
        < Grid.RowDefinitions >
            < RowDefinition Height = "60" />
            < RowDefinition Height = "*" />
        </ Grid.RowDefinitions >

        < !--Header azul-- >
        < Grid Grid.Row = "0" BackgroundColor = "#1E3A8A" >
            < Grid.ColumnDefinitions >
                < ColumnDefinition Width = "60" />
                < ColumnDefinition Width = "*" />
            </ Grid.ColumnDefinitions >

            < !--Botão Voltar-- >
            < ImageButton Grid.Column = "0"
                        Aspect = "Center"
                        WidthRequest = "30"
                        HeightRequest = "30"
                        BackgroundColor = "Transparent"
                        Clicked = "BtnVoltar_Clicked" >
                < ImageButton.Source >
                    < FontImageSource
                        Glyph = "←"
                        FontFamily = "Arial"
                        Size = "32"
                        Color = "White" />
                </ ImageButton.Source >
            </ ImageButton >

            < !--Título-- >
            < Label Grid.Column = "1"
                   Text = "Adicionar Usuário"
                   FontSize = "18"
                   FontAttributes = "Bold"
                   TextColor = "White"
                   VerticalOptions = "Center"
                   Margin = "0,0,20,0" />
        </ Grid >

        < !--Conteúdo do formulário-- >
        < ScrollView Grid.Row = "1" >
            < VerticalStackLayout Padding = "20" Spacing = "15" >

                < !--Nome completo-- >
                < Label Text = "Nome completo"
                       FontSize = "14"
                       TextColor = "#333333"
                       Margin = "0,5,0,0" />

                < Frame BorderColor = "#E0E0E0"
                       CornerRadius = "8"
                       Padding = "0"
                       HasShadow = "False"
                       BackgroundColor = "White" >
                    < Grid >
                        < Entry x: Name = "txtNomeCompleto"
                               Placeholder = "Digite o nome completo"
                               PlaceholderColor = "#AAAAAA"
                               TextColor = "#333333"
                               FontSize = "14"
                               HeightRequest = "50"
                               Margin = "40,0,10,0"
                               BackgroundColor = "Transparent" />

                        < Label Text = "👤"
                               FontSize = "18"
                               TextColor = "#999999"
                               VerticalOptions = "Center"
                               Margin = "15,0,0,0"
                               InputTransparent = "True" />
                    </ Grid >
                </ Frame >

                < !--E - mail-- >
                < Label Text = "E-mail"
                       FontSize = "14"
                       TextColor = "#333333"
                       Margin = "0,5,0,0" />

                < Frame BorderColor = "#E0E0E0"
                       CornerRadius = "8"
                       Padding = "0"
                       HasShadow = "False"
                       BackgroundColor = "White" >
                    < Grid >
                        < Entry x: Name = "txtEmail"
                               Placeholder = "Digite o e-mail"
                               PlaceholderColor = "#AAAAAA"
                               TextColor = "#333333"
                               FontSize = "14"
                               Keyboard = "Email"
                               HeightRequest = "50"
                               Margin = "40,0,10,0"
                               BackgroundColor = "Transparent" />

                        < Label Text = "✉"
                               FontSize = "16"
                               TextColor = "#999999"
                               VerticalOptions = "Center"
                               Margin = "15,0,0,0"
                               InputTransparent = "True" />
                    </ Grid >
                </ Frame >

                < !--Cargo-- >
                < Label Text = "Cargo"
                       FontSize = "14"
                       TextColor = "#333333"
                       Margin = "0,5,0,0" />

                < Frame BorderColor = "#E0E0E0"
                       CornerRadius = "8"
                       Padding = "0"
                       HasShadow = "False"
                       BackgroundColor = "White" >
                    < Grid >
                        < Picker x: Name = "pickerCargo"
                                Title = "Selecione um cargo"
                                TitleColor = "#AAAAAA"
                                TextColor = "#333333"
                                FontSize = "14"
                                HeightRequest = "50"
                                Margin = "40,0,10,0"
                                BackgroundColor = "Transparent" >
                            < Picker.Items >
                                < x:String > Gerente </ x:String >
                                < x:String > Supervisor </ x:String >
                                < x:String > Analista </ x:String >
                                < x:String > Assistente </ x:String >
                                < x:String > Desenvolvedor </ x:String >
                            </ Picker.Items >
                        </ Picker >

                        < Label Text = "💼"
                               FontSize = "16"
                               TextColor = "#999999"
                               VerticalOptions = "Center"
                               Margin = "15,0,0,0"
                               InputTransparent = "True" />
                    </ Grid >
                </ Frame >

                < !--Botão Salvar-- >
                < Button x: Name = "btnSalvar"
                        Text = "Salvar Usuário"
                        FontSize = "16"
                        FontAttributes = "Bold"
                        TextColor = "White"
                        BackgroundColor = "#1E3A8A"
                        HeightRequest = "50"
                        CornerRadius = "8"
                        Margin = "0,20,0,0"
                        Clicked = "BtnSalvar_Clicked" />

            </ VerticalStackLayout >
        </ ScrollView >
    </ Grid >

</ ContentPage >
