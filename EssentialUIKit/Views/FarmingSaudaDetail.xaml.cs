using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugin.Connectivity;
using SQLite;
using EssentialUIKit.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FarmingSaudaDetail : ContentPage
    {
        public FarmingSaudaDetail()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
        }
        private void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                var x = (GetFarmModel)e.ItemData;
                var CropPlanChildId = x.CPCId;
                var Targetrate = x.Trate;
                double bb = Convert.ToDouble(x.BalanceBook.Split(' ')[2]);
                double bp = Convert.ToDouble(x.BalancePurchase.Split(' ')[2]);


                Device.BeginInvokeOnMainThread(async () =>
                {
                    string action = await DisplayActionSheet("What do u want to do ?", "CANCEL", "ADD");
                    if (action == "ADD")
                    {
                        await Navigation.PushAsync(new FarmingSauda2ndForm(CropPlanChildId, Targetrate, bb, bp));
                    }

                    else
                    {
                        return;
                    }
                });
            }
            catch(Exception)
            {

            }
        }

        private void CheckConnection()
        {
            if (!CrossConnectivity.Current.IsConnected)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });

            }
            else
                return;
        }

        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HomePage("1"));
        }
               
    }
}