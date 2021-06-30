using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using EssentialUIKit.Models;
using System.Collections.ObjectModel;

namespace EssentialUIKit.ViewModels
{
    public class RejectionEntryFormViewModel:BaseViewModel
    {

        public RejectionEntryFormViewModel()
        {

        }
        public ObservableCollection<QMSRejection> rejections{ get; set; }

    }
}
