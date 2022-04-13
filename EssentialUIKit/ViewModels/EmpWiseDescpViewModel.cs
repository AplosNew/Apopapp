using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
   public class EmpWiseDescpViewModel:INotifyPropertyChanged
    {
        private ObservableCollection<EmpDescpModel> empDescp = null;

       // List<EmpDescpModel> DataToDelete = new List<EmpDescpModel>();

        public SQLiteConnection conn;
        string BaseLink;
        public ObservableCollection<EmpDescpModel> EmpDescp
        {
            get { return empDescp; }
            set
            {
                if (empDescp != value)
                {
                    empDescp = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string empDescp = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(empDescp));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        //public Command MyCommand
        //{
        //    get
        //    {
        //        return new Command(p =>
        //        {

        //            var vm = (EmpDescpModel)p;
        //            var x = vm.Id;

        //            var prod = new EmpDescpModel();
        //            prod.Id = x;
        //            DataToDelete.Add(prod);

        //            postfunction();

        //        });
        //    }

        //}


        //public void postfunction()
        //{
        //    Device.BeginInvokeOnMainThread(async () =>
        //    {
        //        string action = await Application.Current.MainPage.DisplayActionSheet("What do u want to do ?", "CANCEL", "DELETE");
        //        if (action == "DELETE")
        //        {
        //            try
        //            {
        //                string urlx = BaseLink + "/api/DailyProductions/Delete";
        //                var client = new HttpClient();
        //                client.BaseAddress = new Uri(urlx);
        //                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
        //                StringContent content = new StringContent(JsonConvert.SerializeObject(DataToDelete), Encoding.UTF8, "application/json");
        //                HttpResponseMessage response = await client.PostAsync(urlx, content);
        //                checkfuncn(response);
        //            }
        //            catch (Exception ex)
        //            {
        //                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
        //            }

        //        }

        //        else
        //        {
        //            return;
        //        }
        //    });

        //}

        //async void checkfuncn(HttpResponseMessage response)
        //{
        //    if (response.IsSuccessStatusCode)
        //    {
        //        await Application.Current.MainPage.Navigation.PushAsync(new EmpWiseProdDetail());
        //    }
        //    else
        //    {
        //        await Application.Current.MainPage.DisplayAlert("Alert", "Something Wrong has happened", "Ok");
        //    }
        //}

        public EmpWiseDescpViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            function();

        }
        async void function()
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
            string Shiftid = Idz.SingleOrDefault();

            var Idzx = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterId).ToList();
            string wkid = Idzx.SingleOrDefault();

            var Idyx = (from y in conn.Table<DailyPoId>() select y.PrId).ToList();
            string prodid = Idyx.SingleOrDefault();

            var Idyz = (from y in conn.Table<DailyPoId>() select y.OperationId).ToList();
            string opid = Idyz.SingleOrDefault();

            string url = BaseLink + "/api/EmpWiseProductions/GetDetailProductionList?ProdnDate=" + sourceDateText + "&EntityId=" + EntityId + "&ProcessId=" + ProId + "&ShiftId=" + Shiftid + "&WkId=" + wkid + "&PoId=" + prodid+"&OPId="+opid;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmpDescpModel>>();
                if (data != null)
                {
                    this.EmpDescp = new ObservableCollection<EmpDescpModel>();
                    {
                        foreach (EmpDescpModel prod in data)
                        {
                            this.EmpDescp.Add(new EmpDescpModel()
                            {
                                Operation = "OP:- " + prod.Operation,
                                Employee = "Emp:- " + prod.Employee,
                                Time = "Time:- " + prod.Time,
                                Buyer = "Buyer:- " + prod.Buyer,
                                Qty = "Qty:- " + prod.Qty.Split('.')[0],
                                POId = "POId:-" + prod.POId,
                                BuyerReferenceNo= "BuyerRefNo:-"+prod.BuyerReferenceNo,
                                Id = prod.Id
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
