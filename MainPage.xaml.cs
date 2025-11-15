namespace CadastroEventos
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Define datas iniciais
            dtInicio.Date = DateTime.Today;
            dtTermino.Date = DateTime.Today;
        }

        // MÉTODO ASSÍNCRONO - IGUAL apostila
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Cria objeto Evento - IGUAL apostila
                Evento evento = new Evento
                {
                    Nome = txtNome.Text,
                    DataInicio = dtInicio.Date,
                    DataTermino = dtTermino.Date,
                    NumeroParticipantes = int.Parse(txtParticipantes.Text),
                    Local = txtLocal.Text,
                    CustoPorParticipante = decimal.Parse(txtCusto.Text)
                };

                // Navega para resumo - EXATAMENTE IGUAL apostila
                await Navigation.PushAsync(new ResumoPage()
                {
                    BindingContext = evento  // BindingContext IGUAL apostila
                });
            }
            catch (Exception)
            {
                await DisplayAlert("Erro", "Preencha todos os campos corretamente", "OK");
            }
        }
    }
}