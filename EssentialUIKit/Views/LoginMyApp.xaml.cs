using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginMyApp : ContentPage
    {
        public SQLiteConnection conn;
        string PIN, UID;
        string baselink;
        public LoginMyApp()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<MyAppUserInfo>();

            var Aa = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            baselink = Aa.SingleOrDefault();

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var xy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            string ui = xy.SingleOrDefault();
            var yz = (from y in conn.Table<MyAppUserInfo>() select y.PIN).ToList();
            string pi = yz.SingleOrDefault();
            if(ui!=null && pi!=null)
            {
                UserIdEntry.Text = ui;
                PasswordEntry.Text = pi;
                UID = ui;
                PIN = pi;
            }

            UserIdEntry.TextChanged += Userid_change;
            PasswordEntry.TextChanged += PWd_change;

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
        void Userid_change(object sender, TextChangedEventArgs e)
        {
            var OldText = e.OldTextValue;
            var newText = e.NewTextValue;
            UID = newText;
        }

        void PWd_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            PIN = newText;
        }

        private async void button_click(object sender, EventArgs e)
        {
            if (UID != null && PIN != null)
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {
                    try
                    {
                        string url = baselink + "/api/attendance/GetLoginStatus?EmployeeId=" + UID + "&password=" + PIN;
                        string Status = "";

                        HttpClient client = new HttpClient();
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        var request = await client.GetStringAsync(url);
                        var response = JsonConvert.DeserializeObject<LoginModel>(request);
                        Status = response.Status;


                        if (Status.Equals("Success"))
                        {
                            MyAppUserInfo User = new MyAppUserInfo();
                            int x = 0;
                            var xy = (from y in conn.Table<MyAppUserInfo>() select y.Id).ToList();
                            if (xy.Count() == 0)
                            {
                                User.UserId = UID;
                                User.PIN = PIN;
                                x = conn.Insert(User);
                            }
                            else
                            {
                                var id = xy.SingleOrDefault();
                                User.UserId = UID;
                                User.PIN = PIN;
                                User.Id = id;
                                x = conn.Update(User);

                            }
                            if (x == 1)
                            {
                                await Navigation.PushAsync(new MyAppHomePage());
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                        });
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    });
                } 

            }
            else
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Alert", "You have to choose required fields", "OK");
                });
            }
        }
   }
}