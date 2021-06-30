using System;
using System.Globalization;
using Syncfusion.XForms.BadgeView;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Converters
{
    
    [Preserve(AllMembers = true)]
    public class StringToBadgeIconConverter : IValueConverter
    {
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value == "Available" ? BadgeIcon.Dot : BadgeIcon.None;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}