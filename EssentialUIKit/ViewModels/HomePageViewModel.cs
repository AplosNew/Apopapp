using System.Collections.ObjectModel;
using Xamarin.Forms;
using EssentialUIKit.Models;
using SQLite;
using System.Linq;

namespace EssentialUIKit.ViewModels
{
    public class HomePageViewModel : BaseViewModel
    {
        private INavigation navigation; 
        public SQLiteConnection conn;

        private string productDescription,Company,BaseLink;

        private string productVersion;

        private string productIcon;

        private string cardsTopImage;

        public HomePageViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            /*var valx = (from yx in conn.Table<ButtonHiderCounter>() select yx.CompanyName).ToList();
            Company = valx.SingleOrDefault();*/
            var xy = (from m in conn.Table<AuthModel>() select m.BaseLink).ToList();
            BaseLink= xy.SingleOrDefault();

            this.productDescription =
                "Operations, a platform by Aplos Global Ltd, is an interactive " +
                "application to manage Form, Scans, " +
                " and various other services.";
            this.productIcon = App.BaseImageUrl + "Icon.png";
            this.productVersion = "1.0";
            this.cardsTopImage = App.BaseImageUrl + "Mask.png";

                this.EmployeeDetails = new ObservableCollection<HomePageModel>
            {
                new HomePageModel
                {
                    EmployeeName = "Production Form",
                    Image =BaseLink+ "/POPResources/AppIcons/productionicon.jfif",

                },
              
                new HomePageModel
                {
                     EmployeeName = "Order Control Status",
                     Image = BaseLink+ "/POPResources/AppIcons/order.png"
                },
                new HomePageModel
                {
                     EmployeeName = "EmpWise Production",
                     Image= BaseLink+ "/POPResources/AppIcons/empwiseprod.png"
                },
                 new HomePageModel
                {
                    EmployeeName = "Packet Scan",
                    Image= "barcode.png"
                },
                  
                 new HomePageModel
                {
                    EmployeeName = "Waste Entry",
                    Image= "waste"
                }


            };

            

        }

        public INavigation Navigation
        {
            get { return navigation; }
            set { navigation = value; }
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


    }
}



