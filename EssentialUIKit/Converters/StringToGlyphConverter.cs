using System;
using System.Globalization;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Converters
{
    
    [Preserve(AllMembers = true)]
    public class StringToGlyphConverter : IValueConverter
    {
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var text = value;
            switch ((string)text)
            {
                case "Text":
                    ((Label)parameter).IsVisible = false;
                    return text;
                case "Viewed":
                case "New":
                    Application.Current.Resources.TryGetValue("PrimaryColor", out var retVal);
                    ((Label)parameter).TextColor = (Color)retVal;
                    break;
                case "Received":
                case "Sent":
                    Application.Current.Resources.TryGetValue("Gray-600", out var colorVal);
                    ((Label)parameter).TextColor = (Color)colorVal;
                    break;
                case "Audio":
                case "Video":
                case "Contact":
                case "Photo":
                    ((Label)parameter).IsVisible = true;
                    break;
            }

            ((Label)parameter).Resources.TryGetValue((string)value, out text);
            return text;
        }

       
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}