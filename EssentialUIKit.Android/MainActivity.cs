using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Views;
using System;
using Honeywell.AIDC.CrossPlatform;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using XamarinScanner;
using System.Net;
using HtmlAgilityPack;
using Org.Jsoup;
using System.Threading;

namespace EssentialUIKit.Droid
{
    [Activity(Label = "Essential UI Kit", Icon = "@mipmap/newicon", Theme = "@style/MainTheme", MainLauncher = false, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]

    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        const int RequestLocationId = 0;
        const int RequestCamera = 101;
        public static IBarcodeInterface scanvar;
        private BarcodeReader mSelectedReader { get; set; }
        private bool mSoftOneShotScanStarted = false;
        public App LocalApplication;

        readonly string[] LocationPermissions =
        {
            Manifest.Permission.AccessCoarseLocation,
            Manifest.Permission.AccessFineLocation
        };

        readonly string[] CameraPermissions =
        {
            Manifest.Permission.Camera,
        };
        private void GetUpdate()
        {
            try
            {
                StartActivity(new Intent(Intent.ActionView, Android.Net.Uri.Parse("market://details?id=" + PackageName)));
            }
            catch (ActivityNotFoundException)
            {
                StartActivity(new Intent(Intent.ActionView, Android.Net.Uri.Parse("https://play.google.com/store/apps/details?id=" + PackageName)));
            }
        }
        private void CheckUpdate(Action doIfUpToDate)
        {
            int result = NeedUpdate();
            if (result == -1)
            {
                AlertDialog.Builder alert = new AlertDialog.Builder(this);
                alert.SetTitle("New Update");
                alert.SetMessage("You must download the newest version of apop.  Would you like to now?");
                alert.SetCancelable(false);
                alert.SetPositiveButton("Yes", new EventHandler<DialogClickEventArgs>((object sender, DialogClickEventArgs e) => GetUpdate()));
                alert.SetNegativeButton("No", delegate { });
                alert.Show();
            }
            else
            {
                doIfUpToDate.Invoke();
            }
        }


        public void findversion(ref int result)
        {
            try
            {
                var curVersion = PackageManager.GetPackageInfo(PackageName, 0).VersionName;

                // var newVersion = Jsoup.Connect("https://play.google.com/store/apps/details?id=" + PackageName + "&hl=en")
                //.Timeout(30000)
                //.UserAgent("Mozilla/5.0 (Windows; U; WindowsNT 5.1; en-US; rv1.8.1.6) Gecko/20070725 Firefox/2.0.0.6")
                //.Referrer("http://www.google.com")
                //.Get()
                //.Select("div.hAyfc:nth-child(4) > span:nth-child(2) > div:nth-child(1) > span:nth-child(1)")
                //.First()
                //.OwnText();

               var newVersion = Jsoup.Connect("https://play.google.com/store/apps/details?id=" + PackageName + "&hl=en")
               .Timeout(30000)
               .UserAgent("Mozilla/5.0 (Windows; U; WindowsNT 5.1; en-US; rv1.8.1.6) Gecko/20070725 Firefox/2.0.0.6")
               .Referrer("http://www.google.com")
               .Get()
               .Select(".hAyfc .htlgb")
               .First()
               .OwnText();


                var xx = newVersion;
                if (xx != null)
                {
                    result = Convert.ToInt32(String.Compare(curVersion, newVersion));
                }
                else
                {
                    result = 0;
                }

            }
            catch (Exception ex)
            {
                result= 0;
            }


        }
        private int NeedUpdate()
        {

            int result = 0;
            Thread thread = new Thread(() => findversion(ref result));
            thread.Start();          
            return result;
        }
          

        public async void StartSecondActivity(IBarcodeInterface scanform)
        {
            try
            {
                scanvar = scanform;
                if (mSelectedReader != null && mSelectedReader.IsReaderOpened)
                {
                    BarcodeReader.Result result = await mSelectedReader.SoftwareTriggerAsync(true);
                    if (result.Code == BarcodeReader.Result.Codes.SUCCESS)
                    {
                        mSoftOneShotScanStarted = true;
                    }
                    else
                    {

                    }
                }
            }
            catch(Exception)
            {

            }
        }

        public void CloseBarcodeScanner()
        {
            try
            {
                if (mSelectedReader != null)
                {
                    mSelectedReader.BarcodeDataReady -= MBarcodeReader_BarcodeDataReady;
                }

                ScannerCode.CloseBarcodeScanner(mSelectedReader, mSoftOneShotScanStarted);
            }
            catch(Exception)
            {

            }
        }

        private async void MBarcodeReader_BarcodeDataReady(object sender, BarcodeDataArgs e)
        {
            try
            {
                this.RunOnUiThread(() =>
                {//Changed Invoke UI Thread
                if (!string.IsNullOrEmpty(e.Data))
                        UpdateDetailItemWithScannedValue(e.Data);
                });

                if (mSoftOneShotScanStarted)
                {
                    // Turn off the software trigger.
                    await mSelectedReader.SoftwareTriggerAsync(false);
                    mSoftOneShotScanStarted = false;
                }
            }
            catch(Exception)
            {

            }

        }

        private static void UpdateDetailItemWithScannedValue(string contents)
        {
            try
            {
                string barcodeData = contents;
                scanvar.ReadBarcodeFunc(barcodeData);
            }
            catch(Exception)
            {

            }
        }

        public void OpenBarcodeReader()
        {
            try
            {
                mSelectedReader = new BarcodeReader(ScannerCode.SelectedScannerName, Application.ApplicationContext);

                if (mSelectedReader != null)
                {
                    mSelectedReader.BarcodeDataReady += MBarcodeReader_BarcodeDataReady;
                }

                ScannerCode.OpenBarcodeReader(mSelectedReader);
            }
            catch(Exception)
            {

            }
        }
     
        protected override void OnStart()
        {
            base.OnStart();

            if ((int)Build.VERSION.SdkInt >= 23)
            {
               if (CheckSelfPermission(Manifest.Permission.AccessFineLocation) != Permission.Granted )
               {
                    RequestPermissions(LocationPermissions, RequestLocationId);
               }
             
            }
        }

        protected void Camera()
        {

            if ((int)Build.VERSION.SdkInt >= 23)
            {

                if (CheckSelfPermission(Manifest.Permission.Camera) != Permission.Granted)
                {
                    RequestPermissions(CameraPermissions, RequestCamera);
                }
            }
        }

        protected override void OnStop()
        {
            try
            {
                base.OnStop();
            }
            catch (Exception)
            {

            }
        }
        public override void OnBackPressed()
        {
            try
            {
                base.OnBackPressed();

                mSelectedReader = null;
                //Finish();
            }
            catch (Exception)
            {

            }
        }
        protected override void OnPause()
        {
            try
            {
                base.OnPause();

                CloseBarcodeScanner();
            }
            catch (Exception)
            { 
            }
            
        }
        protected override void OnCreate(Bundle savedInstanceState)
        {
            try
            {
                Xamarin.Essentials.Platform.Init(this, savedInstanceState);

                ZXing.Mobile.MobileBarcodeScanner.Initialize(Application);

                Window.AddFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);

                Plugin.CurrentActivity.CrossCurrentActivity.Current.Activity = this;

                base.OnCreate(savedInstanceState);

                Forms.SetFlags("CollectionView_Experimental");

                Forms.Init(this, savedInstanceState);

                Xamarin.FormsMaps.Init(this, savedInstanceState);

                Syncfusion.XForms.Android.PopupLayout.SfPopupLayoutRenderer.Init();

                Syncfusion.XForms.Android.Core.Core.Init(this);
               
               
                CallScannerSDK SdkFunction = StartSecondActivity;
                LocalApplication = new App(SdkFunction);
                this.LoadApplication(LocalApplication);
               
                Action doIfUpToDate = null;
                CheckUpdate(doIfUpToDate);

                // Change the status bar color
                this.SetStatusBarColor(Android.Graphics.Color.Argb(255, 0, 0, 0));

                // Enable scrolling to the page when the keyboard is enabled
                Xamarin.Forms.Application.Current.On<Xamarin.Forms.PlatformConfiguration.Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
            }
            catch(Exception)
            {

            }
        }

        protected override void OnResume()
        {
            try 
            { 
            
                base.OnResume();
            
                OpenBarcodeReader();

                //lock the orientationt to Portrait
                this.RequestedOrientation = ScreenOrientation.Portrait;
            }
            catch (Exception)
            {

            }

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
        {
            try
            {
                Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

                switch (requestCode)
                {

                    case RequestLocationId:
                        {
                            if ((grantResults.Length == 1) && (grantResults[0] == (int)Permission.Granted))
                            {

                            }
                            else
                            {
                                Log.Info("TAG", "Location permission was not granted.");
                            }
                            break;
                        }

                    case RequestCamera:
                        {
                            if ((grantResults.Length == 1) && (grantResults[0] == (int)Permission.Granted))
                            {

                            }
                            else
                            {
                                Log.Info("TAG", "Camera permission was not granted.");
                            }

                            break;

                        }
                }
                Camera();
            } 
            catch (Exception)
            {

            }

                       
        }
    }
}