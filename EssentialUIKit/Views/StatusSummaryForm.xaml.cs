using EssentialUIKit.Models;
using Plugin.Connectivity;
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
    public partial class StatusSummaryForm : ContentPage
    {
        public StatusSummaryForm()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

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

        private async void OnTapped(object sender, EventArgs e)
        {
            try
            {
                var x = (((TappedEventArgs)e).Parameter) as MyClass;
                string EmpCode = x.Ecode;
                string EmpId = x.EmpId;
                string Name = x.EmployeeName;
                string Shift = x.Shift;
                string ShiftId = x.ShiftId;
                string Status = x.Status;
                string Category = x.Category;
                string Intime = x.In;
                string OutTime = x.Out;
                string Date = x.Date;

           //    await Navigation.PushAsync(new ManualAttndUpdate(EmpCode, EmpId, Name, Status, Category, Intime, OutTime, Shift, ShiftId, Date));
            }
            catch(Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "Ok");
            }
        }

    }
}