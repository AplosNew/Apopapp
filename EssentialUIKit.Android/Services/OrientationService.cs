using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Android.Content.PM;
using EssentialUIKit.Droid.Services;
using EssentialUIKit.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(OrientationService))]
namespace EssentialUIKit.Droid.Services
{
    public class OrientationService : IOrientationService
    {
        public void SetLandscape()
        {
            var activity = (MainActivity)Forms.Context;
            if (activity != null)
            {
                activity.RequestedOrientation = ScreenOrientation.Landscape;
            }
        }

        public void SetPortrait()
        {
            var activity = (MainActivity)Forms.Context;
            if (activity != null)
            {
                activity.RequestedOrientation = ScreenOrientation.Portrait;
            }
        }

        public void AllowAllOrientations()
        {
            var activity = (MainActivity)Forms.Context;
            if (activity != null)
            {
                activity.RequestedOrientation = ScreenOrientation.Unspecified;
            }
        }
    }
}