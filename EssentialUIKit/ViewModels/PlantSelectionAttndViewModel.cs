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
    public class PlantSelectionAttndViewModel : BaseViewModel
    {
        string CompanyId, BaseLink; 
        public SQLiteConnection conn;
        private ObservableCollection<MyClass> plant = new ObservableCollection<MyClass>();

        public ObservableCollection<MyClass> PlantInfo
        {
            get
            {
                return this.plant;
            }
            set
            {
                this.plant = value;
                this.NotifyPropertyChanged();
            }
        }

        public PlantSelectionAttndViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<DailyAttendanceModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            string url = BaseLink + "/api/Organization/GetPlantList?companyId=" + CompanyId;

            Function(url);
        }
        async void Function(string url)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data != null)
                {
                    this.PlantInfo = new ObservableCollection<MyClass>();
                    {

                        foreach (MyClass my in data)
                        {

                            this.PlantInfo.Add(new MyClass()
                            {
                                PlantId = my.PlantId,
                                PlantName = my.PlantName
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
