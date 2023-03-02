namespace EssentialUIKit.ViewModels
{
      public class ChartDataModel
        {
            public string Month { get; set; }

            public double Target { get; set; }

            public ChartDataModel(string xValue, double yValue)
            {
                Month = xValue;
                Target = yValue;
            }
        }
    
}