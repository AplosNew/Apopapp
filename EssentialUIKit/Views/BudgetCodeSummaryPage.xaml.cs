using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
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
    public partial class BudgetCodeSummaryPage : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink,Name,Dep,Desgn,BCode;
        public BudgetCodeSummaryPage(string Ecode)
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
            EmPCodeEntry.Text = Ecode;
            string urlx = BaseLink+ "/api/EmpUtility/GetEmpInfo?Code=" + Ecode;
            calldata(urlx);

        }
        async void calldata(string urlx)
        {
            try
            {
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax != null)
                {
                    foreach (MyClass emp in datax)
                    {
                        Desgn = emp.Designation;
                        Dep = emp.Department;
                        Name = emp.Name;
                        BCode = emp.BudgetCode;
                    }
                    if (Desgn != null)
                    {
                        DesgPicker.Text = Desgn;
                    }
                    if (Dep != null)
                    {
                        DepPicker.Text = Dep;
                    }
                    if (Name != null)
                    {
                        NameEntry.Text = Name;
                    }
                    if (BCode != null)
                    {
                        BudgetEntry.Text = BCode;
                    }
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
        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmpUtilityHomePage());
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