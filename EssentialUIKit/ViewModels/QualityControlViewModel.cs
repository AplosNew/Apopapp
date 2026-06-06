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
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{

    public  class QualityControlViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Default2> Employees = null;

        public SQLiteConnection conn;
        string BaseLink, EmpId;


        public QualityControlViewModel()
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
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";

                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data != null)
                {
                    this.AttndDetails = new ObservableCollection<Default2>();
                    {
                        foreach (Default2 emp in data)
                        {
                            this.AttndDetails.Add(new Default2()
                            {
                                Name = emp.Name,
                                Value = emp.Value
                            });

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

        public ObservableCollection<Default2> AttndDetails
        {
            get { return Employees; }
            set
            {
                if (Employees != value)
                {
                    Employees = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string Employees = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Employees));
        }

    }
}
