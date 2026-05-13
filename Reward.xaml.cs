namespace GenshinGateKeeperApp;
using CommunityToolkit.Maui.Views;

public partial class Reward : ContentPage
{
    public Reward()
    {
        InitializeComponent();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // Clean up the MediaElement when leaving the page to free resources
        RewardPlayer.Handler?.DisconnectHandler();
    }
}