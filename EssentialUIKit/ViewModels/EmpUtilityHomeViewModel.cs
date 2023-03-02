using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
    public class EmpUtilityHomeViewModel : BaseViewModel
    {
        private string productDescription;

        private string productVersion;

        private string productIcon, EmpId;
        public SQLiteConnection conn;

        private string cardsTopImage;
        private string BaseLink;

        public EmpUtilityHomeViewModel()
        {
            this.productDescription =
                "HRMS, a platform by Aplos Global Ltd, is an interactive " +
                "application to manage employees's Physical Verification,Shift & Attendance, " +
                "Budget Code Change and various other services.";
            this.productIcon = App.BaseImageUrl + "Icon.png";
            this.productVersion = "1.0";
            this.cardsTopImage = App.BaseImageUrl + "Mask.png";

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var xy = (from m in conn.Table<AuthModel>() select m.BaseLink).ToList();
            BaseLink = xy.SingleOrDefault();
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            //callvisible();
        }
        public string CardsTopImage
        {
            get
            {
                return this.cardsTopImage;
            }

            set
            {
                this.cardsTopImage = value;
                this.NotifyPropertyChanged();
            }
        }

        public string ProductDescription
        {
            get
            {
                return this.productDescription;
            }

            set
            {
                this.productDescription = value;
                this.NotifyPropertyChanged();
            }
        }

        public string ProductIcon
        {
            get
            {
                return this.productIcon;
            }

            set
            {
                this.productIcon = value;
                this.NotifyPropertyChanged();
            }
        }

        public string ProductVersion
        {
            get
            {
                return this.productVersion;
            }

            set
            {
                this.productVersion = value;
                this.NotifyPropertyChanged();
            }
        }

        public ObservableCollection<HomePageModel> EmployeeDetails { get; set; }

        public Command ItemSelectedCommand { get; set; }

        private void ItemSelected(object selectedItem)
        {

        }

    }
}
