using EssentialUIKit.Models;
using EssentialUIKit.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
    public class InspectionFormViewModel : BaseViewModel
    {

        public InspectionFormViewModel()
        {

        }

        private INavigation navigation;
       
        public INavigation Navigation
        {
            get { return navigation; }
            set { navigation = value; }
        }

        
    }

}



