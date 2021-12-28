using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EssentialUIKit.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net.Http;
using Flurl.Http;
using Xamarin.Essentials;
using Plugin.Connectivity;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AuthPage : ContentPage
    {
        public SQLiteConnection conn;
        public AuthModel auth;
        string Auth, GroupId, BaseLink;

        public AuthPage()
        {
            InitializeComponent();
            try
            {
                var seconds = TimeSpan.FromSeconds(1);
                Device.StartTimer(seconds, () =>
                {
                    CheckConnection();
                    return false;
                });

                conn = DependencyService.Get<Isqlite>().GetConnection();
                conn.CreateTable<AuthModel>();
                conn.CreateTable<ButtonHiderCounter>();

                var x = (from a in conn.Table<AuthModel>() select a.BaseLink).ToList();
                string bl = x.SingleOrDefault();

                var y = (from b in conn.Table<AuthModel>() select b.AuthenticationToken).ToList();
                string at = y.SingleOrDefault();

                var z = (from c in conn.Table<AuthModel>() select c.GroupId).ToList();
                string gp = z.SingleOrDefault();

                if (bl != null && at != null && gp != null)
                {
                    BaseLinkEntry.Text = bl;
                    BaseLink = bl;
                    AuthenticationTokenEntry.Text = at;
                    Auth = at;
                    GroupIdEntry.Text = gp;
                    GroupId = gp;
                }
                BaseLinkEntry.TextChanged += bl_change;
                AuthenticationTokenEntry.TextChanged += atn_change;
                GroupIdEntry.TextChanged += gpid_change;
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
     
        void atn_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Auth = newText;
        }

        void bl_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            BaseLink = newText;
        }

        void gpid_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            GroupId = newText;
        }

        async void CallApi(string Url, String Baselink, string CompanyGpId, string AuthToken)
        {
            HttpClient client = new HttpClient();
            
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                HttpResponseMessage response = await client.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    AuthModel authval = new AuthModel();
                    AuthModel authvalx = new AuthModel();
                    authval.BaseLink = Baselink;
                    authval.AuthenticationToken = AuthToken;
                    authval.GroupId = CompanyGpId;
                    int x = 0;
                    var valx = (from y in conn.Table<AuthModel>() select y.Id).ToList();

                    if (valx.Count() == 0)
                    {
                        x = conn.Insert(authval);
                    }
                    else if(valx.Count()>0)
                    {
                        Int64 id = valx.SingleOrDefault();
                        authvalx.BaseLink = Baselink;
                        authvalx.AuthenticationToken = AuthToken;
                        authvalx.GroupId = CompanyGpId;
                        authvalx.Id = id;
                        x = conn.Update(authvalx);
                    }
                      if (x == 1)
                    {
                        string HiEmoji = new Emoji(0x1F917).ToString();
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Hello " + HiEmoji, "Authentication is Successful ...", "Ok");
                        });

                    }
                    await Navigation.PushAsync(new AppDeciderForm());

                }
               
                else 
                {
                    try
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");
                        });
                    }
                    catch(Exception)
                    {

                    }
                    
                }

            }
            catch (Exception)
            {
                try
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");

                    });
                }
                catch (Exception )
                {

                }
              
            }
        }

        private void SfButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {

                    if (GroupId != null && Auth != null && BaseLink != null)
                    {
                        string Url = BaseLink + "/api/Security/Get?authenticationToken=" + Auth + "&groupId=" + GroupId;
                        CallApi(Url, BaseLink, GroupId, Auth);
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Alert", "You have to choose required fields", "OK");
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
            catch(Exception)
            {

            }
        }
    }
}