using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
//using OpenTK;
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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Production2ndForm : ContentPage
    {
        string ProcessId, PlantId, WkCenterId, CompanyGpId, MentorId, BaseLink, Batch = "Null";
        string PersonId, CheckId, ProdQnty, productionLevel, EntityId, Grade, Remarks;
        string salesorderid, productionorderid, articleid, materialmasterid;
        string produrl, inspurl, ShiftId, UserName, ProName;
        public SQLiteConnection conn;

        List<ProductionSummary> DataToSave = new List<ProductionSummary>();
        public Production2ndForm()
        {
            InitializeComponent();

            produrl = "/api/ProductionSummary/";
            inspurl = "/api/QMSInspection/";
            conn = DependencyService.Get<Isqlite>().GetConnection();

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

            var Idd = (from y in conn.Table<ProdLevelModel>() select y.prodlevel).ToList();
            productionLevel = Idd.SingleOrDefault();

            ProcessLbl.Text = "Process:- " + ProName;

            if (productionLevel.Equals("ProductionOrder"))
            {
                OrderLabel.Text = "Production Order *";
            }
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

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
                CallWorkCenter();
                CallMentor();
                CallResperson();
                CallCheckedBy();
                ProducedQuantityEntry.TextChanged += prod_change;
                GradePicker.SelectionChanged += grade_select;
                RemarksEntry.TextChanged += remarks_change;
                BatchEntry.TextChanged += batch_change;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }

        }
        void prod_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            ProdQnty = newText;
        }

        void batch_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Batch = newText;
        }

        void remarks_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        async void CallFields()
        {
            try
            {
                if (productionLevel.Equals("ProductionOrder"))
                {
                    string url = BaseLink + "/api/ProductionSummary/GetPOFields?POId=" + productionorderid;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
                    var x = data.ToArray();
                    var y = x[0].Article;
                    var z = x[0].Material;
                    var m = x[0].BuyerReferenceNo;

                    ArticleEntry.Text = y;
                    MatEntry.Text = z;
                    BrefEntry.Text = m;
                }
                else
                {
                    string url = BaseLink + "/api/ProductionSummary/GetSOFields?SOId=" + salesorderid;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
                    var x = data.ToArray();
                    var y = x[0].Article;
                    var z = x[0].Material;
                    var m = x[0].BuyerReferenceNo;

                    ArticleEntry.Text = y;
                    MatEntry.Text = z;
                    BrefEntry.Text = m;
                }
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }

        }
        async void CallCustomer()
        {
            CallFields();
            try
            {
                if (productionLevel.Equals("ProductionOrder"))
                {
                    string url = BaseLink + "/api/ProductionSummary/GetPOCust?POId=" + productionorderid;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
                    if (data.Count > 0)
                    {
                        var x = data.ToArray();
                        var y = x[0].Customer;
                        CustomerEntry.Text = y;
                    }
                }
                else
                {
                    string url = BaseLink + "/api/ProductionSummary/GetSOCust?SOId=" + salesorderid;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
                    if (data.Count > 0)
                    {
                        var x = data.ToArray();
                        var y = x[0].Customer;
                        CustomerEntry.Text = y;
                    }
                }
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }
        async void CallMentor()
        {
            try
            {
                string url = BaseLink + inspurl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                Mentor.DataSource = data;
                Mentor.DisplayMemberPath = "Text";
                Mentor.Margin = new Thickness(8, 3, 0, -3);
                Mentor.SelectionChanged += Mentor_select;
                Mentor.HeightRequest = 40;
                Mentor.TextSize = 16;
                Mentor.ShowBorder = true;
                Mentor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Mentor_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)Mentor.SelectedItem;
            var Id = selected.Value;
            MentorId = Id;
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
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void ResPerson_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ResPerson.SelectedItem;
            var Id = selected.Value;
            PersonId = Id;
        }

        async void CallCheckedBy()
        {
            try
            {
                string url = BaseLink + inspurl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CheckedBy.DataSource = data;
                CheckedBy.DisplayMemberPath = "Text";
                CheckedBy.Margin = new Thickness(8, 3, 0, -3);
                CheckedBy.SelectionChanged += Checked_select;
                CheckedBy.HeightRequest = 40;
                CheckedBy.TextSize = 16;
                CheckedBy.ShowBorder = true;
                CheckedBy.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Checked_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CheckedBy.SelectedItem;
            var Id = selected.Value;
            CheckId = Id;
        }

        async void CallWorkCenter()
        {
            try
            {
                string Urlx = BaseLink + produrl + "GetWk?processID=" + ProcessId + "&&plantId=" + PlantId + "&EntityId=" + EntityId;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                WorkCenterPicker.DataSource = data;
                WorkCenterPicker.DisplayMemberPath = "Text";
                WorkCenterPicker.SelectionChanged += WkCenter_item_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void WkCenter_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)WorkCenterPicker.SelectedItem;
            WkCenterId = selected.Value;

            if (WkCenterId != null)
            {
                var urlx = BaseLink + produrl + "GetSOItem?entityid=" + EntityId + "&&workCenterMasterId=" + WkCenterId + "&processId=" + ProcessId + "&productionLevel=" + productionLevel;
                CallOrder(urlx);
            }
        }

        async void CallOrder(string urlx)
        {
            try
            {
                var data = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                OrderPicker.DataSource = data;
                if (productionLevel.Equals("ProductionOrder"))
                {
                    OrderPicker.DisplayMemberPath = "ProductionOrderId";
                }
                else if (productionLevel.Equals("SalesOrder"))
                {
                    OrderPicker.DisplayMemberPath = "SalesOrderId";
                }

                OrderPicker.Margin = new Thickness(8, 3, 0, -3);
                OrderPicker.SelectionChanged += order_select;
                OrderPicker.HeightRequest = 40;
                OrderPicker.TextSize = 16;
                OrderPicker.ShowBorder = true;
                OrderPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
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

            if (productionLevel.Equals("SalesOrder"))
            {
                salesorderid = sorderid;
                articleid = artclid;
                materialmasterid = mmasterid;
                productionorderid = porderid;

            }
            else if (productionLevel.Equals("ProductionOrder"))
            {
                productionorderid = porderid;

            }
            CustomerEntry.Text = string.Empty;
            ArticleEntry.Text = string.Empty;
            BrefEntry.Text = string.Empty;
            MatEntry.Text = string.Empty;

            CallCustomer();

        }

        private void grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = GradePicker.SelectedItem;
            Grade = selected.ToString();
        }

        private bool datafuncn()
        {
            if (!Regex.IsMatch(Batch, "^[a-zA-Z0-9/\b-]+$", RegexOptions.CultureInvariant))
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Enter valid BatchNo", "OK");
                });

            }

            else
            {
                if (Batch.FirstOrDefault() == '0' || Batch.FirstOrDefault().Equals(null))
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please Enter valid BatchNo", "OK");
                    });
                }
                else
                {
                    var prod = new ProductionSummary();

                    var Idm = (from y in conn.Table<EntityModel>() select y.ProductionDate).ToList();
                    string Date = Idm.SingleOrDefault();

                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

                    if (Ip != null)
                    {
                        Ip.ToString();
                    }

                    prod.AddedBy = UserName;
                    prod.AddedDate = DateTime.Now.ToString();
                    prod.AddedFromIP = Ip.ToString();
                    prod.PlantId = PlantId;
                    prod.ProcessId = ProcessId;
                    prod.EntityId = EntityId;
                    prod.ProductionDate = Date;
                    prod.ProductionShiftId = ShiftId;
                    prod.InTime = Date;
                    prod.OutTime = Date;
                    prod.MentorId = MentorId;
                    prod.CheckedBy = CheckId;
                    prod.ResponsiblePersonId = PersonId;
                    prod.Quantity = ProdQnty;
                    prod.WorkCenterMasterId = WkCenterId;
                    prod.ArticleId = articleid;
                    prod.SalesOrderId = salesorderid;
                    prod.ProductionOrderId = productionorderid;
                    prod.MaterialMasterId = materialmasterid;
                    prod.LotNumber = Batch;

                    prod.Remarks = Remarks;
                    prod.ProductionGrade = Grade;

                    DataToSave.Add(prod);
                    return true;
                }
            }
            return false;
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            bool x = datafuncn();
            if (x == true)
            {
                try
                {
                    var current = Connectivity.NetworkAccess;

                    if (current == NetworkAccess.Internet)
                    {

                        if (WorkCenterPicker.SelectedValue != null && GradePicker.SelectedValue != null && ProdQnty != null && OrderPicker.SelectedValue != null)
                        {
                            string url = BaseLink + produrl + "Create";

                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            var result = await response.Content.ReadAsStringAsync();

                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId != null)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", MasterId.ToString(), "OK");
                                });
                                await Navigation.PushAsync(new ProductionDetailsForm());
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

                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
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
        }
    
    }
}