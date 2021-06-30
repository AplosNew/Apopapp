using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Converters
{
    
    [Preserve(AllMembers = true)]
    public class StringToColorConverter : IValueConverter
    {
       
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter == null)
            {
                return Color.Default;
            }

            if (value == null)
            {
                return Color.Default;
            }

            switch (parameter.ToString())
            {
                case "0":
                    {
                        if ((string)value == "Dispatched")
                        {
                            Application.Current.Resources.TryGetValue("Blue", out var retBlue);
                            return retBlue;
                        }
                        else if ((string)value == "Cancelled")
                        {
                            Application.Current.Resources.TryGetValue("Red", out var retRed);
                            return retRed;
                        }
                        else
                        {
                            Application.Current.Resources.TryGetValue("Green", out var retGreen);
                            return retGreen;
                        }
                    }

                default:
                    return Color.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
