using EssentialUIKit.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
    public class ProductionBookingFormViewModel:BaseViewModel
    {
        public Command SubmitCommand { get; set; }
        public ProductionBookingFormViewModel()
        {
            
        }

        private INavigation navigation;
        public string Entity { get; set; }

        public string Process { get; set; }

        public string Shift { get; set; }

        public string ProductionDate { get; set; }

        // Second Part

        public string WorkCenter { get; set; }

        public string SalesOrder { get; set; }

        public string Mentor { get; set; }

        public string ResponsiblePerson { get; set; }

        public string CheckedBy { get; set; }

        public string Remarks { get; set; }

        public string Grade { get; set; }

        public Int64 ProducedQuantity { get; set; }

        public INavigation Navigation
        {
            get { return navigation; }
            set { navigation = value; }
        }
     }
}
