using System;
using System.Collections.Generic;
using System.Text;
using EssentialUIKit.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using SQLite;
using Flurl.Http;
using System.Linq;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
    public class SaudaBookingDetailViewmodel : INotifyPropertyChanged
    {
        private ObservableCollection<GetFarmModel> saudaDetails = null;
        public SQLiteConnection conn;
        string BaseLink;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<GetFarmModel> SaudaDetails
        {
            get { return saudaDetails; }
            set
            {
                if (saudaDetails != value)
                {
                    saudaDetails = value;
                    OnPropertyChanged();
                }
            }
        }
         public SaudaBookingDetailViewmodel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            Function();
        }

        public async void Function()
        {
            var Idz = (from y in conn.Table<FarmingCropPIdModel>() select y.cropPlanningId).ToList();
            string CPId = Idz.SingleOrDefault();

            var Id = (from y in conn.Table<FarmingCropPIdModel>() select y.sodaBookingId).ToList();
            string sodaId = Id.SingleOrDefault();

            string url = BaseLink+"/api/BookingSauda/" + "GetChildData?cropPlanningId=" + CPId + "&sodaBookingId=" + sodaId;
            try { 
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<GetFarmModel>>();
                if (data != null)
                {
                    this.SaudaDetails = new ObservableCollection<GetFarmModel>();
                    {
                        foreach (GetFarmModel farm in data)
                        {
                            this.SaudaDetails.Add(new GetFarmModel()
                            {
                                CPCId = farm.CPCId,
                                BalanceBook = "Balance Book: " + farm.BalanceBook,
                                BalancePurchase = "Balance Purchase: " + farm.BalancePurchase,
                                Crop = "Crop: " + farm.Crop,
                                CropType = "Crop Type: " + farm.CropType,
                                TargetRate = "Target Rate: " + farm.TargetRate,
                                Trate = farm.TargetRate,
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

        protected void OnPropertyChanged([CallerMemberName] string saudaDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(saudaDetails));
        }

    }
}
