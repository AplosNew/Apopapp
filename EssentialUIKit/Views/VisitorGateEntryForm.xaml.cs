using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using System.Net.Http.Headers;
using System.Net;
using Flurl.Http;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VisitorGateEntryForm : ContentPage
    {
        public SQLiteConnection conn;
        decimal breakcounter = 1;
        string BaseLink, Userid, Remarks, Purpose, VehicleNo, _Id, CardNo = "";
        string NoOfPerson = "0", MobileNo = "0", Location;
        List<VisitorModel> DataToSave = new List<VisitorModel>();

        public VisitorGateEntryForm(string cat, string ty, string tmeet, string purp, string name, string _id, string desg, string dep)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            Purpose = purp; _Id = _id;

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            DepPicker.Text = dep;
            DesgPicker.Text = desg;
            EmpPicker.Text = tmeet;
            VisitorCatEntry.Text = cat;
            PurpEntry.Text = Purpose;
            VisitorNameEntry.Text = name;
            VisitortypeEntry.Text = ty;

            PurpEntry.TextChanged += Purp_Change;
            RemarksEntry.TextChanged += Remarks_Change;
            CardNoEntry.TextChanged += CardNo_Change;
            PersonNoEntry.TextChanged += PersonNo_Change;
            MobileNoEntry.TextChanged += MobileNo_Change;
            VisitorLocEntry.TextChanged += Loc_Change;
            VehicleNoEntry.TextChanged += VehicleNo_Change;
            
        }

        #region Text Fields
        void Purp_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Purpose = newText;
        }
        void Loc_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Location = newText;
        }
        void MobileNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            MobileNo = newText;
        }

        void PersonNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            NoOfPerson = newText;
        }
        void CardNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            CardNo = newText;
        }
        void VehicleNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            VehicleNo = newText;
        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        #endregion

        void ValidateMobileNo(string MobileNo)
        {
            breakcounter = 0;
            string Count = MobileNo.Length.ToString();
            if (Count != "10")
            {
                string HiEmoji = new Emoji(0x1F917).ToString();
                breakcounter = 1;
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Hello " + HiEmoji, "Please Enter 10 digit Valid Mobile Number ... ", "OK");
                });
            }
        }

        void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            if (Ip != null)
            {
                Ip.ToString();
            }
            var emp = new VisitorModel();
            emp.AddedFromIP = Ip.ToString();
            emp.AddedBy = Userid;
            emp.Id = _Id;
            emp.Purpose = Purpose;
            emp.Remarks = Remarks;
            emp.CardNo = CardNo;
            emp.VehicleNo = VehicleNo;
            emp.NoOfPerson = NoOfPerson;
            emp.MobileNo = MobileNo;
            emp.VisitorLocation = Location;
            emp.param = "In";
            DataToSave.Add(emp);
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (CardNo != "" && Location != null && MobileNo != "0" && NoOfPerson != "0" && Purpose != null)
                    {
                        ValidateMobileNo(MobileNo);
                        if (breakcounter == 0)
                        {
                            LoadData();
                            string url = BaseLink + "/api/VisitorService/SaveInOutTime";

                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId.ToString() == "true")
                            {
                                DataToSave.Clear();

                                string HiEmoji = new Emoji(0x1F917).ToString();
                                Device.BeginInvokeOnMainThread(async () =>
                                {
                                    await DisplayAlert("Hello " + HiEmoji, "Saved Successfully ...", "Ok");
                                });
                                await Navigation.PushAsync(new GateInOutSelectionPage());
                            }
                            else
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", MasterId.ToString(), "OK");
                                });
                            }
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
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

    }
}