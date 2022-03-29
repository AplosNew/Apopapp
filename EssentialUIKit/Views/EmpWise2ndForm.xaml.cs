using EssentialUIKit.Models;
using Flurl.Http;
using Flurl.Http.Configuration;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class EmpWise2ndForm : ContentPage
    {
        string ProcessId, PlantId, WkCenterId, CompanyGpId, BaseLink,durl;
        int counter = 0,extraparam=0,newparam=0;
        string PersonId,ProdQnty,EntityId, Grade, Remarks,Operation;
        string salesorderid, productionorderid, articleid, materialmasterid,EmpId,OPId,Cacheck="true";
        string produrl, inspurl, ShiftId, UserName, ProName, WkCentername="", Parameter="Add";
        string Period, PeriodId; 

        public SQLiteConnection conn;

        List<EmpWiseProd> DataToSave = new List<EmpWiseProd>();
        List<operationwise> DataToSavex = new List<operationwise>();
        List<operationwise> DataToDelete = new List<operationwise>();
        public EmpWise2ndForm()
        {
            InitializeComponent();
            produrl = "/api/ProductionSummary/";
            durl = "/api/DailyProductions/";            
            inspurl = "/api/QMSInspection/";
            conn = DependencyService.Get<Isqlite>().GetConnection(); 
            conn.CreateTable<DailyProductionWkCenter>();

            var Id = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = Id.SingleOrDefault();

            var Idb = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = Idb.SingleOrDefault();

            var Idx = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = Idx.SingleOrDefault();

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
                CallResperson();
                ProducedQuantityEntry.TextChanged += prod_change;
                GradePicker.SelectionChanged += grade_select;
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
                url = BaseLink + durl + "GetEmp?AddedBy=" + UserName + "&&WkId=" + WkCenterId + "&&OPId=" + OPId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count == 0 && Cacheck == "true")
                {

                    Dborder.IsVisible = false;
                    SBorder.IsVisible = true;
                    url = BaseLink + "/api/QMSInspection/LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                    var datax = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    EmployeePicker.DataSource = datax;
                    EmployeePicker.DisplayMemberPath = "Text";
                    newparam = 1;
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
                    DEmployeePicker.DisplayMemberPath = "Text";
                    DEmployeePicker.SelectionChanged += demployee_item_select;
                }
                else if (data.Count == 0 || Cacheck == "false")
                {
                    Dborder.IsVisible = false;
                    SBorder.IsVisible = true;
                    url = BaseLink + "/api/QMSInspection/LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                    var datax = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    EmployeePicker.DataSource = datax;
                    EmployeePicker.DisplayMemberPath = "Text";
                    newparam = 2;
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
            extraparam = 1;
        }

        private void Emp_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            EmpId = Id;            
        }      
        async void CallResperson()
        {
            try
            {
                string url = BaseLink + inspurl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ResPerson.DataSource = data;
                ResPerson.DisplayMemberPath = "Text";
                ResPerson.Margin = new Thickness(8, 3, 0, -3);
                ResPerson.SelectionChanged += ResPerson_select;
                ResPerson.HeightRequest = 40;
                ResPerson.TextSize = 16;
                ResPerson.ShowBorder = true;
                ResPerson.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ResPerson_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ResPerson.SelectedItem;
            var Id = selected.Value;
            PersonId = Id;
        }

        async void CallOperation()
        {
            try
            {
                string Urlx = "";
                Urlx = BaseLink + durl + "/GetOperation?ProdOrderId=" + productionorderid;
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

        async void CallSkill()
        {
            try
            {
                string Urlx = "";
                Urlx = BaseLink + durl + "/GetOPSkill?Operation=" + Operation;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data.ToArray();
                var y = x[0].SkillId;
                var z = x[0].OperationMasterId;
                SkillEntry.Text = y;
                OperationEntry.Text = z;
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
            Operation = selected.Text;
            CallSkill();
            callEmpId();

        }

        async void CallPeriod()
        {
            try
            {
                var urlx = BaseLink + durl + "GetPeriod";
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
            var sorderid = selected.SalesOrderId;
            var porderid = selected.ProductionOrderId;
            var artclid = selected.ArticleId;
            var mmasterid = selected.MaterialMasterId;

            salesorderid = sorderid;
            articleid = artclid;
            materialmasterid = mmasterid;
            productionorderid = porderid;

            OperationPicker.Text = "";
            CallOperation();

        }

        private void grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = GradePicker.SelectedItem;
            Grade = selected.ToString();
        }

        private void datafuncn()
        {
            try
            {
                var prod = new EmpWiseProd();
                var opw = new operationwise();

                var Idm = (from y in conn.Table<EntityModel>() select y.ProductionDate).ToList();
                string Date = Idm.SingleOrDefault();

                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

                if (Ip != null)
                {
                    Ip.ToString();
                }

                prod.AddedBy = UserName;
                prod.AddedDate = DateTime.Now.ToString();
                prod.PlantId = PlantId;
                prod.ProcessId = ProcessId;
                prod.EntityId = EntityId;
                prod.ProductionDate = Date;
                prod.ShiftId = ShiftId;
                prod.ResponsiblePersonId = PersonId;
                prod.EmployeeInformationSystemID = EmpId;
                prod.Quantity = ProdQnty;
                prod.OperationVariationId = OPId;
                prod.WorkCenterMasterId = WkCenterId;
                prod.MaterialMasterArticleId = articleid;
                prod.SalesOrderMasterID = salesorderid;
                prod.ProductionOrderId = productionorderid;
                prod.MaterialMasterId = materialmasterid;
                prod.Remarks = Remarks;
                prod.Grade = Grade;

                opw.AddedBy = UserName;
                opw.AddedFromIP = Ip.ToString();
                opw.AddedDate = DateTime.Now.ToString();
                opw.OperationVariationId = OPId;
                opw.WorkCenterId = WkCenterId;
                opw.EmployeeId = EmpId;
                opw.EntryDate = Date;

                DataToSave.Add(prod);
                DataToSavex.Add(opw);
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
            datafuncn();

            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (EmpId != null && OPId != null && GradePicker.SelectedValue != null && ProdQnty != null && OrderPicker.SelectedValue != null)
                    {
                        if (newparam == 2)
                        {
                            string action = await DisplayActionSheet("What do you want to do with Employee ?", "Add", "Override");
                            if (action == "Override")
                            {
                                Parameter = "Override";
                            }
                        }
                        string url = BaseLink + durl + "Create";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);

                        var result = await response.Content.ReadAsStringAsync();

                        var MasterId = JsonConvert.DeserializeObject(result);

                        if (MasterId != null)
                        {
                            if (Parameter.Equals("Override"))
                            {
                                var opw = new operationwise();
                                opw.WorkCenterId = WkCenterId;
                                opw.AddedBy = UserName;
                                opw.OperationVariationId = OPId;
                                DataToDelete.Add(opw);
                                string urlz = BaseLink + durl + "DeleteOp";
                                var clientz = new HttpClient();
                                clientz.BaseAddress = new Uri(urlz);
                                clientz.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                                StringContent contentz = new StringContent(JsonConvert.SerializeObject(DataToDelete), Encoding.UTF8, "application/json");
                                HttpResponseMessage responsez = await client.PostAsync(urlz, contentz);

                            }
                            if (extraparam == 1)
                            {
                                await Navigation.PushAsync(new EmpWiseProdDetail());
                            }
                            else
                            {
                                string urlx = BaseLink + durl + "CreateOp";
                                var clientx = new HttpClient();
                                clientx.BaseAddress = new Uri(urlx);
                                clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                                HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                                var resultx = await responsex.Content.ReadAsStringAsync();
                                var Md = JsonConvert.DeserializeObject(resultx);
                                if (Md != null)
                                {
                                    await Navigation.PushAsync(new EmpWiseProdDetail());
                                }
                            }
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
