using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PhysicalVerifyForm : ContentPage
    {
        string Remarks=" ", Date, BaseLink, ShiftId, PlantId, EmpId,Plant, OT;
        string DepId, SectionId, SubId;
        public SQLiteConnection conn;
        public PhysicalVerifyForm()
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault(); 
            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Plant = valuez.SingleOrDefault();
            var valuea= (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = valuea.SingleOrDefault();

            Lbl.Text = Plant;
            Callshift();
            CallDep();
            CallSection();
            CallSubSection();
            RemarksEntry.TextChanged += Reason_Text;            
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            OTEntry.TextChanged += OT_Text;
        }

        void OT_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            OT = newText;
        }
     
        async void CallDep()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetDepartment";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                DepPicker.DataSource = data;
                DepPicker.DisplayMemberPath = "Text";
                DepPicker.Margin = new Thickness(8, 3, 0, -3);
                DepPicker.SelectionChanged += Dep_select;
                DepPicker.HeightRequest = 40;
                DepPicker.TextSize = 16;
                DepPicker.ShowBorder = true;
                DepPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Dep_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)DepPicker.SelectedItem;
            var Id = selected.Value;
            DepId = Id;
        }

        async void CallSection()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetSection";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                SecnPicker.DataSource = data;
                SecnPicker.DisplayMemberPath = "Text";
                SecnPicker.Margin = new Thickness(8, 3, 0, -3);
                SecnPicker.SelectionChanged += Secn_select;
                SecnPicker.HeightRequest = 40;
                SecnPicker.TextSize = 16;
                SecnPicker.ShowBorder = true;
                SecnPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Secn_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)SecnPicker.SelectedItem;
            var Id = selected.Value;
            SectionId = Id;
        }

        async void CallSubSection()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetSubSection";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                SubSecnPicker.DataSource = data;
                SubSecnPicker.DisplayMemberPath = "Text";
                SubSecnPicker.Margin = new Thickness(8, 3, 0, -3);
                SubSecnPicker.SelectionChanged += SubSecn_select;
                SubSecnPicker.HeightRequest = 40;
                SubSecnPicker.TextSize = 16;
                SubSecnPicker.ShowBorder = true;
                SubSecnPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void SubSecn_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)SubSecnPicker.SelectedItem;
            var Id = selected.Value;
            SubId = Id;
        }

        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        async void Callshift()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetShiftTimings?PlantId=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "Text";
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
            var selected = (MyClass)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;                    
        }

        void Reason_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;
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

        
        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && ShiftId !=null && OT !=null)
                {
                    await Navigation.PushAsync(new OTAddingForm(Date,Remarks, DepId, SectionId, SubId,OT));

                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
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