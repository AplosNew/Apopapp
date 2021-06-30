using EssentialUIKit.ViewModels.Dashboard;
using System.Reflection;
using System.Runtime.Serialization.Json;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.DataService
{
    
    [Preserve(AllMembers = true)]
    public class CompanyHistoryDataService
    {
        #region fields

        private static CompanyHistoryDataService instance;

        private CompanyHistoryViewModel companyHistoryViewModel;

        #endregion

       
        public static CompanyHistoryDataService Instance => instance ?? (instance = new CompanyHistoryDataService());
        public CompanyHistoryViewModel CompanyHistoryViewModel =>
            this.companyHistoryViewModel ??
            (this.companyHistoryViewModel = PopulateData<CompanyHistoryViewModel>("timeline.json"));


        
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
