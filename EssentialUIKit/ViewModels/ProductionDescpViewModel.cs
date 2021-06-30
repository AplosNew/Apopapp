using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using EssentialUIKit.Models;
using EssentialUIKit.Models.History;
using EssentialUIKit.Views;
using Flurl.Http;
using Newtonsoft.Json;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
   
    public class ProductionDescpViewModel:INotifyPropertyChanged
    {
        private ObservableCollection<ProductionDescrp> prodDescp = null;

        List<ProductionSummary> DataToDelete = new List<ProductionSummary>();

        public SQLiteConnection conn;
        string BaseLink;
        public ObservableCollection<ProductionDescrp> ProdDescp
        {
            get { return prodDescp; }
            set
            {
                if (prodDescp != value)
                {
                    prodDescp = value;
                    OnPropertyChanged();
                }
            }
        }
        
        protected void OnPropertyChanged([CallerMemberName] string prodDescp = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prodDescp));
        }
       
        public event PropertyChangedEventHandler PropertyChanged;

        public Command MyCommand
        {
            get
            {
                return new Command(p =>
                {

                    var vm = (ProductionDescrp)p;
                    var x = vm.Id;
                                     
                    var prod = new ProductionSummary();
                    prod.Id = x;
                    DataToDelete.Add(prod);

                    postfunction();               

                });
            }
             
        }
        
        
        public void postfunction()
        {
            try
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    string action = await Application.Current.MainPage.DisplayActionSheet("What do u want to do ?", "CANCEL", "DELETE");
                    if (action == "DELETE")
                    {                       
                            string urlx = BaseLink + "/api/ProductionSummary/Delete";
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(urlx);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToDelete), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(urlx, content);
                            checkfuncn(response);                    
           
                    }
                    else
                    {
                        return;
                    }
                });
            }
            catch (Exception ex)
            {
               Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

         async void checkfuncn(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                await Application.Current.MainPage.Navigation.PushAsync(new ProductionDetailsForm());
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Alert","Something Wrong has happened", "Ok");
            }
        }

        public ProductionDescpViewModel()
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

            var Idzx = (from y in conn.Table<Wkcentermodel>() select y.WkCenterId).ToList();
            string wkid = Idzx.SingleOrDefault();

            var Idyx = (from y in conn.Table<Wkcentermodel>() select y.ProductionOrderId).ToList();
            string prodid = Idyx.SingleOrDefault();

            try
            {
                string url = BaseLink + "/api/ProductionSummary/GetDetailProductionList?ProdnDate=" + sourceDateText + "&EntityId=" + EntityId + "&ProcessId=" + ProId + "&ShiftId=" + Shiftid + "&WkCenterId=" + wkid + "&ProductionOrderId=" + prodid;


                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ProductionDescrp>>();
                if (data != null)
                {
                    this.ProdDescp = new ObservableCollection<ProductionDescrp>();
                    {
                        foreach (ProductionDescrp prod in data)
                        {

                            this.ProdDescp.Add(new ProductionDescrp()
                            {
                                AddedBy = "AddedBy:- " + prod.AddedBy,
                                Time = "Time:- " + prod.Time,
                                Buyer = "Buyer:- " + prod.Buyer,
                                Quantity = "Qty:- " + prod.Quantity.Split('.')[0],
                                SalesOrderId = "SOId:-" + prod.SalesOrderId,
                                ProductionOrderId = "POId:-" + prod.ProductionOrderId,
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