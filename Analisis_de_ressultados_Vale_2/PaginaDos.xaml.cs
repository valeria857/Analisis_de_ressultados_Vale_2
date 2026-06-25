namespace Analisis_de_ressultados_Vale_2;

public partial class PaginaDos : ContentPage
{
	public PaginaDos()
	{
		InitializeComponent();
	}

    private async void OnIrAPaginaTresClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaginaTres());
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}