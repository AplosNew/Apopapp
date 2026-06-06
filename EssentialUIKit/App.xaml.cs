using EssentialUIKit.Views;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using SQLite;
using EssentialUIKit.Models;
using System.Linq;
using System;
using Plugin.Connectivity;
using System.Threading.Tasks;

namespace EssentialUIKit
{
    public interface IBarcodeInterface {
        void ReadBarcodeFunc(string Param);
       
    }

    public delegate void CallScannerSDK(IBarcodeInterface scanform);

    [SQLite.Preserve(AllMembers = true)]
    [XamlCompilation(XamlCompilationOptions.Compile)]
   
    public partial class App
    {
        public SQLiteConnection conn;
        public static CallScannerSDK MainFunction;

        public App(CallScannerSDK SdkFunction=null)
        {
            MainFunction = SdkFunction;   
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NDAwMDU1QDMxMzgyZTMyMmUzMEdyWU5KZmt2VUFiNW9nOWZtbHA0czRYeitES1RKcU95c2xvckdqelpnTDQ9");
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<AuthModel>();
            conn.CreateTable<ButtonHiderCounter>();
            conn.CreateTable<UserInfo>();
            conn.CreateTable<MyAppUserInfo>();
            conn.CreateTable<EmpUserInfo>();
            conn.CreateTable<EmpUtilityModel>();
            conn.CreateTable<DailyAttendanceModel>();
            conn.CreateTable<DailyAttndUserInfo>();

            var x = (from a in conn.Table<AuthModel>() select a.BaseLink).ToList();
            string bl = x.SingleOrDefault();
            var z = (from c in conn.Table<AuthModel>() select c.GroupId).ToList();
            string gp = z.SingleOrDefault();
            var xy = (from e in conn.Table<MyAppUserInfo>() select e.UserId).ToList();
            string ui = xy.SingleOrDefault();
            var A = (from f in conn.Table<EmpUserInfo>() select f.UserId).ToList();
            string ui1 = A.SingleOrDefault();
            if (bl != null && gp != null)
            {
                if (ui != null || ui1 != null)
                {
                    MainPage = new NavigationPage(new AppDeciderForm());
                }
                else
                {
                    MainPage = new NavigationPage(new AuthPage());
                }
            }
            else
            {
                MainPage = new NavigationPage(new AuthPage());
            }
        }

        public void GetBarcodeData(string Barcode)
        {

        }
        #region Properties

        public static string BaseImageUrl { get; } = "https://cdn.syncfusion.com/essential-ui-kit-for-xamarin.forms/common/uikitimages/";

        #endregion
        

        protected override void OnStart()
        {
            AppCenter.Start("android=244229c1-ca22-44f3-8f0b-61b0f94ee966;",
                  typeof(Analytics), typeof(Crashes));

        }

        protected override void OnSleep()
        {
            // Handle when your app sleeps
        }
                
        protected override void OnResume()
        {
            // Handle when your app resumes
        }
        
    }
}