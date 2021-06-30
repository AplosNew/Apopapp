using EssentialUIKit.Models.Shopping;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Helpers
{
    
    [Preserve(AllMembers = true)]
    public class TransactionTemplateSelector : DataTemplateSelector
    {
        public DataTemplate CardTemplate { get; set; }

        public DataTemplate CommonTemplate { get; set; }       
              
        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            var payment = item as Payment;

            if (payment != null && payment.CardNumber != null)
            {
                return this.CardTemplate;
            }
            else
            {
                return this.CommonTemplate;
            }
        }

    }
}