using EssentialUIKit.Models;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{

    [Preserve(AllMembers = true)]
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public class SubTaskDataTemplate : DataTemplateSelector
    {
        public SubTaskDataTemplate()
        {
            this.IncomingSubTaskTemplate = new DataTemplate(typeof(IncomingSubTaskTemplate));
            this.OutGoingSubTaskTemplate = new DataTemplate(typeof(OutGoingSubTaskTemplate));
        }

        public DataTemplate IncomingSubTaskTemplate { get; set; }
        public DataTemplate OutGoingSubTaskTemplate { get; set; }

         protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (((MyClass)item).IsReceived)
            {
                return this.IncomingSubTaskTemplate;
            }
            else
            {
                return this.OutGoingSubTaskTemplate;

            }
        }


    }
}
