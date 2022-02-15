using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{  
    public class ExpectedVisitorViewmodel : INotifyPropertyChanged
    {
        private ObservableCollection<ExpectedVisitorModel> visitdet = null;

        public SQLiteConnection conn;
        string BaseLink, EmpId;
        public ExpectedVisitorViewmodel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            Function();
        }

        public async void Function()
        {
            try
            {
                string url = BaseLink + "/api/VisitorService/GetTodayMineList?EmpId=" + EmpId;

                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ExpectedVisitorModel>>();
                if (data != null)
                {
                    this.VisitorDetails = new ObservableCollection<ExpectedVisitorModel>();
                    {
                        foreach (ExpectedVisitorModel emp in data)
                        {

                            if (emp.VisitorCategory != null && emp.VisitorName != null
                                && emp.VisitorType!=null && emp.ExpectedTime!=null
                                )
                            {
                                this.VisitorDetails.Add(new ExpectedVisitorModel()
                                {
                                    VisitorType = "Type : " + emp.VisitorType,
                                    VisitorName = "Person : " + emp.VisitorName,
                                    ExpectedTime = "Expected Time : " + emp.ExpectedTime,
                                    VisitorCategory = "Category : " + emp.VisitorCategory,
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }                      
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
                });
            }

        }
        public ObservableCollection<ExpectedVisitorModel> VisitorDetails
        {
            get { return visitdet; }
            set
            {
                if (visitdet != value)
                {
                    visitdet = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string visitdet = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(visitdet));
        }

    }

}
