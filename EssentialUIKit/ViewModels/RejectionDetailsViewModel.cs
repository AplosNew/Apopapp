using EssentialUIKit.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Flurl.Http;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using Xamarin.Forms;
using SQLite;
using System.Linq;

namespace EssentialUIKit.ViewModels
{
    public class RejectionDetailsViewModel : INotifyPropertyChanged
    {
        public SQLiteConnection conn;
        string BaseLink;
        private ObservableCollection<QMSRejection> rejDetails = null;
        public ObservableCollection<QMSRejection> RejDetails
        {
            get { return rejDetails; }
            set
            {
                if (rejDetails != value)
                {
                    rejDetails = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;


        public RejectionDetailsViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<LocationModel>();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            Function();

        }
        public async void Function()
        {
            try
            {
                DateTime obj = DateTime.Today;
                string day = obj.Day.ToString("00");
                string month = obj.Month.ToString("00");
                string year = obj.Year.ToString();
                string sourceDateText = day.ToString() + "-" + month.ToString() + "-" + year.ToString();

                var Idx = (from y in conn.Table<LocationModel>() select y.locationid).ToList();
                string LocId = Idx.SingleOrDefault();

                string url = BaseLink + "/api/QMSRejection/GetList?Date=" + sourceDateText + "&LocationId=" + LocId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<QMSRejection>>();

                if (data != null)
                {

                    this.RejDetails = new ObservableCollection<QMSRejection>();
                    {
                        foreach (QMSRejection qms in data)
                        {
                            this.RejDetails.Add(new QMSRejection()
                            {
                                Process = qms.Process,
                                ProductionReferenceId = qms.ProductionReferenceId,
                                Shift = qms.Shift,
                                Id = qms.Id,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Card.png"

                            });
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string rejDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(rejDetails));
        }
    }
}


