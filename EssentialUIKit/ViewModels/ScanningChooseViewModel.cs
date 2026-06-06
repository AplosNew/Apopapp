using System;
using System.Collections.ObjectModel;
using EssentialUIKit.Models.History;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    [Preserve(AllMembers = true)]
    public class ScanningChooseViewModel
    {
        public ScanningChooseViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "Packing",
                },
                new Transactions
                {
                     CustomerName = "Booking",
                },
                new Transactions
                {
                     CustomerName = "Sales Return",
                },
                new Transactions
                {
                     CustomerName = "Scan Raw Data",
                }
            };

            this.ItemSelectedCommand = new Command(this.ItemSelected);
        }
      
        public ObservableCollection<Transactions> TransactionDetails { get; set; }

        public Command ItemSelectedCommand { get; set; }

       
        private void ItemSelected(object selectedItem)
        {
            // Do something
        }

    }
}