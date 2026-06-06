using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BudgetCodeChange : ContentPage, IBarcodeInterface
    {
        string BaseLink, GpId, EmpCode, CId, Date, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType;
        string PrevDesgId, PrevLegalId, NewDesg, Posn, DepId, NewDep, PrevBudgetId, NewBudgetId, EmpId, EmpSysId;
        string SubDivisionId, SubSectionId, PosnId, DivisionId, SectionId, UnitId, DesgnSysId, DesgGpId, Remarks;
        string EmpGpId, LineId, ShiftId, shiftname;

        public SQLiteConnection conn;
        public BudgetCodeChange()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Lbl.Text = IDz.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpSysId = valuex.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            DateEntry.Date = DateTime.Now;

            Callshift();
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

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        async void Callshift()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetShift";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "Name";
                ShiftPicker.SelectionChanged += Shift_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
            shiftname = selected.Name;
        }

        private void Scanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (App.MainFunction != null)
                {
                    App.MainFunction.Invoke((IBarcodeInterface)this);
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
        public void ReadBarcodeFunc(string Param)
        {
            //LoadData(Param);
        }
    }
}