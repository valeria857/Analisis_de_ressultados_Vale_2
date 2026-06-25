namespace Analisis_de_ressultados_Vale_2;

public partial class PaginaTres : ContentPage
{
	public PaginaTres()
	{
		InitializeComponent();
	}
    private async void OnVolverAlInicioClicked(object sender, EventArgs e)
    {
        // Destruye la página 3 y la 2 en un solo movimiento, volviendo a MenuPage
        await Navigation.PopToRootAsync();
    }
}