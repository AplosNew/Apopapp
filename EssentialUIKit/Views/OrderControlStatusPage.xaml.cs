using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OrderControlStatusPage : ContentPage
    {
        public SQLiteConnection conn;
        string ControlId, ControlType, Form = "",Date="",BaseLink;
        List<OrderData> DataToSave = new List<OrderData>();
        List<OrderRemarks> DataToSavex = new List<OrderRemarks>();
        public OrderControlStatusPage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<UserInfo>();
            
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            CallControlType();
        }             

        async void CallControlType()
        {
            try
            {
                string Url = BaseLink + "/api/OrderControlType/GetControlType";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<OrderControlStatus>>();
                ControlTypePicker.DataSource = data;
                ControlTypePicker.DisplayMemberPath = "ControlType";
                ControlTypePicker.SelectionChanged += ControlType_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void ControlType_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (OrderControlStatus)ControlTypePicker.SelectedItem;
            var Val = selected.Id;
            ControlId = Val;
            var valx = selected.ControlType;
            ControlType = valx;
            CallForm();
        }

        async void CallForm()
        {
            try
            {
                string Url = BaseLink + "/api/OrderControlType/GetForm?ControlType=" + ControlType;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<OrderControlStatus>>();

                foreach (OrderControlStatus ord in data)
                {
                    Form = ord.Form;
                }

                if (ControlId != null)
                {

                    var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserName = Info.SingleOrDefault();

                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    if (Ip != null)
                    {
                        Ip.ToString();
                    }

                    var ord = new OrderData();
                    ord.AddedBy = UserName;
                    ord.AddedDate = Date + DateTime.Now.ToShortTimeString();
                    ord.AddedFromIP = Ip.ToString();
                    ord.ControlTypeId = ControlId;

                    var ordr = new OrderRemarks();
                    ordr.AddedBy = UserName;
                    ordr.AddedDate = Date + DateTime.Now.ToShortTimeString();
                    ordr.AddedFromIP = Ip.ToString();


                    DataToSave.Add(ord);
                    DataToSavex.Add(ordr);
                    if (Form.Contains("SO Level"))
                    {
                        await Navigation.PushAsync(new SoLevelForm(DataToSave, ControlType, DataToSavex));
                    }
                    else
                    {
                        await Navigation.PushAsync(new PRLevelForm(DataToSave, ControlType, DataToSavex));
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

    }
}