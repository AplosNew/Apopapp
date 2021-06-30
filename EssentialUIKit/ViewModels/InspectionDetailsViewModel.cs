using EssentialUIKit.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Flurl.Http;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using SQLite;
using Xamarin.Forms;
using System.Linq;

namespace EssentialUIKit.ViewModels
{
    public class InspectionDetailsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<QMSInspection> inspDetails = null;
        public SQLiteConnection conn;
        string BaseLink;

        public ObservableCollection<QMSInspection> InspDetails
        {
            get { return inspDetails; }
            set
            {
                if (inspDetails != value)
                {
                    inspDetails = value;
                    OnPropertyChanged();
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;


        public InspectionDetailsViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<LocationModel>();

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

            var Idx = (from y in conn.Table<LocationModel>() select y.locationid).ToList();
            string LocId = Idx.SingleOrDefault();

            string url = BaseLink+ "/api/QMSInspection/GetList?Date=" + sourceDateText + "&LocationId=" + LocId;
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<QMSInspection>>();
            if (data != null)
            {
                this.InspDetails = new ObservableCollection<QMSInspection>();
                {
                    foreach (QMSInspection qms in data)
                    {
                        this.InspDetails.Add(new QMSInspection()
                        {
                            Process = qms.Process,
                            ProductionReferenceId = qms.ProductionReferenceId,
                            Shift = qms.Shift,
                            Id = qms.Id,
                            BackgroundGradientStart = "#d54381",
                            BackgroundGradientEnd = "#7644ad",
                            CardTypeIcon = "Visa.png"

                        });
                    }
                }
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string inspDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(inspDetails));
        }

    }
}