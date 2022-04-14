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
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class EmpWise2ndForm : ContentPage
    {
        string ProcessId, PlantId, WkCenterId, CompanyGpId, BaseLink;
        int counter = 0,extraparam=0;
        double Balance=0;
        string ProdQnty,EntityId, Remarks,CompanyId,Sequence, OperationMasterId;
        string productionorderid, EmpId,OPId,Cacheck="true";
        string produrl, ShiftId, empurl, UserName, ProName, WkCentername="";
        string Period, PeriodId,EmpName; 

        public SQLiteConnection conn;

        List<EmpWiseProd> DataToSave = new List<EmpWiseProd>();
        public EmpWise2ndForm()
        {
            InitializeComponent();
            produrl = "/api/ProductionSummary/";
            empurl = "/api/EmpWiseProductions/";
            
            conn = DependencyService.Get<Isqlite>().GetConnection(); 
            conn.CreateTable<DailyProductionWkCenter>();

            var Id = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = Id.SingleOrDefault();

            var Idb = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = Idb.SingleOrDefault();

            var Idx = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = Idx.SingleOrDefault();

            var Idxy = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyId).ToList();
            CompanyId = Idxy.SingleOrDefault();

            var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            UserName = Info.SingleOrDefault();

            var Idy = (from y in conn.Table<EntityModel>() select y.ProcessName).ToList();
     
            ProName = Idy.SingleOrDefault();

            var Idz = (from y in conn.Table<EntityModel>() select y.ProcessId).ToList();
            ProcessId = Idz.SingleOrDefault();

            var Ida = (from y in conn.Table<EntityModel>() select y.ShiftId).ToList();
            ShiftId = Ida.SingleOrDefault();

            var Idc = (from y in conn.Table<EntityModel>() select y.entityid).ToList();
            EntityId = Idc.SingleOrDefault();

            var Ide = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterId).ToList();
            WkCenterId = Ide.SingleOrDefault();

            var Idf = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterName).ToList();
            WkCentername = Idf.SingleOrDefault();

            ProcessLbl.Text = ProName+" |  "+ WkCentername;

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            CallPeriod();
            CallOrder();
            CallFuncn();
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
        void CallFuncn()
        {
            try
            {
                callEmpId();
                ProducedQuantityEntry.TextChanged += prod_change;
                RemarksEntry.TextChanged += remarks_change;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }
        async void callEmpId()
        {
            try
            {
                string url = "";
                url = BaseLink + empurl + "GetEmp?AddedBy=" + UserName + "&&WkId=" + WkCenterId + "&&OPId=" + OPId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count == 0 && Cacheck == "true")
                {

                    Dborder.IsVisible = false;
                    SBorder.IsVisible = true;
                    url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + CompanyGpId + "&PlantId=" + PlantId + "&CompId=" + CompanyId;
                    var datax = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    EmployeePicker.DataSource = datax;
                    EmployeePicker.DisplayMemberPath = "Code";
                    EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                    EmployeePicker.SelectionChanged += Emp_select;
                    EmployeePicker.HeightRequest = 40;
                    EmployeePicker.TextSize = 16;
                    EmployeePicker.ShowBorder = true;
                    EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                }

                else if (data.Count > 0 && Cacheck == "true")
                {
                    SBorder.IsVisible = false;
                    Dborder.IsVisible = true;
                    DEmployeePicker.DataSource = data;
                    DEmployeePicker.DisplayMemberPath = "EmployeeCode";
                    DEmployeePicker.SelectionChanged += demployee_item_select;
                }
                else if (data.Count == 0 || Cacheck == "false")
                {
                    Dborder.IsVisible = false;
                    SBorder.IsVisible = true;
                    url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + CompanyGpId+ "&PlantId="+PlantId+ "&CompId=" + CompanyId;
                    var datax = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    EmployeePicker.DataSource = datax;
                    EmployeePicker.DisplayMemberPath = "Code";
                    EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                    EmployeePicker.SelectionChanged += Emp_select;
                    EmployeePicker.HeightRequest = 40;
                    EmployeePicker.TextSize = 16;
                    EmployeePicker.ShowBorder = true;
                    EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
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

        private void demployee_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)DEmployeePicker.SelectedItem;
            EmpId = selected.Value;
            EmpName = selected.Text;
            NameEntry.Text = EmpName;
            extraparam = 1;
        }

        private void Emp_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            EmpId = Id; 
            EmpName = selected.Text;
            NameEntry.Text = EmpName;
        }      
    
        async void CallOperation()
        {
            try
            {
                string Urlx = "";
                Urlx = BaseLink + empurl + "GetOperation?ProdOrderId=" + productionorderid+"&ProcessId="+ProcessId;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                OperationPicker.DataSource = data;
                OperationPicker.DisplayMemberPath = "Text";
                OperationPicker.SelectionChanged += operation_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
                 
        void prod_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            ProdQnty = newText;
        }

        void remarks_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        private void operation_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)OperationPicker.SelectedItem;
            OPId = selected.Value;
            OpCodeEntry.Text = selected.Code;
            OperationMasterId=selected.OperationMasterId;
            Sequence = selected.Sequence.ToString();
            SequenceEntry.Text = Sequence;
            if(Convert.ToDouble(Sequence)>1)
            {
                CallBalance(Convert.ToDouble(Sequence));
            }
            callEmpId();

        }

        async void CallBalance(double Curr)
        {
            try
            {
                balancelbl.IsVisible = true;
                balborder.IsVisible = true;
                double Prev = Curr - 1;
                var urlx = BaseLink + empurl + "CheckBalance?ProdOrderId=" + productionorderid + "&ProcessId=" + ProcessId + "&Curr=" + Curr + "&Prev=" + Prev;
                var data = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        Balance = item.Balance;
                    }
                    BalanceQtyEntry.Text = Balance.ToString();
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

        async void CallPeriod()
        {
            try
            {
                var urlx = BaseLink + empurl + "GetPeriod";
                var data = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if(data.Count()>0)
                {
                    foreach(var item in data)
                    {
                        Period = item.Text;
                        PeriodId = item.Value;
                    }
                    PeriodEntry.Text = Period;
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

        async void CallOrder()
        {
            try {
                var urlx = BaseLink + produrl + "GetSOItem?entityid=" + EntityId + "&&workCenterMasterId=" + WkCenterId + "&processId=" + ProcessId + "&productionLevel=ProductionOrder";
                var data = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                OrderPicker.DataSource = data;
                OrderPicker.DisplayMemberPath = "ProductionOrderId";

                OrderPicker.Margin = new Thickness(8, 3, 0, -3);
                OrderPicker.SelectionChanged += order_select;
                OrderPicker.HeightRequest = 40;
                OrderPicker.TextSize = 16;
                OrderPicker.ShowBorder = true;
                OrderPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void order_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)OrderPicker.SelectedItem;
            var porderid = selected.ProductionOrderId;
            productionorderid = porderid;
            OperationPicker.Text = "";
            CallOperation();
        }
     
        private async void LoadData()
        {
            try
            {
                if (Convert.ToDouble(ProdQnty) > Balance &&
                            Convert.ToDouble(Sequence) > 1)
                {                  
                   await DisplayAlert("Hey", "You cann't add more than Balance Qty ...", "OK");
                }
                else
                {
                    var prod = new EmpWiseProd();

                    var Idm = (from y in conn.Table<EntityModel>() select y.ProductionDate).ToList();
                    string Date = Idm.SingleOrDefault();

                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

                    if (Ip != null)
                    {
                        Ip.ToString();
                    }

                    prod.AddedBy = UserName;
                    prod.AddedFromIP = Ip.ToString();
                    prod.AddedDate = DateTime.Now.ToString();
                    prod.ProcessId = ProcessId;
                    prod.Date = Date;
                    prod.PeriodId = PeriodId;
                    prod.ShiftId = ShiftId;
                    prod.EmployeeId = EmpId;
                    prod.Qty = ProdQnty;
                    prod.OperationVariationId = OPId;
                    prod.WorkCenterId = WkCenterId;
                    prod.ProductionOrderId = productionorderid;
                    prod.Remarks = Remarks;
                    prod.OperationSeq = Sequence;
                    prod.OperationMasterId = OperationMasterId;
                    DataToSave.Add(prod);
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

        private void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            counter += 1;
            if (counter % 2 == 0)
            {
                Cacheck = "true";
                Dborder.IsVisible = true;
                SBorder.IsVisible = false;
            }
            else
            {
                Cacheck = "false";
                Dborder.IsVisible = false;
                SBorder.IsVisible = true;
            }
            callEmpId();
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {           

            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try 
                {
                    if (EmpId != null && OPId != null && ProdQnty != null && OrderPicker.SelectedValue != null)
                    {
                            LoadData();
                            string url = BaseLink + empurl + "Create";
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId.ToString().Contains("OP"))
                            {
                                await Navigation.PushAsync(new EmpWiseProdDetail());
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", MasterId.ToString(), "OK");
                                });
                            }                        
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                        });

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
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }
        }
    }
}
