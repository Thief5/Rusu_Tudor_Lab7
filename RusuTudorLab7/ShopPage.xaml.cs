using Plugin.LocalNotification;
using RusuTudorLab7.Models;

namespace RusuTudorLab7
{
    public partial class ShopPage : ContentPage
    {
        public ShopPage()
        {
            InitializeComponent();
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            await App.Database.SaveShopAsync(shop);
            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            if (shop.ID != 0)
            {
                await App.Database.DeleteShopAsync(shop);
                await Navigation.PopAsync();
            }
            else
            {
                await Navigation.PopAsync();
            }
        }

        async void OnShowMapButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            var address = shop.Adress;

            var locations = await Geocoding.GetLocationsAsync(address);
            var shopLocation = locations?.FirstOrDefault();

            if (shopLocation != null)
            {
                string mapUrl = $"http://maps.apple.com/?q={shopLocation.Latitude},{shopLocation.Longitude}";
                await Launcher.OpenAsync(mapUrl);

                var request = new NotificationRequest
                {
                    NotificationId = 1000,
                    Title = "Magazin găsit!",
                    Description = $"Am deschis harta pentru {shop.ShopName}.",
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now.AddSeconds(1)
                    }
                };
                await LocalNotificationCenter.Current.Show(request);
            }
            else
            {
                await DisplayAlert("Eroare", "Nu am putut găsi coordonatele pentru această adresă.", "OK");
            }
        }
    }
}