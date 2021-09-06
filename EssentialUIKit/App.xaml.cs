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

            var count = (from y in conn.Table<ButtonHiderCounter>() select y.Id).ToList();
            Int64 CountVal = count.Count();
            var count1 = (from y in conn.Table<AuthModel>() select y.Id).ToList();
            Int64 CountVal1 = count1.Count();
            var count2 = (from y in conn.Table<UserInfo>() select y.Id).ToList();
            Int64 CountVal2 = count2.Count();
            var count3 = (from y in conn.Table<MyAppUserInfo>() select y.Id).ToList();
            Int64 CountVal3 = count3.Count();
            var count4 = (from y in conn.Table<EmpUtilityModel>() select y.Id).ToList();
            Int64 CountVal4 = count4.Count();
            var count5 = (from y in conn.Table<EmpUserInfo>() select y.Id).ToList();
            Int64 CountVal5 = count5.Count();
            var count6 = (from y in conn.Table<DailyAttendanceModel>() select y.Id).ToList();
            Int64 CountVal6 = count6.Count();
            var count7 = (from y in conn.Table<DailyAttndUserInfo>() select y.Id).ToList();
            Int64 CountVal7 = count7.Count();


            if (CountVal == 1 && CountVal1 == 1 && CountVal2 == 1 && CountVal3 != 1
                && CountVal5 != 1 && CountVal4 != 1 && CountVal6 != 1 && CountVal7 != 1)
            {
                MainPage = new NavigationPage(new HomePage("0"));
            }
            else if (CountVal1 == 1 && CountVal3 == 1 && CountVal2 != 1 && CountVal5 != 1
                && CountVal != 1 && CountVal4 != 1 && CountVal6 != 1 && CountVal7 != 1)
            {
                MainPage = new NavigationPage(new MyAppHomePage());
            }
            else if (CountVal1 == 1 && CountVal5 == 1 && CountVal4 == 1 && CountVal2 != 1
                && CountVal != 1 && CountVal3 != 1 && CountVal6 != 1 && CountVal7 != 1)
            {
                MainPage = new NavigationPage(new EmpUtilityHomePage());
            }
            else if (CountVal1 == 1 && CountVal6 == 1 && CountVal7 == 1 &&
                CountVal5 != 1 && CountVal4 != 1 && CountVal2 != 1
                && CountVal != 1 && CountVal3 != 1)
            {
                MainPage = new NavigationPage(new DailyAttendanceHomePage());
            }
            else
            {
                MainPage = new NavigationPage(new AppDeciderForm());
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