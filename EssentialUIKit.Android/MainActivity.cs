using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Views;
using System;
using Honeywell.AIDC.CrossPlatform;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using XamarinScanner;
using Parse;
using Syncfusion.SfDataGrid.XForms;

namespace EssentialUIKit.Droid
{
    [Activity(Label = "Essential UI Kit", Icon = "@mipmap/newicon", Theme = "@style/MainTheme", MainLauncher = false, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation, ScreenOrientation = ScreenOrientation.Portrait)]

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
                if (CheckSelfPermission(Manifest.Permission.AccessFineLocation) != Permission.Granted)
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

            Window.AddFlags(WindowManagerFlags.Fullscreen);
            Window.AddFlags(WindowManagerFlags.KeepScreenOn);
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

                Rg.Plugins.Popup.Popup.Init(this, savedInstanceState);

                
                CallScannerSDK SdkFunction = StartSecondActivity;
                LocalApplication = new App(SdkFunction);
                this.LoadApplication(LocalApplication);
                           
                // Change the status bar color
                this.SetStatusBarColor(Android.Graphics.Color.Argb(255,0,0,0));

                // Enable scrolling to the page when the keyboard is enabled
                Xamarin.Forms.Application.Current.On<Xamarin.Forms.PlatformConfiguration.Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
               
            }
            catch (Exception)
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