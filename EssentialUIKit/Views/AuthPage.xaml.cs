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
using Newtonsoft.Json;
using System.Net;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AuthPage : ContentPage
    {
        public SQLiteConnection conn;
        public AuthModel auth;
        string PIN, UID;
        private string Pwd2, UID2;
        string CompanyId, CompanyName;
        string Auth, GroupId, BaseLink;
        public string Company;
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
                // My App
                conn.CreateTable<MyAppUserInfo>();
                conn.CreateTable<UserInfo>();
                conn.CreateTable<AplosUser>();
                // Aplos
                conn.CreateTable<EmpUtilityModel>();
                conn.CreateTable<EmpUserInfo>();

                var x = (from a in conn.Table<AuthModel>() select a.BaseLink).ToList();
                string bl = x.SingleOrDefault();

                var y = (from b in conn.Table<AuthModel>() select b.AuthenticationToken).ToList();
                string at = y.SingleOrDefault();

                var z = (from c in conn.Table<AuthModel>() select c.GroupId).ToList();
                string gp = z.SingleOrDefault();

                var cn = (from d in conn.Table<AuthModel>() select d.CompanySameSave).ToList();
                string cp = cn.SingleOrDefault();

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

                #region myapp
                var xy = (from e in conn.Table<MyAppUserInfo>() select e.UserId).ToList();
                string ui = xy.SingleOrDefault();
                var valuex = (from f in conn.Table<UserInfo>() select f.UserId).ToList();
                string Uid = valuex.SingleOrDefault();
                var yz = (from f in conn.Table<MyAppUserInfo>() select f.PIN).ToList();
                string pi = yz.SingleOrDefault();
                if (ui != null && pi != null)
                {
                    UserIdEntry.Text = ui;
                    PasswordEntry.Text = pi;
                    UID = ui;
                    PIN = pi;
                }

                UserIdEntry.TextChanged += Userid_change;
                PasswordEntry.TextChanged += PWd_change;
                #endregion myapp

                #region Aplos
                var A = (from f in conn.Table<EmpUserInfo>() select f.UserId).ToList();
                string ui1 = A.SingleOrDefault();

                var C = (from j in conn.Table<EmpUserInfo>() select j.Password).ToList();
                string pd = C.SingleOrDefault();
                if (ui1 != null && pd != null)
                {
                    UserIdEntry2.Text = ui1;
                    PasswordEntry2.Text = pd;
                    UID2 = ui1;
                    Pwd2 = pd;
                }
                UserIdEntry2.TextChanged += Userid_change2;
                PasswordEntry2.TextChanged += PWd_change2;
                #endregion Aplos
            }
            catch (Exception)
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
        #region myapp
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
        #endregion myapp
        #region Aplos
        void Userid_change2(object sender, TextChangedEventArgs e)
        {
            var OldText = e.OldTextValue;
            var newText = e.NewTextValue;
            UID2 = newText;
        }

        void PWd_change2(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Pwd2 = newText;
        }
        async void CallCompanyApi(string GpId, string baselink)
        {
            try
            {
                /* var Aa = (from j in conn.Table<AuthModel>() select j.BaseLink).ToList();
                 baselink = Aa.SingleOrDefault();

                 var Cc = (from j in conn.Table<AuthModel>() select j.GroupId).ToList();
                 GpId = Cc.SingleOrDefault();*/


                string urlx = baselink + "/organizations/company/getcbobycompanygroup?companyGroupId=" + GpId;
                var data1 = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data1[0].Value;
                var y = data1[0].Text;
                CompanyId = x;
                CompanyName = y;

                var valx = (from yx in conn.Table<EmpUtilityModel>() select yx.Id).ToList();

                EmpUtilityModel data = new EmpUtilityModel();
                ButtonHiderCounter data2 = new ButtonHiderCounter();

                data.CompanyName = CompanyName;
                data2.CompanyName = CompanyName;
                data.CompanyId = CompanyId;
                data2.CompanyId = CompanyId;
                if (valx.Count() == 0)
                {
                    conn.Insert(data);
                    conn.Insert(data2);
                }
                else if (valx.Count() > 0)
                {
                    Int64 id = valx.SingleOrDefault();
                    data.CompanyName = CompanyName;
                    data2.CompanyName = CompanyName;
                    data.CompanyId = CompanyId;
                    data2.CompanyId = CompanyId;
                    data.Id = id;
                    data2.Id = id;
                    conn.Update(data);
                    conn.Update(data2);
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
                First.IsEnabled = true;
            }

        }
        #endregion Aplos
        async void CallApi(string Url, String Baselink, string CompanyGpId, string AuthToken, string companyname)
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
                    authval.CompanySameSave = companyname;
                    int x = 0;
                    var valx = (from y in conn.Table<AuthModel>() select y.Id).ToList();

                    if (valx.Count() == 0)
                    {
                        x = conn.Insert(authval);
                    }
                    else if (valx.Count() > 0)
                    {
                        Int64 id = valx.SingleOrDefault();
                        authvalx.BaseLink = Baselink;
                        authvalx.AuthenticationToken = AuthToken;
                        authvalx.GroupId = CompanyGpId;
                        authvalx.CompanySameSave = companyname;
                        authvalx.Id = id;
                        x = conn.Update(authvalx);
                    }

                }

                else
                {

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
                catch (Exception)
                {


                }

            }
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            First.IsEnabled = false;
            try
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {

                    if (GroupId != null && Auth != null && BaseLink != null)
                    {

                        string Url = BaseLink + "/api/Security/Get?authenticationToken=" + Auth + "&groupId=" + GroupId;
                        CallApi(Url, BaseLink, GroupId, Auth, Company);
                        CallCompanyApi(GroupId, BaseLink);
                        #region myapplogin
                        if (UID != null && PIN != null)
                        {
                            try
                            {
                                string url = BaseLink + "/api/attendance/GetLoginStatus?EmployeeId=" + UID + "&password=" + PIN;
                                string Status = "";

                                HttpClient client = new HttpClient();
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                                var request = await client.GetStringAsync(url);
                                var response = JsonConvert.DeserializeObject<LoginModel>(request);
                                Status = response.Status;


                                if (Status.Equals("Success"))
                                {
                                    MyAppUserInfo User = new MyAppUserInfo();
                                    //UserInfo User2 = new UserInfo();
                                    int x = 0;
                                    var xy = (from y in conn.Table<MyAppUserInfo>() select y.Id).ToList();
                                    if (xy.Count() == 0)
                                    {
                                        User.UserId = UID;
                                       // User2.UserId = UID;
                                        User.PIN = PIN;
                                        x = conn.Insert(User);
                                        //x = conn.Insert(User2);
                                        First.IsEnabled = true;
                                    }
                                    else
                                    {
                                        var id = xy.SingleOrDefault();
                                        User.UserId = UID;
                                        //User2.UserId = UID;
                                        User.PIN = PIN;
                                        User.Id = id;
                                        x = conn.Update(User);
                                        //x = conn.Update(User2);

                                        First.IsEnabled = true;
                                    }

                                    if (x == 1)
                                    {
                                        if (UID2 == null && Pwd2 == null)
                                        {
                                            string HiEmoji = new Emoji(0x1F917).ToString();
                                            Device.BeginInvokeOnMainThread(async () =>
                                            {
                                                await DisplayAlert("Hello " + HiEmoji, "Authentication is Successful ...", "Ok");
                                                await Navigation.PushAsync(new PlantSelectionPage());
                                            });
                                            First.IsEnabled = true;
                                        }

                                    }

                                }
                                else
                                {
                                    Device.BeginInvokeOnMainThread(async () =>
                                    {
                                        await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");
                                    });
                                    First.IsEnabled = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", ex.Message, "OK");
                                });
                                First.IsEnabled = true;
                            }
                        }

                        if (UID2 != null && Pwd2 != null)
                        {
                            callAploss();
                            First.IsEnabled = true;
                        }

                        #endregion myapplogin


                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Alert", "You have to choose required fields", "OK");
                        });
                        First.IsEnabled = true;
                    }


                }

                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    });
                    First.IsEnabled = true;
                }
            }
            catch (Exception)
            {
                First.IsEnabled = true;
            }
        }

        async void callAploss()
        {
            #region Aplos
            try
            {

                var Dd = (from y in conn.Table<EmpUtilityModel>() select y.CompanyName).ToList();
                string CmpName = Dd.SingleOrDefault();

                var Ee = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
                string CmpID = Ee.SingleOrDefault();

                var split = BaseLink.Split('/');
                string Groupname = split[3];

                string url = BaseLink + "/api/Security/GetLogin?timezoneoffset=&&userId=" + WebUtility.UrlEncode(UID2) + "&&password=" + WebUtility.UrlEncode(Pwd2) + "&&remember=null&&authenticationToken=" + Auth + "&&groupId=" + GroupId + "&&groupName=" + Groupname + "&&companyId=" + CmpID +
                "&&companyName=" + CmpName + "&&appId=1";


                string Status = "", IsSysadmin;
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                var request = await client.GetStringAsync(url);
                var response = JsonConvert.DeserializeObject<LoginModel>(request);
                Status = response.Status;
                IsSysadmin = response.IsSysAdmin;

                if (Status.Equals("Success"))
                {
                    #region operationsave
                    UserInfo User1 = new UserInfo();
                    int z = 0;
                    var xyz = (from y in conn.Table<UserInfo>() select y.Id).ToList();
                    if (xyz.Count() == 0)
                    {
                        User1.UserId = UID2;
                        User1.Password = UID2;
                        User1.IsSysAdmin = IsSysadmin;
                        z = conn.Insert(User1);
                    }
                    else
                    {
                        var id = xyz.SingleOrDefault();
                        User1.UserId = UID2;
                        User1.Password = Pwd2;
                        User1.IsSysAdmin = IsSysadmin;
                        User1.Id = id;
                        z = conn.Update(User1);
                    }
                    #endregion operationsave

                    EmpUserInfo User = new EmpUserInfo();
                    int x = 0;
                    var xy = (from y in conn.Table<EmpUserInfo>() select y.Id).ToList();
                    if (xy.Count() == 0)
                    {
                        CallAplosUser(UID2);
                        User.UserId = UID2;
                        User.Password = Pwd2;
                        User.IsSysAdmin = IsSysadmin;
                        x = conn.Insert(User);
                        First.IsEnabled = true;
                    }
                    else
                    {
                        CallAplosUser(UID2);
                        var id = xy.SingleOrDefault();
                        User.UserId = UID2;
                        User.Password = Pwd2;
                        User.IsSysAdmin = IsSysadmin;
                        User.Id = id;
                        x = conn.Update(User);
                        First.IsEnabled = true;
                    }

                    if (x == 1)
                    {
                        
                        string HiEmoji = new Emoji(0x1F917).ToString();
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Hello " + HiEmoji, "Authentication is Successful ...", "Ok");
                            await Navigation.PushAsync(new PlantSelectionPage());
                        });
                        First.IsEnabled = true;
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Alert", "Invalid Credentials Added", "Ok");
                    });
                    First.IsEnabled = true;
                }

            }
            catch (Exception)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Invalid Credentials Added", "OK");
                });
                First.IsEnabled = true;
            }

            #endregion Aplos
        }

        async void CallAplosUser(string UserId)
        {
            string url = BaseLink + "/api/DetentionAPI/GetEmployeeUserId?UserId=" + UserId;
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        AplosUser User = new AplosUser();
                        int z = 0;
                        var xy = (from y in conn.Table<AplosUser>() select y.Id).ToList();
                        if (xy.Count() == 0)
                        {
                            User.AplosId = UID2;
                            User.EmpSystemId = x[i].Value;
                            User.EmpCode = x[i].Name;
                            z = conn.Insert(User);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            User.AplosId = UID2;
                            User.EmpSystemId = x[i].Value;
                            User.EmpCode = x[i].Name;
                            User.Id = id;
                            z = conn.Update(User);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        protected override bool OnBackButtonPressed()
        {
            /*Device.BeginInvokeOnMainThread(async () =>
            {
                var res = await this.DisplayAlert("Do you really want to exit the application?", "", "Yes", "No").ConfigureAwait(false);

                if (res) System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
            });*/
            System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
            return false;
        }

    }

}