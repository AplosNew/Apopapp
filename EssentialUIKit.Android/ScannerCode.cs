using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Honeywell.AIDC.CrossPlatform;

namespace XamarinScanner
{
    class  ScannerCode 
    {

        public const string DEFAULT_READER_KEY = "default";
        public static Dictionary<string, object> settings = new Dictionary<string, object>();
        private static AlertDialog.Builder alert = null;
		public static System.Collections.Generic.IList<string> ScanList = null;
		public static string SelectedScannerName { get; set; }

        public static async void GetReaderList(Android.Content.Context context)
		{
			// get the available scanners            
			ScanList = await GetReaderNames(context);
			if (ScanList.Count > 0)
			{
				SelectedScannerName = ScanList[0].ToString();
			}
		}

		public static async Task<List<string>> GetReaderNames(Android.Content.Context context)
        {
            IList<BarcodeReaderInfo> readerList = null;
            List<string> readerNames = new List<string>();
            try
            {               
                readerList = await BarcodeReader.GetConnectedBarcodeReaders(context);
                if (readerList.Count > 0)
                {
                    foreach (BarcodeReaderInfo reader in readerList)
                    {
                        readerNames.Add(reader.ScannerName);
                    }
                }
                else
                {
                    readerNames.Add(DEFAULT_READER_KEY);
                }
                
                return readerNames;

            }
            catch (Exception ex)
            {
                readerNames.Add(DEFAULT_READER_KEY);
                DisplayAlert("Error", "Failed to query connected readers, " + ex.Message, context);
                return readerNames;
            }
        }


		public static async void OpenBarcodeReader(BarcodeReader barcodeReader)
		{

			if (!barcodeReader.IsReaderOpened)
			{

				BarcodeReader.Result result = await barcodeReader.OpenAsync();

				// Check to see is reader opened or is already open
				if (result.Code == BarcodeReader.Result.Codes.SUCCESS ||
					result.Code == BarcodeReader.Result.Codes.READER_ALREADY_OPENED)
				{

					SetScannerAndSymbologySettings(barcodeReader, Application.Context);

				}
				else
				{
					DisplayAlert("Error", "OpenAsync failed, Code:" + result.Code +
						" Message:" + result.Message, Application.Context);
				}

			}

		}

		/// <summary>
		/// Closes the selected scanner device.
		/// </summary>
		public static async void CloseBarcodeScanner(BarcodeReader barcodeReader, bool bSoftOneShotScanStarted)
		{

			if (barcodeReader != null && barcodeReader.IsReaderOpened)
			{

				if (bSoftOneShotScanStarted)
				{
					// Turn off the software trigger.
					await barcodeReader.SoftwareTriggerAsync(false);
					bSoftOneShotScanStarted = false;
				}

				BarcodeReader.Result result = await barcodeReader.CloseAsync();
				if (result.Code != BarcodeReader.Result.Codes.SUCCESS)
				{
					DisplayAlert("Error", "CloseAsync failed, Code:" + result.Code +
							" Message:" + result.Message, Application.Context);
				}

			}

			barcodeReader = null;

		}

		public static async void SetScannerAndSymbologySettings(BarcodeReader barcodeReader, Android.Content.Context context)
		{

			try
			{

				if (barcodeReader.IsReaderOpened)
				{
					Dictionary<string, object> settings = new Dictionary<string, object>()
					{
						{barcodeReader.SettingKeys.TriggerScanMode, barcodeReader.SettingValues.TriggerScanMode_OneShot },
						{barcodeReader.SettingKeys.Code128Enabled, true },
						{barcodeReader.SettingKeys.Code39Enabled, true },
						{barcodeReader.SettingKeys.Ean8Enabled, true },
						{barcodeReader.SettingKeys.Ean8CheckDigitTransmitEnabled, true },
						{barcodeReader.SettingKeys.Ean13Enabled, true },
						{barcodeReader.SettingKeys.Ean13CheckDigitTransmitEnabled, true },
						{barcodeReader.SettingKeys.Interleaved25Enabled, true },
						{barcodeReader.SettingKeys.Interleaved25MaximumLength, 100 },
						{barcodeReader.SettingKeys.Postal2DMode, barcodeReader.SettingValues.Postal2DMode_Usps }
					};

					BarcodeReader.Result result = await barcodeReader.SetAsync(settings);
					if (result.Code != BarcodeReader.Result.Codes.SUCCESS)
					{
						DisplayAlert("Error", "Symbology settings failed, Code:" + result.Code +
											" Message:" + result.Message, context);
					}
				}

			}
			catch (Exception exp)
			{
				DisplayAlert("Error", "Symbology settings failed. Message: " + exp.Message, context);
			}

		}

        public static void DisplayAlert(string Title, string Msg, Android.Content.Context context)
        {
            alert = new AlertDialog.Builder(context);
            alert.SetTitle(Title);
            alert.SetMessage(Msg);
            alert.SetPositiveButton("OK", (senderAlert, args) => { });
            Dialog dialog = alert.Create();
            dialog.Show();
        }

    }

}