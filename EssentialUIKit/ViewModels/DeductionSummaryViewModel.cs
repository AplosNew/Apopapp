using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    public class DeductionSummaryViewModel : BaseViewModel
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink, Service;
        private ObservableCollection<EmployeeServices> deducn = new ObservableCollection<EmployeeServices>();

        public ObservableCollection<EmployeeServices> DeductionInfo
        {
            get
            {
                return this.deducn;
            }
            set
            {
                this.deducn = value;
                this.NotifyPropertyChanged();
            }
        }
        public DeductionSummaryViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valx.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var IDx = (from y in conn.Table<DeductionService>() select y.Service).ToList();
            Service = IDx.SingleOrDefault();

            string url = BaseLink+ "/api/EmployeeData/GetUpdateDeduction?EmpId=" + EmpId + "&&Service=" + Service;
            Function(url);
        }
        async void Function(string url)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeServices>>();
                if (data != null)
                {
                    this.DeductionInfo = new ObservableCollection<EmployeeServices>();
                    {

                        foreach (EmployeeServices my in data)
                        {
                            this.DeductionInfo.Add(new EmployeeServices()
                            {
                                AddedBy = "By: " + my.AddedBy,
                                AddedDate = my.AddedDate.Split(' ')[0],
                                Quantity = "Qty: " + my.Quantity,
                                Amount = "Amt: " + my.Amount,
                                Service = my.Service,
                                Particulars = "Particulars: " + my.Particulars,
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
    }
}

