using System.Reflection;
using System.Runtime.Serialization.Json;
using EssentialUIKit.ViewModels;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.DataService
{
    [Preserve(AllMembers = true)]
    public class CategoryDataService
    {

        private static CategoryDataService instance;

        private MyTaskHomeViewModel categoryPageViewModel;


        private CategoryDataService()
        {
        }
       
        public static CategoryDataService Instance => instance ?? (instance = new CategoryDataService());

        public MyTaskHomeViewModel CategoryPageViewModel =>
            this.categoryPageViewModel ??
            (this.categoryPageViewModel = PopulateData<MyTaskHomeViewModel>("ecommerce.json"));


        private static T PopulateData<T>(string fileName)
        {
            var file = "EssentialUIKit.Data." + fileName;

            var assembly = typeof(App).GetTypeInfo().Assembly;

            T obj;

            using (var stream = assembly.GetManifestResourceStream(file))
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                obj = (T)serializer.ReadObject(stream);
            }

            return obj;
        }

    }
}
