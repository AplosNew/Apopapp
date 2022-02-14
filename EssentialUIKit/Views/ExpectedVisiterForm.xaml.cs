using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using Flurl.Http;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExpectedVisiterForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, sysadmin,Date, path= "/api/ItemScan/";
        string Remarks,UserInfo;
        List<ItemScanData> DataToSave = new List<ItemScanData>();

        public ExpectedVisiterForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            ExpectedTimeEntry.Time = DateTime.Now.TimeOfDay;

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            
            //var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            //string Pname = valuez.SingleOrDefault();

            //PlantLbl.Text = Pname;
            RemarksEntry.TextChanged += Remarks_Change;
        }

       
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        
        private void EstimatedDateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        //private void grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        //{
        //    var selected = GradePicker.SelectedItem;
        //    Grade = selected.ToString();
        //}

       
       
        void LoadData()
        {
            var scan = new ItemScanData();
            scan.AddedBy = Userid;
            scan.UpdatedBy = Userid;
            scan.WorkDate = Date;
            string Time= Date + " " +ExpectedTimeEntry.Time.ToString(@"hh\:mm");
            scan.Time = Time;
         //   scan.ShiftId = ShiftId;
          //  scan.LocMasterId = MovementMasterId;
           // scan.Grade = Grade;
            //scan.PurposeId = PurposeId;
            scan.Remarks = Remarks;
            DataToSave.Add(scan);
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