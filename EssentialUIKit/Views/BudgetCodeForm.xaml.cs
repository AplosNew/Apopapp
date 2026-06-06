using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BudgetCodeForm : ContentPage
    {
        string BaseLink, GpId, EmpCode, CId, Date, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType;
        string PrevDesgId, PrevLegalId, NewDesg, Posn, DepId, NewDep, PrevBudgetId, NewBudgetId, EmpId , EmpSysId;
        string SubDivisionId, SubSectionId, PosnId, DivisionId, SectionId, UnitId, DesgnSysId, DesgGpId, Remarks;
        string EmpGpId, LineId;
        // List<Updatebudgetcode> DataToSave = new List<Updatebudgetcode>();
        List<TempBudgetCode> DataToSave = new List<TempBudgetCode>();


        public SQLiteConnection conn;
        public BudgetCodeForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Lbl.Text = IDz.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpSysId = valuex.SingleOrDefault();

            save.Text = "SAVE";
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            DateEntry.Date = DateTime.Now;
            DateEntry.MinimumDate = DateTime.Now.AddDays(-2);
            DateEntry.MaximumDate = DateTime.Now.AddDays(5);
            RemarksEntry.TextChanged += Remarks_Change;
            callEmpCode();
            callBudgetCodeButton();
        }

        async void callBudgetCodeButton()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpSysId + "&Iconid=" + 40;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    permanent.IsVisible = true;
                }
            }
        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private async void Scan_Clicked(object sender, EventArgs e)
        {
            try
            {
                var options = new MobileBarcodeScanningOptions();
                options.PossibleFormats = new List<ZXing.BarcodeFormat>() {
                ZXing.BarcodeFormat.QR_CODE
               };
                options.TryInverted = false;
                options.DisableAutofocus = false;
                options.AutoRotate = false;

                var scanner = new MobileBarcodeScanner();

                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                scanner.AutoFocus();

                //This will start scanning
                ZXing.Result result = await scanner.Scan(options);

                //Show the result returned.              
                if (result != null)
                {
                    string datax = result.Text;
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    EmployeePicker.Text = EmpCode;
                    calldata(EmpCode);
                    callUpdateBudgetCodeonSameDate(empsystemId, Date);

                }
                else
                {
                    await DisplayAlert("", "No Barcode !!", "Ok");
                }

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        async void callEmpCode()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Code";
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += Emp_select;
                EmployeePicker.HeightRequest = 40;
                EmployeePicker.TextSize = 16;
                EmployeePicker.ShowBorder = true;
                EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Emp_select(object sender, EventArgs e)
        {
            var selected = (TestClass)EmployeePicker.SelectedItem;
            var x = selected.Code;
            var y = selected.Value;
            EmpCode = x;
            EmpId = y;
            calldata(EmpCode);
            callUpdateBudgetCodeonSameDate(EmpId, Date);
        }

        async void callUpdateBudgetCodeonSameDate(string EmpId, string Date)
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetNewBudgetCode?EmpsysId=" + EmpId + "&WorkDate=" + Date;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TempBudgetCode>>();
                if (datax != null)
                {
                    foreach (TempBudgetCode emp in datax)
                    {
                        string WorkDate = emp.WorkDate;
                        if (WorkDate != null)
                        {
                            save.Text = "UPDATE";
                        }
                        else
                        {
                            save.Text = "SAVE";
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void calldata(string Emp)
        {
            try
            {
                string urlx = BaseLink + "/api/EmpUtility/GetEmpInfo?Code=" + Emp;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax != null)
                {
                    foreach (MyClass emp in datax)
                    {
                        Desgn = emp.Designation;
                        Dep = emp.Department;
                        Name = emp.Name;
                        PrevDesgId = emp.DesignationId;
                        PrevLegalId = emp.LegalDesignationId;
                        BCode = emp.BudgetCode;
                        PrevBudgetId = emp.BudgetCodeId;
                        EmpType = emp.EmploymentType;
                        EmpGpId = emp.EmployeeGroupSystemID;
                        SecPicker.Text = emp.Section;
                        SubSecPicker.Text = emp.SubSection;
                        ShiftPicker.Text = emp.Shift;
                        LinePicker.Text = emp.Line;
                    }
                    if (Desgn != null)
                    {
                        DesgPicker.Text = Desgn;
                    }
                    if (Dep != null)
                    {
                        DepPicker.Text = Dep;
                    }
                    if (Name != null)
                    {
                        NameEntry.Text = Name;
                    }
                    if (BCode != null)
                    {
                        BudgetEntry.Text = BCode;
                    }
                    
                    newcode.IsVisible = true;
                    bd1.IsVisible = true;
                    lbl1.IsVisible = true;
                    bd2.IsVisible = true;
                    bd3.IsVisible = true;
                    bd4.IsVisible = true;
                    lbl2.IsVisible = true;
                    lbl3.IsVisible = true;
                    NewCode();
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        async void NewCode()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetBudgetCode?GpId=" + GpId + "&CompId=" + CId + "&PlntId=" + PlntId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                NewCodePicker.DataSource = data;
                NewCodePicker.DisplayMemberPath = "Code";
                NewCodePicker.Margin = new Thickness(8, 3, 0, -3);
                NewCodePicker.SelectionChanged += Code_select;
                NewCodePicker.HeightRequest = 40;
                NewCodePicker.TextSize = 16;
                NewCodePicker.ShowBorder = true;
                NewCodePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void Code_select(object sender, EventArgs e)
        {
            var selected = (TestClass)NewCodePicker.SelectedItem;
            var x = selected.Code;
            NewBcode = x;
            Getdata(NewBcode);
        }

        async void Getdata(string Code)
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetBudgetData?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId + "&Code=" + Code;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInformationViewModel>>();
                if (data != null)
                {
                    foreach (EmployeeInformationViewModel emp in data)
                    {
                        NewDesg = emp.Designation;
                        Posn = emp.PositionName;
                        NewDep = emp.Department;
                        DepId = emp.DepartmentId;
                        NewBudgetId = emp.BudgetId;
                        SubSectionId = emp.SubSectionId;
                        SubDivisionId = emp.SubDivisionId;
                        PosnId = emp.PositionID;
                        DivisionId = emp.DivisionId;
                        SectionId = emp.SectionId;
                        UnitId = emp.UnitId;
                        DesgnSysId = emp.DesignationId;
                        LineId = emp.LineId;
                        NewSecPicker.Text = emp.Section;
                        NewSubSecPicker.Text = emp.SubSection;
                        NewShiftPicker.Text = emp.ShiftDefination;
                        NewLinePicker.Text = emp.Line;
                    }
                    if (NewDesg != null)
                    {
                        NewDesgPicker.Text = NewDesg;
                    }

                    if (NewDep != null)
                    {
                        NewDepPicker.Text = NewDep;
                    }

                    if (Posn != null)
                    {
                        NewPosnPicker.Text = Posn;
                    }

                    if (DesgnSysId != null)
                    {
                        CallDesgGp(DesgnSysId);
                    }
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        async void CallDesgGp(string DesgnSysId)
        {
            try
            {
                string urlx = BaseLink + "/api/EmpUtility/GetDesgGp?DesgId=" + DesgnSysId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInformationViewModel>>();
                if (datax != null)
                {
                    foreach (EmployeeInformationViewModel emp in datax)
                    {
                        DesgGpId = emp.DesignationGroupId;
                    }
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void CheckConnection()
        {
            if (!CrossConnectivity.Current.IsConnected)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });

            }
            else
                return;
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        #region Commt

        /*  void LoadData()
          {
              try
              {
                  var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                  if (Ip != null)
                  {
                      Ip.ToString();
                  }
                  var IDy = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
                  string UserId = IDy.SingleOrDefault();
                  var emp = new Updatebudgetcode();
                  emp.UpdatedBy = UserId;
                  emp.BudgetId = NewBudgetId;
                  DataToSave.Add(emp);
              }
              catch(Exception exp)
              {
                  Device.BeginInvokeOnMainThread(() =>
                  {
                      DisplayAlert("Alert", exp.Message, "OK");
                  });
              }
          }*/


        /*   void LoadData()
           {
               try
               {
                   var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                   if (Ip != null)
                   {
                       Ip.ToString();
                   }
                   var IDy = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
                   string UserId = IDy.SingleOrDefault();
                   var emp = new EmployeeInformationViewModel();
                   emp.AddedFromIP = Ip.ToString();
                   emp.AddedBy = UserId;
                   emp.UpdatedBy = UserId;
                   emp.SystemId = EmpId;
                   emp.BudgetCode = NewBudgetId;
                   emp.prevbudgetCode = PrevBudgetId;
                   emp.DepartmentId = DepId;
                   emp.UnitId = UnitId;
                   emp.DivisionId = DivisionId;
                   emp.SectionId = SectionId;
                   emp.SubDivisionId = SubDivisionId;
                   emp.SubSectionId = SubSectionId;
                   emp.LegalDesignationId = PrevLegalId;
                   emp.prevdesgnId = PrevDesgId;
                   emp.PositionID = PosnId;
                   emp.DesignationSystemID = DesgnSysId;
                   emp.DesignationGroupId = DesgGpId;
                   if (EmpType != null)
                   {
                       emp.EmploymentType = EmpType;
                   }
                   if (EmpGpId != null)
                   {
                       emp.EmployeeGroupSystemID = EmpGpId;
                   }
                   if (LineId != null)
                   {
                       emp.LineId = LineId;
                   }
                   DataToSave.Add(emp);
               }
               catch (Exception exp)
               {
                   Device.BeginInvokeOnMainThread(() =>
                   {
                       DisplayAlert("Alert", exp.Message, "OK");
                   });
               }
           }*/

        #endregion Commt

        void LoadData()
        {
            try
            {

                var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserId = valuex.SingleOrDefault();
                var emp = new TempBudgetCode();
                emp.AddedBy = UserId;
                emp.EmpSystemId = EmpId;
                emp.NewBudgetId = NewBudgetId;
                emp.ExistingBudgetId = "1381"; //PrevBudgetId;
                emp.Remarks = Remarks;
                emp.WorkDate = Date;

                DataToSave.Add(emp);
            }
            catch (Exception exp)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", exp.Message, "OK");
                });
            }
        }

        void LoadDataUpdated()
        {
            try
            {

                var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserId = valuex.SingleOrDefault();
                var emp = new TempBudgetCode();
                emp.UpdatedBy = UserId;
                emp.EmpSystemId = EmpId;
                emp.NewBudgetId = NewBudgetId;
                emp.ExistingBudgetId = "1381";  //PrevBudgetId;
                emp.Remarks = Remarks;
                emp.WorkDate = Date;

                DataToSave.Add(emp);
            }
            catch (Exception exp)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", exp.Message, "OK");
                });
            }
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
            {
                if (NewBcode != null && EmpId != null)
                {
                    if (save.Text == "SAVE")
                    {
                        LoadData();
                        try
                        {
                            //  string url = BaseLink + "/api/EmpUtility/UpdateBudgetCode?Empsystemid=" + EmpId;
                            // string url = BaseLink + "/api/EmpUtility/PostBudgetCodeChange";
                            string url = BaseLink + "/api/DetentionAPI/PostChangeBudgetCode";
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (Convert.ToInt32(MasterId) > 0)
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Budget Code Updated", "Budget Code Update Successfully!!", "OK");

                                });
                                // await Navigation.PushAsync(new BudgetCodeSummaryPage(EmpCode));
                            }
                        }
                        catch (Exception ex)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", ex.Message, "OK");
                            });
                        }
                    }
                    else
                    {
                        
                        LoadDataUpdated();
                        try
                        {
                            //  string url = BaseLink + "/api/EmpUtility/UpdateBudgetCode?Empsystemid=" + EmpId;
                            // string url = BaseLink + "/api/EmpUtility/PostBudgetCodeChange";
                            string url = BaseLink + "/api/DetentionAPI/PostUpdateBudgetCodeChange?EmpsysId=" + EmpId + "&WorkDate=" + Date;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId != null)
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Budget Code Updated", "Budget Code Update Successfully!!", "OK");

                                });
                                // await Navigation.PushAsync(new BudgetCodeSummaryPage(EmpCode));
                            }
                        }
                        catch (Exception ex)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", ex.Message, "OK");
                            });
                        }
                    }

                    #region Commt
                    /*try
                    {

                        string urlx = BaseLink + "/api/DetentionAPI/GetNewBudgetCode?EmpsysId=" + EmpId + "&WorkDate=" + Date;
                        var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TempBudgetCode>>();
                        if (datax != null)
                        {
                            foreach (TempBudgetCode emp in datax)
                            {
                                string WorkDate = emp.WorkDate;
                                if (WorkDate != null)
                                {
                                    LoadDataUpdated();
                                    try
                                    {
                                        string url = BaseLink + "/api/DetentionAPI/PostUpdateBudgetCodeChange?EmpsysId=" + EmpId + "&WorkDate=" + Date;
                                        var client = new HttpClient();
                                        client.BaseAddress = new Uri(url);
                                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                                        HttpResponseMessage response = await client.PostAsync(url, content);
                                        var result = await response.Content.ReadAsStringAsync();
                                        var MasterId = JsonConvert.DeserializeObject(result);

                                        if (Convert.ToInt32(MasterId) > 0)
                                        {
                                            DataToSave.Clear();
                                            Device.BeginInvokeOnMainThread(() =>
                                            {
                                                DisplayAlert("Budget Code Updated", "Budget Code Update Successfully!!", "OK");

                                            });
                                            // await Navigation.PushAsync(new BudgetCodeSummaryPage(EmpCode));
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Device.BeginInvokeOnMainThread(() =>
                                        {
                                            DisplayAlert("Alert", ex.Message, "OK");
                                        });
                                    }
                                }
                                else
                                {
                                    LoadData();
                                    try
                                    {
                                        //  string url = BaseLink + "/api/EmpUtility/UpdateBudgetCode?Empsystemid=" + EmpId;
                                        // string url = BaseLink + "/api/EmpUtility/PostBudgetCodeChange";
                                        string url = BaseLink + "/api/DetentionAPI/PostBudgetCodeChange";
                                        var client = new HttpClient();
                                        client.BaseAddress = new Uri(url);
                                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                                        HttpResponseMessage response = await client.PostAsync(url, content);
                                        var result = await response.Content.ReadAsStringAsync();
                                        var MasterId = JsonConvert.DeserializeObject(result);

                                        if (Convert.ToInt32(MasterId) > 0)
                                        {
                                            DataToSave.Clear();
                                            Device.BeginInvokeOnMainThread(() =>
                                            {
                                                DisplayAlert("Budget Code Updated", "Budget Code Update Successfully!!", "OK");

                                            });
                                            // await Navigation.PushAsync(new BudgetCodeSummaryPage(EmpCode));
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Device.BeginInvokeOnMainThread(() =>
                                        {
                                            DisplayAlert("Alert", ex.Message, "OK");
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            LoadData();
                            try
                            {
                                //  string url = BaseLink + "/api/EmpUtility/UpdateBudgetCode?Empsystemid=" + EmpId;
                                // string url = BaseLink + "/api/EmpUtility/PostBudgetCodeChange";
                                string url = BaseLink + "/api/DetentionAPI/PostBudgetCodeChange";
                                var client = new HttpClient();
                                client.BaseAddress = new Uri(url);
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                                HttpResponseMessage response = await client.PostAsync(url, content);
                                var result = await response.Content.ReadAsStringAsync();
                                var MasterId = JsonConvert.DeserializeObject(result);

                                if (Convert.ToInt32(MasterId) > 0)
                                {
                                    DataToSave.Clear();
                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        DisplayAlert("Budget Code Updated", "Budget Code Update Successfully!!", "OK");

                                    });
                                    // await Navigation.PushAsync(new BudgetCodeSummaryPage(EmpCode));
                                }
                            }
                            catch (Exception ex)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", ex.Message, "OK");
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                        });
                    }*/


                    #endregion Commt
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                }
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }
        }

        private void temporarily_Clicked(object sender, EventArgs e)
        {
            temporarily.TextColor = Color.LightGreen;
            permanent.TextColor = Color.White;
            Parsave.IsVisible = false;
            save.IsVisible = true;
        }

        private void permanent_Clicked(object sender, EventArgs e)
        {
            permanent.TextColor = Color.LightGreen;
            temporarily.TextColor = Color.White;
            save.IsVisible = false;
            Parsave.IsVisible = true;
        }

        private async void ParSfButton_Clicked(object sender, EventArgs e)
        {
            LoadDataUpdated();
            try
            {
                //  string url = BaseLink + "/api/EmpUtility/UpdateBudgetCode?Empsystemid=" + EmpId;
                // string url = BaseLink + "/api/EmpUtility/PostBudgetCodeChange";
                string url = BaseLink + "/api/DetentionAPI/PostUpdateParmenentBudgetCodeChange?EmpsysId=" + EmpId;
                var client = new HttpClient();
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();
                var MasterId = JsonConvert.DeserializeObject(result);

                if (Regex.IsMatch(MasterId.ToString(), @"^[0-9]+$")
)
                {
                    DataToSave.Clear();
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("BudgetCode Parmanent Updated", "BudgetCode Is Parmanently Update Successfully!!", "OK");

                    });
                     await Navigation.PushAsync(new EmpUtilityHomePage());
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
    }
}