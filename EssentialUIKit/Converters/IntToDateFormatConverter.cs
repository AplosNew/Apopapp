using System;
using System.Globalization;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Converters
{
    
    [Preserve(AllMembers = true)]
    public class IntToDateFormatConverter : IValueConverter
    {
       
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((int)value)
            {
                case 0:
                case 1:
                    {
                        return "dd-MMM";
                    }
                case 2:
                case 3:
                case 4:
                    {
                        return "MMM";
                    }

            }

            return "MMM";
        }

        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return true;
        }

    }
}
