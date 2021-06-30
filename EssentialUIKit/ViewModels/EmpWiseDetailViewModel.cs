using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using EssentialUIKit.Models;
using Xamarin.Essentials;
using System.Windows.Input;
using EssentialUIKit.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Flurl.Http;
using SQLite;
using System.Linq;

namespace EssentialUIKit.ViewModels
{
  public class EmpWiseDetailViewModel: INotifyPropertyChanged
    {
        private ObservableCollection<EmpWiseProd> empwiseDetails = null;
        public SQLiteConnection conn;
        string BaseLink;

        public event PropertyChangedEventHandler PropertyChanged;
        public ObservableCollection<EmpWiseProd> EmpWiseDetails
        {
            get { return empwiseDetails; }
            set
            {
                if (empwiseDetails != value)
                {
                    empwiseDetails = value;
                    OnPropertyChanged();
                }
            }
        }
        public EmpWiseDetailViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            Function();
        }


        public async void Function()
        {
            DateTime obj = DateTime.Today;
            string day = obj.Day.ToString("00");
            string month = obj.Month.ToString("00");
            string year = obj.Year.ToString();
            string sourceDateText = year.ToString() + "-" + month.ToString() + "-" + day.ToString();

            var Idx = (from y in conn.Table<EntityModel>() select y.entityid).ToList();
            string EntityId = Idx.SingleOrDefault();

            var Idy = (from y in conn.Table<EntityModel>() select y.ProcessId).ToList();
            string ProId = Idy.SingleOrDefault();

            var Idz = (from y in conn.Table<EntityModel>() select y.ShiftId).ToList();
            string Shftid = Idz.SingleOrDefault();
         
            var Id = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterId).ToList();
            string Wkid = Id.SingleOrDefault();

            string url = BaseLink + "/api/DailyProductions/GetListAPIforProduction?ProdnDate=" + sourceDateText + "&EntityId=" + EntityId + "&ProcessId=" + ProId + "&ShiftId=" + Shftid+"&WkId="+Wkid;
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmpWiseProd>>();
                if (data != null)
                {
                    this.EmpWiseDetails = new ObservableCollection<EmpWiseProd>();
                    {

                        foreach (EmpWiseProd prod in data)
                        {

                            this.EmpWiseDetails.Add(new EmpWiseProd()
                            {
                                ProductionDate = prod.ProductionDate,
                                Operation = "OP-  " + prod.Operation,
                                WorkCenterMasterId = prod.WorkCenterMasterId,
                                Process = prod.Process,
                                ProductionShift = prod.ProductionShift,
                                Id = prod.Id,
                                ProductionOrderId = prod.ProductionOrderId,
                                POId = "POId- " + prod.ProductionOrderId,
                                OperationVariationId = prod.OperationVariationId,
                                SalesOrderMasterID = prod.SalesOrderMasterID,
                                Quantity = "Qty-  " + prod.Quantity.Split('.')[0],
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
        protected void OnPropertyChanged([CallerMemberName] string empwiseDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(empwiseDetails));
        }
    }
}

 
