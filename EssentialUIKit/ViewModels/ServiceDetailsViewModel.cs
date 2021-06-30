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
   public class ServiceDetailsViewModel :INotifyPropertyChanged
    {
        private ObservableCollection<EmployeeData> empDetails = null;
       
        public SQLiteConnection conn;
        string BaseLink,UserName;
        public ServiceDetailsViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserName = valuex.SingleOrDefault();

            Function();
        }

        public async void Function()
        {           
            string url = BaseLink + "/api/EmployeeData/GetList?AddedBy="+UserName;
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeData>>();
                if (data != null)
                {
                    this.EmpDetails = new ObservableCollection<EmployeeData>();
                    {
                        foreach (EmployeeData emp in data)
                        {

                            this.EmpDetails.Add(new EmployeeData()
                            {
                                Id = emp.Id,
                                Category = emp.Category,
                                EmployeeCode = emp.EmployeeCode,
                                Date = emp.Date.Split(' ')[0],
                                Service = emp.Service,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }
         

        public ObservableCollection<EmployeeData> EmpDetails
        {
            get { return empDetails; }
            set
            {
                if (empDetails != value)
                {
                    empDetails = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string empDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(empDetails));
        }
    }
}
