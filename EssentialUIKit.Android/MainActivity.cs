using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Support.Design.Widget;
using Android.Util;
using Android.Views;
using Com.Honeywell.Aidc;
using System;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using static Android.Icu.Text.CaseMap;

namespace EssentialUIKit.Droid
{
    [Activity(Label = "Essential UI Kit", Icon = "@mipmap/newicon", Theme = "@style/MainTheme", MainLauncher = false, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]

    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        const int RequestLocationId = 0;
        const int RequestCamera = 101;

		private BarcodeReader mSelectedReader { get; set; }
		public string scannedData { get; set; }
		private bool mSoftOneShotScanStarted = false;


        readonly string[] LocationPermissions =
        {
            Manifest.Permission.AccessCoarseLocation,
            Manifest.Permission.AccessFineLocation
        };

        readonly string[] CameraPermissions =
        {
            Manifest.Permission.Camera,
        };

        public void StartSecondActivity()
        {
            Intent ScannerIntent = new Intent(this,typeof(SecondActivity));
            StartActivity(ScannerIntent);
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


        protected override void OnCreate(Bundle savedInstanceState)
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

            CallScannerSDK SdkFunction= StartSecondActivity;

            this.LoadApplication(new App(SdkFunction));
            

            // Change the status bar color
            this.SetStatusBarColor(Android.Graphics.Color.Argb(255, 0, 0, 0));

            // Enable scrolling to the page when the keyboard is enabled
            Xamarin.Forms.Application.Current.On<Xamarin.Forms.PlatformConfiguration.Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
        }
    
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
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
    }
}