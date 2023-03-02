using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;

namespace EssentialUIKit.ViewModels
{
    public class SalesViewModel
    {

        public ObservableCollection<ChartDataModel> Data { get; set; }

        public SalesViewModel()
        {
            Data = new ObservableCollection<ChartDataModel>()
            {
                new ChartDataModel("Jan", 50),
                new ChartDataModel("Feb", 70),
                new ChartDataModel("Mar", 65),
                new ChartDataModel("Apr", 57),
                new ChartDataModel("May", 48),
            };
        }

    }
}
