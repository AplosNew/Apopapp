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
    public partial class StatusCheckForm : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink, Type,FromDate,ToDate, BudgetId="";
        public StatusCheckForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<AttdnStatusModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            DateEntry.MaximumDate = DateTime.Now;
            DateEntry.MinimumDate = DateTime.Now.AddDays(-2);
            ToDateEntry.MinimumDate= DateTime.Now.AddDays(-2);
            ToDateEntry.MaximumDate= DateTime.Now;
            callfunction();
            FromDate = DateTime.Now.ToString("yyyy-MM-dd");
            ToDate = DateTime.Now.ToString("yyyy-MM-dd");

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            TypePicker.SelectionChanged += type_select;
        }
        private void type_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = TypePicker.SelectedItem;
            Type = selected.ToString();            
        }

        async void callfunction()
        {
            try
            {
                string urly = BaseLink + "/api/EmpUtility/GetSeniorCode?EmpId=" + EmpId;
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datay.Count() > 0)
                {
                    foreach (MyClass emp in datay)
                    {
                        BudgetId = emp.BudgetId;
                    }                   
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please assign a Budget Code !!", "OK");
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

       
        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            FromDate = e.OldDate.ToString("yyyy-MM-dd");
            FromDate = e.NewDate.ToString("yyyy-MM-dd");
        }
        private void ToDateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            ToDate = e.OldDate.ToString("yyyy-MM-dd");
            ToDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            try
            {

                if (FromDate != null && Type != null && BudgetId != "" && ToDate!=null)
                {
                    DateTime Frmdate = Convert.ToDateTime(FromDate);
                    DateTime Tdate = Convert.ToDateTime(ToDate);
                    int result = DateTime.Compare(Convert.ToDateTime(Frmdate), Convert.ToDateTime(Tdate));
                    if (result > 0)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "From Date cann't be greater than ToDate !!", "OK");
                        });
                    }
                    else
                    {

                        AttdnStatusModel at = new AttdnStatusModel();
                        int x = 0;
                        var xy = (from y in conn.Table<AttdnStatusModel>() select y.Id).ToList();
                        if (xy.Count() == 0)
                        {
                            at.Type = Type;
                            at.BudgetId = BudgetId;
                            at.FromDate = FromDate;
                            at.ToDate = ToDate;
                            x = conn.Insert(at);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            at.BudgetId = BudgetId;
                            at.Type = Type;
                            at.FromDate = FromDate;
                            at.ToDate = ToDate;
                            at.Id = id;
                            x = conn.Update(at);

                        }
                        if (x == 1)
                        {
                            await Navigation.PushAsync(new StatusSummaryForm());
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Something Wrong has happened !!", "OK");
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
            catch(Exception ex) 
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


    }
}