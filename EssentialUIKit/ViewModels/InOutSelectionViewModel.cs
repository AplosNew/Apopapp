using System;
using System.Collections.ObjectModel;
using EssentialUIKit.Models.History;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    [Preserve(AllMembers = true)]
    public class InOutSelectionViewModel
    {
        public InOutSelectionViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "In Verification",
                },
                new Transactions
                {
                     CustomerName = "Out Verification",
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

    public class LeaveSelectionModeViewModel
    {
        public LeaveSelectionModeViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "Apply Leave",
                },
                new Transactions
                {
                     CustomerName = "Approve Leave",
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

    public class ExpectedVisitorSelectionViewModel
    {
        public ExpectedVisitorSelectionViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "Visitor Entry",
                },
                new Transactions
                {
                     CustomerName = "Visitor's List",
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

    public class GateInOutSelectionViewModel
    {
        public GateInOutSelectionViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "In Verification",
                },
                new Transactions
                {
                     CustomerName = "Out Verification",
                }
            };

            this.ItemSelectedCommand = new Command(this.ItemSelected);
        }

        public ObservableCollection<Transactions> TransactionDetails { get; set; }

        public Command ItemSelectedCommand { get; set; }


        private void ItemSelected(object selectedItem)
        {
           
        }

    }

    public class TransportInOutSelectionViewModel
    {
        public TransportInOutSelectionViewModel()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "Bus In Verification",
                },
                new Transactions
                {
                     CustomerName = "Bus Out Verification",
                }
            };

            this.ItemSelectedCommand = new Command(this.ItemSelected);
        }

        public ObservableCollection<Transactions> TransactionDetails { get; set; }

        public Command ItemSelectedCommand { get; set; }


        private void ItemSelected(object selectedItem)
        {

        }

    }

    public class VehicleSelectionModeForms
    {
        public VehicleSelectionModeForms()
        {
            var randomNum = new Random(0123456789);
            this.TransactionDetails = new ObservableCollection<Transactions>()
            {
                new Transactions
                {
                     CustomerName = "Vehicle Requisition",
                },
                new Transactions
                {
                     CustomerName = "Vehicle Approve",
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