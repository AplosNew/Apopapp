using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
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
    public partial class SalesReturnMain : ContentPage
    {
        public SQLiteConnection conn;
        string Userid, BaseLink,SalesId,ReturnQty , SalesReturnid;
        public SalesReturnMain()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            PlantLbl.Text = Pname;
            callSalesId();
        }

        async void callSalesId()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetSalesNumber";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();

                salesreturnid.DataSource = data;
                salesreturnid.DisplayMemberPath = "Name";
                salesreturnid.Margin = new Thickness(8, 3, 0, -3);
                salesreturnid.SelectionChanged += ID_select;
                salesreturnid.HeightRequest = 40;
                salesreturnid.TextSize = 16;
                salesreturnid.ShowBorder = true;
                salesreturnid.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ID_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)salesreturnid.SelectedItem;
            var Id = selected.Value;
            SalesReturnid = selected.Name;
            CallBookQtyMsg(SalesReturnid);

        }

        async void CallBookQtyMsg(string salesid)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetCartonBookedQty?SalesId=" + salesid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    verifyoty.Text = x[0].BookedQty.ToString();
                    noofcarton.Text= x[0].CartonQty.ToString();
                   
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SalesReturnScan(SalesReturnid));
        }
    }
}