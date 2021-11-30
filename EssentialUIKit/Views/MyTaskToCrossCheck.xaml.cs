using EssentialUIKit.Models;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyTaskToCrossCheck : ContentPage
    {
        public SQLiteConnection conn;
        public MyTaskToCrossCheck()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<PageDeciderDataModel>();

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

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            try
            {
                var x = (((TappedEventArgs)e).Parameter) as Article;
                var y = x.Name;
                PageDeciderDataModel pg = new PageDeciderDataModel();
                int z = 0;
                var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Id).ToList();

                switch (y)
                {
                    case "Actionable":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Actionable Active";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Actionable Active";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Navigation.PushAsync(new ToCrossCheckDetails());
                        break;

                    case "Non-Actionable":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Non-Actionable Active";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Non-Actionable Active";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Navigation.PushAsync(new ToCrossCheckDetails());
                        break;

                    case "Unread":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Unread Active";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Unread Active";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Navigation.PushAsync(new ToCrossCheckDetails());
                        break;

                }
            }catch(Exception)
            {
                
            }
             

        }


    }
}