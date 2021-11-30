using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    public partial class LoginMainPage : ContentPage
    {
        public SQLiteConnection conn;
        string Pwd, UID;
        string CompanyId, CompanyName, baselink, GpId;        

        public LoginMainPage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<ButtonHiderCounter>();
            conn.CreateTable<UserInfo>();

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var A = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            string ui = A.SingleOrDefault();

            var C = (from y in conn.Table<UserInfo>() select y.Password).ToList();
            string pd= C.SingleOrDefault();
            if(ui!=null && pd!=null)
            {
                UserIdEntry.Text = ui;
                PasswordEntry.Text = pd;
                UID = ui;
                Pwd = pd;
            }
           
              CallCompanyApi();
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
            Pwd = newText;
        }

        async void CallCompanyApi()
        {
            try
            {
                var Aa = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
                baselink = Aa.SingleOrDefault();

                var Cc = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
                GpId = Cc.SingleOrDefault();


                string urlx = baselink + "/organizations/company/getcbobycompanygroup?companyGroupId=" + GpId;
                var data = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CompanyPicker.DataSource = data;
                CompanyPicker.DisplayMemberPath = "Text";
                CompanyPicker.SelectionChanged += PickerSelect;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        protected void PickerSelect(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            try {
                var item = (MyClass)CompanyPicker.SelectedItem;
                var x = item.Value;
                var y = item.Text;
                CompanyId = x;
                CompanyName = y;

                var valx = (from yx in conn.Table<ButtonHiderCounter>() select yx.Id).ToList();

                ButtonHiderCounter data = new ButtonHiderCounter();

                data.CompanyName = CompanyName;
                data.CompanyId = CompanyId;
                if (valx.Count() == 0)
                {
                    conn.Insert(data);
                }
                else if (valx.Count() > 0)
                {
                    Int64 id = valx.SingleOrDefault();
                    data.CompanyName = CompanyName;
                    data.CompanyId = CompanyId;
                    data.Id = id;
                    conn.Update(data);
                }
            }
            catch(Exception)
            {

            }
            
        }

        private async void button_click(object sender, EventArgs e)
        {
            if (UID != null && Pwd != null && CompanyId!=null)
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {
                    try {
                        var Bb = (from y in conn.Table<AuthModel>() select y.AuthenticationToken).ToList();
                        string AToken = Bb.SingleOrDefault();

                        var Dd = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyName).ToList();
                        string CmpName = Dd.SingleOrDefault();

                        var Ee = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyId).ToList();
                        string CmpID = Ee.SingleOrDefault();

                        var split = baselink.Split('/');
                        string Groupname = split[3];

                        string url = baselink + "/api/Security/GetLogin?timezoneoffset=&&userId=" + WebUtility.UrlEncode(UID) + "&&password=" + WebUtility.UrlEncode(Pwd) + "&&remember=null&&authenticationToken=" + AToken + "&&groupId=" + GpId + "&&groupName=" + Groupname + "&&companyId=" + CmpID +
                        "&&companyName=" + CmpName + "&&appId=1";


                        string Status = "", IsSysadmin;

                        HttpClient client = new HttpClient();
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        var request = await client.GetStringAsync(url);
                        var response = JsonConvert.DeserializeObject<LoginModel>(request);
                        Status = response.Status;
                        IsSysadmin = response.IsSysAdmin;


                        try
                        {
                            if (Status.Equals("Success"))
                            {
                                UserInfo User = new UserInfo();
                                int x = 0;
                                var xy = (from y in conn.Table<UserInfo>() select y.Id).ToList();
                                if (xy.Count() == 0)
                                {
                                    User.UserId = UID;
                                    User.Password = Pwd;
                                    User.IsSysAdmin = IsSysadmin;
                                    x = conn.Insert(User);
                                }
                                else
                                {
                                    var id = xy.SingleOrDefault();
                                    User.UserId = UID;
                                    User.Password = Pwd;
                                    User.IsSysAdmin = IsSysadmin;
                                    User.Id = id;
                                    x = conn.Update(User);
                                }

                                if (x == 1)
                                {
                                    await Navigation.PushAsync(new HomePage("0"));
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

                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");
                            });
                            throw ex;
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