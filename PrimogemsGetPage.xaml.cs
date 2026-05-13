namespace GenshinGateKeeperApp;

public partial class PrimogemsGetPage : ContentPage
{
	public PrimogemsGetPage()
	{
		InitializeComponent();
	}

	private async void ReceivePrimogems(object sender, EventArgs e)
	{
		await DisplayAlert("LETS GET THOSE PRIMOGEMS", "Say thanks to Lord Barbatos!!!","THANK YOU, LORD BARBATOS!");
		await Navigation.PushAsync(new Reward());
	} 
}