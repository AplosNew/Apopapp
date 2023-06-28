using Rg.Plugins.Popup.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rg.Plugins.Popup.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Flurl.Http;
using EssentialUIKit.Models;
using SQLite;
using Plugin.Connectivity;
using static EssentialUIKit.Models.EmpOTInfo;
using System.Net;
using Xamarin.Essentials;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProductionCalculate : Rg.Plugins.Popup.Pages.PopupPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, productionparameterid, ProductionserviceID, ip;
        string SD, p100, Eff, Sped, Prodshould, tp, nospindel, hank, wrap, prodactuall, Dmin, actuallEff, utiliz, allowmanpower, prodcapcity, workhr;
        List<ProcessServiceParameter> DataToSave = new List<ProcessServiceParameter>();
        public ProductionCalculate(string processid, string productionid)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            #region parameter save
            conn.CreateTable<ProcessServiceParameterSave>();
            var x = (from a in conn.Table<ProcessServiceParameterSave>() select a.SandardName).ToList();
            string sandardname = x.SingleOrDefault();

            var b = (from a in conn.Table<ProcessServiceParameterSave>() select a.Production100).ToList();
            string production100 = b.SingleOrDefault();

            var c = (from a in conn.Table<ProcessServiceParameterSave>() select a.Efficiency).ToList();
            string efficiency = c.SingleOrDefault();

            var d = (from a in conn.Table<ProcessServiceParameterSave>() select a.Speed).ToList();
            string speed = d.SingleOrDefault();

            var e = (from a in conn.Table<ProcessServiceParameterSave>() select a.ProductionShouldBe).ToList();
            string productionShouldBe = e.SingleOrDefault();

            var f = (from a in conn.Table<ProcessServiceParameterSave>() select a.TPI).ToList();
            string tPI = f.SingleOrDefault();

            var g = (from a in conn.Table<ProcessServiceParameterSave>() select a.NoOfSpindle).ToList();
            string noOfSpindle = g.SingleOrDefault();

            var h = (from a in conn.Table<ProcessServiceParameterSave>() select a.MachineHank).ToList();
            string machineHank = h.SingleOrDefault();

            var i = (from a in conn.Table<ProcessServiceParameterSave>() select a.Wrapping).ToList();
            string wrapping = i.SingleOrDefault();

            var j = (from a in conn.Table<ProcessServiceParameterSave>() select a.ProductionActual).ToList();
            string productionActual = j.SingleOrDefault();

            var k = (from a in conn.Table<ProcessServiceParameterSave>() select a.ActualEfficiency).ToList();
            string actualEfficiency = k.SingleOrDefault();

            var l = (from a in conn.Table<ProcessServiceParameterSave>() select a.DetentionInMin).ToList();
            string detentionInMin = l.SingleOrDefault();

            var m = (from a in conn.Table<ProcessServiceParameterSave>() select a.Utilization).ToList();
            string utilization = m.SingleOrDefault();

            var n = (from a in conn.Table<ProcessServiceParameterSave>() select a.AllottedManpower).ToList();
            string allottedManpower = n.SingleOrDefault();

            var o = (from a in conn.Table<ProcessServiceParameterSave>() select a.ProdCapacityPerManpower).ToList();
            string prodCapacityPerManpower = o.SingleOrDefault();

            var p = (from a in conn.Table<ProcessServiceParameterSave>() select a.WorkingHours).ToList();
            string workingHours = p.SingleOrDefault();

            if (sandardname != null || production100 != null
                || efficiency != null || speed != null || productionShouldBe != null || tPI != null || noOfSpindle != null
                || machineHank != null || wrapping != null || productionActual != null || detentionInMin != null || actualEfficiency != null
                || utilization != null || allottedManpower != null || prodCapacityPerManpower != null || workingHours != null)
            {
                standardtext.Text = sandardname;
                SD = sandardname;
                production100text.Text = production100;
                p100 = production100;
                efficencytext.Text = efficiency;
                Eff = efficiency;
                speedtext.Text = speed;
                Sped = speed;
                productionshouidbetext.Text = productionShouldBe;
                Prodshould = productionShouldBe;
                tpitext.Text = tPI;
                tp = tPI;
                spindletext.Text = noOfSpindle;
                nospindel = noOfSpindle;
                machinehanktext.Text = machineHank;
                hank = machineHank;
                wrappingtext.Text = wrapping;
                wrap = wrapping;
                productionactualtext.Text = productionActual;
                prodactuall = productionActual;
                detentiontext.Text = detentionInMin;
                Dmin = detentionInMin;
                actualefficencytext.Text = actualEfficiency;
                actuallEff = actualEfficiency;
                utilizationtext.Text = utilization;
                utiliz = utilization;
                allottedtext.Text = allottedManpower;
                allowmanpower = allottedManpower;
                prodcapacitytext.Text = prodCapacityPerManpower;
                prodcapcity = prodCapacityPerManpower;
                workinghourtext.Text = workingHours;
                workhr = workingHours;
            }
            #endregion parameter save
            #region parameter Text change
            standardtext.TextChanged += sandardnameChange;
            production100text.TextChanged += production100Change;
            efficencytext.TextChanged += efficiencyChange;
            speedtext.TextChanged += speedChange;
            productionshouidbetext.TextChanged += productionShouldBeChange;
            tpitext.TextChanged += tPIChange;
            spindletext.TextChanged += noOfSpindleChange;
            machinehanktext.TextChanged += machineHankChange;
            wrappingtext.TextChanged += wrappingChange;
            productionactualtext.TextChanged += productionActualChange;
            detentiontext.TextChanged += detentionInMinChange;
            actualefficencytext.TextChanged += actualEfficiencyChange;
            utilizationtext.TextChanged += utilizationChange;
            allottedtext.TextChanged += allottedManpowerChange;
            prodcapacitytext.TextChanged += prodCapacityPerManpowerChange;
            workinghourtext.TextChanged += workingHoursChange;
            #endregion parameter Text change
            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();
            ProductionserviceID = productionid;
            callproductionparameter(processid);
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

        #region textchange
        void sandardnameChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            SD = newText;
        }
        void production100Change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            p100 = newText;
        }
        void efficiencyChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Eff = newText;
        }
        void speedChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Sped = newText;
        }
        void productionShouldBeChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Prodshould = newText;
        }
        void tPIChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            tp = newText;
        }
        void noOfSpindleChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            nospindel = newText;
        }
        void machineHankChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            hank = newText;
        }
        void wrappingChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            wrap = newText;
        }
        void productionActualChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            prodactuall = newText;
        }
        void detentionInMinChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Dmin = newText;
        }
        void actualEfficiencyChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            actuallEff = newText;
        }
        void utilizationChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            utiliz = newText;
        }
        void allottedManpowerChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            allowmanpower = newText;
        }
        void prodCapacityPerManpowerChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            prodcapcity = newText;
        }
        void workingHoursChange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            workhr = newText;
        }
        #endregion textchange

        async void callproductionparameter(string processid)
        {
            string url11 = BaseLink + "/api/DetentionAPI/GetProductionParameterId?ProcessId=" + processid;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
            foreach (var item in data11)
            {
                if (item.Value != null)
                {
                    productionparameterid = item.Value.ToString();
                    callparameter(productionparameterid);
                }
            }
        }

        async void callparameter(string parameterid)
        {
            string url = BaseLink + "/api/DetentionAPI/GetProductionParameter?ParameterId=" + parameterid;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].Name == "SandardName")
                        {
                            standardname.IsVisible = true;
                        }
                        if (x[i].Name == "Production @100%")
                        {
                            production100.IsVisible = true;
                        }
                        if (x[i].Name == "Efficiency")
                        {
                            efficency.IsVisible = true;
                        }
                        if (x[i].Name == "Speed")
                        {
                            speed.IsVisible = true;
                        }

                        if (x[i].Name == "Production- Should Be")
                        {
                            productionshouldbe.IsVisible = true;
                        }

                        if (x[i].Name == "TPI")
                        {
                            tpi.IsVisible = true;
                        }

                        if (x[i].Name == "No. Of Spindle")
                        {
                            noofspindle.IsVisible = true;
                        }

                        if (x[i].Name == "Machine Hank")
                        {
                            machinehank.IsVisible = true;
                        }

                        if (x[i].Name == "Wrapping")
                        {
                            wrapping.IsVisible = true;
                        }

                        if (x[i].Name == "Production- Actual")
                        {
                            productionactual.IsVisible = true;
                        }
                        if (x[i].Name == "Detention (Min)")
                        {
                            detentionmin.IsVisible = true;
                        }
                        if (x[i].Name == "Actual Efficiency")
                        {
                            actualefficency.IsVisible = true;
                        }
                        if (x[i].Name == "Utilization")
                        {
                            utilization.IsVisible = true;
                        }
                        if (x[i].Name == "Allotted Manpower")
                        {
                            allottedmanpower.IsVisible = true;
                        }
                        if (x[i].Name == "Prod. Capacity Per Manpower")
                        {
                            prodcapacity.IsVisible = true;
                        }
                        if (x[i].Name == "Working Hours")
                        {
                            workinghour.IsVisible = true;
                        }
                    }
                }
                // callPopAlert();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        private async void Close_Clicked(object sender, EventArgs e)
        {
            await PopupNavigation.Instance.PopAsync(false);
        }

        /* public void OnAnimationStarted(bool isPopAnimation)
         {
             // optional code here   
         }


         public void OnAnimationFinished(bool isPopAnimation)
         {
             // optional code here   
         }


         protected override bool OnBackButtonPressed()
         {
             // Return true if you don't want to close this popup page when a back button is pressed
             System.Diagnostics.Process.GetCurrentProcess().Close();
             return false;
         }

         // Invoked when background is clicked
         protected override bool OnBackgroundClicked()
         {
             // Return false if you don't want to close this popup page when a background of the popup page is clicked

             return false;
         }*/

        void LoadData()
        {
            var scan = new ProcessServiceParameter();
            scan.ProductionServiceId = ProductionserviceID;
            if (standardname.IsVisible == true)
            {
                scan.StandardName = SD;
            }
            if (production100.IsVisible == true)
            {
                scan.Production100 = p100;
            }
            if (efficency.IsVisible == true)
            {
                scan.Efficiency = Eff;
            }
            if (speed.IsVisible == true)
            {
                scan.Speed = Sped;
            }

            if (productionshouldbe.IsVisible == true)
            {
                scan.ProductionShouldBe = Prodshould;
            }

            if (tpi.IsVisible == true)
            {
                scan.TPI = tp;
            }

            if (noofspindle.IsVisible == true)
            {
                scan.NoOfSpindle = nospindel;
            }

            if (machinehank.IsVisible == true)
            {
                scan.MachineHank = hank;
            }

            if (wrapping.IsVisible == true)
            {
                scan.Wrapping = wrap;
            }

            if (productionactual.IsVisible == true)
            {
                scan.ProductionActual = prodactuall;
            }
            if (detentionmin.IsVisible == true)
            {
                scan.DetentionInMin = Dmin;
            }
            if (actualefficency.IsVisible == true)
            {
                scan.ActualEfficiency = actuallEff;
            }
            if (utilization.IsVisible == true)
            {
                scan.Utilization = utiliz;
            }
            if (allottedmanpower.IsVisible == true)
            {
                scan.AllottedManpower = allowmanpower;
            }
            if (prodcapacity.IsVisible == true)
            {
                scan.ProdCapacityPerManpower = prodcapcity;
            }
            if (workinghour.IsVisible == true)
            {
                scan.WorkingHours = workhr;
            }

            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            DataToSave.Add(scan);
        }
        
        void loadsvaedata()
        {
           
            var xy = (from y in conn.Table<ProcessServiceParameterSave>() select y.Id).ToList();
            ProcessServiceParameterSave scan = new ProcessServiceParameterSave();
            if (xy.Count() == 0)
            {
                if (standardname.IsVisible == true)
                {
                    scan.SandardName = SD;
                }
                if (production100.IsVisible == true)
                {
                    scan.Production100 = p100;
                }
                if (efficency.IsVisible == true)
                {
                    scan.Efficiency = Eff;
                }
                if (speed.IsVisible == true)
                {
                    scan.Speed = Sped;
                }

                if (productionshouldbe.IsVisible == true)
                {
                    scan.ProductionShouldBe = Prodshould;
                }

                if (tpi.IsVisible == true)
                {
                    scan.TPI = tp;
                }

                if (noofspindle.IsVisible == true)
                {
                    scan.NoOfSpindle = nospindel;
                }

                if (machinehank.IsVisible == true)
                {
                    scan.MachineHank = hank;
                }

                if (wrapping.IsVisible == true)
                {
                    scan.Wrapping = wrap;
                }

                if (productionactual.IsVisible == true)
                {
                    scan.ProductionActual = prodactuall;
                }
                if (detentionmin.IsVisible == true)
                {
                    scan.DetentionInMin = Dmin;
                }
                if (actualefficency.IsVisible == true)
                {
                    scan.ActualEfficiency = actuallEff;
                }
                if (utilization.IsVisible == true)
                {
                    scan.Utilization = utiliz;
                }
                if (allottedmanpower.IsVisible == true)
                {
                    scan.AllottedManpower = allowmanpower;
                }
                if (prodcapacity.IsVisible == true)
                {
                    scan.ProdCapacityPerManpower = prodcapcity;
                }
                if (workinghour.IsVisible == true)
                {
                    scan.WorkingHours = workhr;
                }
                conn.Insert(scan);
            }
            else
            {
                Int64 id = xy.SingleOrDefault();
                scan.Id = id;
                if (standardname.IsVisible == true)
                {
                    scan.SandardName = SD;
                }
                if (production100.IsVisible == true)
                {
                    scan.Production100 = p100;
                }
                if (efficency.IsVisible == true)
                {
                    scan.Efficiency = Eff;
                }
                if (speed.IsVisible == true)
                {
                    scan.Speed = Sped;
                }

                if (productionshouldbe.IsVisible == true)
                {
                    scan.ProductionShouldBe = Prodshould;
                }

                if (tpi.IsVisible == true)
                {
                    scan.TPI = tp;
                }

                if (noofspindle.IsVisible == true)
                {
                    scan.NoOfSpindle = nospindel;
                }

                if (machinehank.IsVisible == true)
                {
                    scan.MachineHank = hank;
                }

                if (wrapping.IsVisible == true)
                {
                    scan.Wrapping = wrap;
                }

                if (productionactual.IsVisible == true)
                {
                    scan.ProductionActual = prodactuall;
                }
                if (detentionmin.IsVisible == true)
                {
                    scan.DetentionInMin = Dmin;
                }
                if (actualefficency.IsVisible == true)
                {
                    scan.ActualEfficiency = actuallEff;
                }
                if (utilization.IsVisible == true)
                {
                    scan.Utilization = utiliz;
                }
                if (allottedmanpower.IsVisible == true)
                {
                    scan.AllottedManpower = allowmanpower;
                }
                if (prodcapacity.IsVisible == true)
                {
                    scan.ProdCapacityPerManpower = prodcapcity;
                }
                if (workinghour.IsVisible == true)
                {
                    scan.WorkingHours = workhr;
                }
                conn.Update(scan);
            }
        }

        private async void CloseBtn_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                LoadData();
                
                string urlx = BaseLink + "/api/DetentionAPI/PostProductionServiceParameter";
                var clientx = new HttpClient();
                clientx.BaseAddress = new Uri(urlx);
                clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                var resultx = await responsex.Content.ReadAsStringAsync();
                var Md = JsonConvert.DeserializeObject(resultx);
                if (Md.ToString().Contains("1"))
                {
                    DataToSave.Clear();
                    loadsvaedata();
                    Device.BeginInvokeOnMainThread(() =>
                         {
                             DisplayAlert("Save", "Data Save Successfully", "OK");
                         });
                    await PopupNavigation.Instance.PopAsync(false);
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