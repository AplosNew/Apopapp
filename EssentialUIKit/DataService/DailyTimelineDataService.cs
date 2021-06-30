using EssentialUIKit.ViewModels.Dashboard;
using System.Reflection;
using System.Runtime.Serialization.Json;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.DataService
{
   
    [Preserve(AllMembers = true)]
    public class DailyTimelineDataService
    {
        #region Fields

        private static DailyTimelineDataService instance;
        private DailyTimelineViewModel dailyTimelineViewModel;
        #endregion

       
        public DailyTimelineDataService()
        {
        }
       
       
        public static DailyTimelineDataService Instance => instance ?? (instance = new DailyTimelineDataService());
        public DailyTimelineViewModel DailyTimelineViewModel =>
            (this.dailyTimelineViewModel = PopulateData<DailyTimelineViewModel>("timeline.json"));
        
        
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
