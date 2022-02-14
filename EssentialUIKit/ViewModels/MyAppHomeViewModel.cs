using System.Collections.ObjectModel;
using System.Linq;
using EssentialUIKit.Models;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    public class MyAppHomeViewModel : BaseViewModel
    {
        private string productDescription;

        private string productVersion;

        private string productIcon;
        
        private string cardsTopImage;
        public MyAppHomeViewModel()
        {
            this.productDescription =
                "My App, a platform by Aplos Global Ltd, is an interactive " +
                "application to manage employees's leave, expenses, task, Requisition, " +
                "purchase order, GRN and various other services.";
            this.productIcon = App.BaseImageUrl + "Icon.png";
            this.productVersion = "1.0";
            this.cardsTopImage = App.BaseImageUrl + "Mask.png";

            this.EmployeeDetails = new ObservableCollection<HomePageModel>
            {
                new HomePageModel
                {
                    EmployeeName = "Task Manager",
                    Image ="Task",
                },                
                new HomePageModel
                {
                    EmployeeName = "Leave System",
                    Image = "leavep",
                },
                new HomePageModel
                {
                    EmployeeName = "Attendance System",
                    Image = "attend",
                },
                new HomePageModel
                {
                    EmployeeName = "My Deduction",
                    Image = "deductn",
                },
                 new HomePageModel
                {
                    EmployeeName = "Attendance Status",
                    Image = "statuschk",
                },
                new HomePageModel
                {
                    EmployeeName = "Pay Slip",
                    Image = "payslip",
                }, 
                new HomePageModel
                {
                    EmployeeName = "Expected Visitor Entry",
                    Image = "payslip",
                }
            };

            this.ItemSelectedCommand = new Command(this.ItemSelected);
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

