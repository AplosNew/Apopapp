using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Models
{
    public class HomePageModel:INotifyPropertyChanged
    {
        #region Fields

        private string employeeName;

        private string image;

        #endregion

        #region EventHandler

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Properties

        public string EmployeeName
        {
            get
            {
                return this.employeeName;
            }

            set
            {
                this.employeeName = value;
                this.OnPropertyChanged(nameof(EmployeeName));
            }
        }
       public string Image
        {
            get
            {
                return this.image;
            }

            set
            {
                this.image = value;
                this.OnPropertyChanged(nameof(Image));
            }
        }

        

        #endregion

        #region Methods


        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion




    }
}



