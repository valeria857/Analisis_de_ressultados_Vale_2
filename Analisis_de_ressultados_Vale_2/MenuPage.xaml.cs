namespace Analisis_de_ressultados_Vale_2;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
		InitializeComponent();
	}

    private async void OnIrAPaginaDosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaginaDos());
    }
}