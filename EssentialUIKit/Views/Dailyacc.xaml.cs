using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Dailyacc : ContentPage
    {
        public SQLiteConnection conn;
        int Count = 0;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, ResponsiblePersonID;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date , BankId, BankMasterId;
        string Remarks, Remarks1, Remarks2, Remarks3, Remarks4, Remarks5, Remarks6, Remarks7, Remarks8;
        string BankId1, BankId2, BankId3, BankId4, BankId5, BankId6, BankId7, BankId8;
        string Date1, Date2, Date3, Date4, Date5, Date6, Date7, Date8;
        string Closingbalence, Closingbalence1, Closingbalence2, Closingbalence3, Closingbalence4, Closingbalence5, Closingbalence6, Closingbalence7, Closingbalence8;
        string BankMasterId1, BankMasterId2, BankMasterId3, BankMasterId4, BankMasterId5, BankMasterId6, BankMasterId7, BankMasterId8;
        string CategoryId, SubCategoryId;

        List<AccountBalence> DataToSave = new List<AccountBalence>();
        public Dailyacc()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MMM-dd");

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            callCategory();
            #region datetime
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry.Time = DateTime.Now.TimeOfDay;

            Date1 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry1.Time = DateTime.Now.TimeOfDay;

            Date2 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry2.Time = DateTime.Now.TimeOfDay;

            Date3 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry3.Time = DateTime.Now.TimeOfDay;

            Date4 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry4.Time = DateTime.Now.TimeOfDay;

            Date5 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry5.Time = DateTime.Now.TimeOfDay;

            Date6 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry6.Time = DateTime.Now.TimeOfDay;

            Date7 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry7.Time = DateTime.Now.TimeOfDay;

            Date8 = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry8.Time = DateTime.Now.TimeOfDay;

            #endregion datetime

            RemarksEntry.TextChanged += Remarks_Change;
            RemarksEntry1.TextChanged += Remarks1_Change;
            RemarksEntry2.TextChanged += Remarks2_Change;
            RemarksEntry3.TextChanged += Remarks3_Change;
            RemarksEntry4.TextChanged += Remarks4_Change;
            RemarksEntry5.TextChanged += Remarks5_Change;
            RemarksEntry6.TextChanged += Remarks6_Change;
            RemarksEntry7.TextChanged += Remarks7_Change;
            RemarksEntry8.TextChanged += Remarks8_Change;


            ClosingbalenceEntry.TextChanged += Closingbalence_Change;
            ClosingbalenceEntry1.TextChanged += Closingbalence1_Change;
            ClosingbalenceEntry2.TextChanged += Closingbalence2_Change;
            ClosingbalenceEntry3.TextChanged += Closingbalence3_Change;
            ClosingbalenceEntry4.TextChanged += Closingbalence4_Change;
            ClosingbalenceEntry5.TextChanged += Closingbalence5_Change;
            ClosingbalenceEntry6.TextChanged += Closingbalence6_Change;
            ClosingbalenceEntry7.TextChanged += Closingbalence7_Change;
            ClosingbalenceEntry8.TextChanged += Closingbalence8_Change;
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


        async void callCategory()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankCategory";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();

                CategoryPicker.DataSource = data;
                CategoryPicker.DisplayMemberPath = "Name";
                CategoryPicker.SelectionChanged += Category2_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Category2_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)CategoryPicker.SelectedItem;
            CategoryId = selected.Value;
            callSubCategory();
        }

        async void callSubCategory()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankSubCategory";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();

                SubCategoryPicker.DataSource = data;
                SubCategoryPicker.DisplayMemberPath = "Name";
                SubCategoryPicker.SelectionChanged += SubCategory2_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void SubCategory2_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)SubCategoryPicker.SelectedItem;
            SubCategoryId = selected.Value;
            CallBank();
        }

        async void CallBank()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankName?categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                BankPicker.DataSource = data;
                BankPicker.DisplayMemberPath = "Name";
                BankPicker.SelectionChanged += Bank_item_select;

                BankPicker1.DataSource = data;
                BankPicker1.DisplayMemberPath = "Name";
                BankPicker1.SelectionChanged += Bank1_item_select;

                BankPicker2.DataSource = data;
                BankPicker2.DisplayMemberPath = "Name";
                BankPicker2.SelectionChanged += Bank2_item_select;

                BankPicker3.DataSource = data;
                BankPicker3.DisplayMemberPath = "Name";
                BankPicker3.SelectionChanged += Bank3_item_select;

                BankPicker4.DataSource = data;
                BankPicker4.DisplayMemberPath = "Name";
                BankPicker4.SelectionChanged += Bank4_item_select;

                BankPicker5.DataSource = data;
                BankPicker5.DisplayMemberPath = "Name";
                BankPicker5.SelectionChanged += Bank5_item_select;

                BankPicker6.DataSource = data;
                BankPicker6.DisplayMemberPath = "Name";
                BankPicker6.SelectionChanged += Bank6_item_select;

                BankPicker7.DataSource = data;
                BankPicker7.DisplayMemberPath = "Name";
                BankPicker7.SelectionChanged += Bank7_item_select;

                BankPicker8.DataSource = data;
                BankPicker8.DisplayMemberPath = "Name";
                BankPicker8.SelectionChanged += Bank8_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Bank_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker.SelectedItem;
            BankId = selected.Value;
            CallAccountNo(BankId);
        }

        private void Bank1_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker1.SelectedItem;
            BankId1 = selected.Value;
            CallAccountNo1(BankId1);
        }

        private void Bank2_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker2.SelectedItem;
            BankId2 = selected.Value;
            CallAccountNo2(BankId2);
        }

        private void Bank3_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker3.SelectedItem;
            BankId3 = selected.Value;
            CallAccountNo3(BankId3);
        }

        private void Bank4_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker4.SelectedItem;
            BankId4 = selected.Value;
            CallAccountNo4(BankId4);
        }

        private void Bank5_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker5.SelectedItem;
            BankId5 = selected.Value;
            CallAccountNo5(BankId5);
        }

        private void Bank6_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker6.SelectedItem;
            BankId6 = selected.Value;
            CallAccountNo6(BankId6);
        }

        private void Bank7_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker7.SelectedItem;
            BankId7 = selected.Value;
            CallAccountNo7(BankId7);
        }

        private void Bank8_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)BankPicker8.SelectedItem;
            BankId8 = selected.Value;
            CallAccountNo8(BankId8);
        }

        async void CallAccountNo(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                AccountPicker.DataSource = data;
                AccountPicker.DisplayMemberPath = "Name";
                AccountPicker.SelectionChanged += Account_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo1(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               
                AccountPicker1.DataSource = data;
                AccountPicker1.DisplayMemberPath = "Name";
                AccountPicker1.SelectionChanged += Account1_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo2(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                
                AccountPicker2.DataSource = data;
                AccountPicker2.DisplayMemberPath = "Name";
                AccountPicker2.SelectionChanged += Account2_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo3(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                
                AccountPicker3.DataSource = data;
                AccountPicker3.DisplayMemberPath = "Name";
                AccountPicker3.SelectionChanged += Account3_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo4(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               
                AccountPicker4.DataSource = data;
                AccountPicker4.DisplayMemberPath = "Name";
                AccountPicker4.SelectionChanged += Account4_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo5(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               
                AccountPicker5.DataSource = data;
                AccountPicker5.DisplayMemberPath = "Name";
                AccountPicker5.SelectionChanged += Account5_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo6(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                
                AccountPicker6.DataSource = data;
                AccountPicker6.DisplayMemberPath = "Name";
                AccountPicker6.SelectionChanged += Account6_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo7(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               
                AccountPicker7.DataSource = data;
                AccountPicker7.DisplayMemberPath = "Name";
                AccountPicker7.SelectionChanged += Account7_item_select;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallAccountNo8(string bankId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetBankAccount?bankId=" + bankId + "&categoryId=" + CategoryId + "&subcategoryId=" + SubCategoryId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               
                AccountPicker8.DataSource = data;
                AccountPicker8.DisplayMemberPath = "Name";
                AccountPicker8.SelectionChanged += Account8_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Account_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker.SelectedItem;
            BankMasterId = selected.Value;
        }

        private void Account1_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker1.SelectedItem;
            BankMasterId1 = selected.Value;
        }


        private void Account2_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker2.SelectedItem;
            BankMasterId2 = selected.Value;
        }


        private void Account3_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker3.SelectedItem;
            BankMasterId3 = selected.Value;
        }


        private void Account4_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker4.SelectedItem;
            BankMasterId4 = selected.Value;
        }


        private void Account5_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker5.SelectedItem;
            BankMasterId5 = selected.Value;
        }


        private void Account6_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker6.SelectedItem;
            BankMasterId6 = selected.Value;
        }


        private void Account7_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker7.SelectedItem;
            BankMasterId7 = selected.Value;
        }


        private void Account8_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)AccountPicker8.SelectedItem;
            BankMasterId8 = selected.Value;
        }

       

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry1_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date1 = e.OldDate.ToString("yyyy-MM-dd");
            Date1 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry2_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date2 = e.OldDate.ToString("yyyy-MM-dd");
            Date2 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry3_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date3 = e.OldDate.ToString("yyyy-MM-dd");
            Date3 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry4_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date4 = e.OldDate.ToString("yyyy-MM-dd");
            Date4 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry5_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date5 = e.OldDate.ToString("yyyy-MM-dd");
            Date5 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry6_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date6 = e.OldDate.ToString("yyyy-MM-dd");
            Date6 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry7_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date7 = e.OldDate.ToString("yyyy-MM-dd");
            Date7 = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void DateEntry8_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date8 = e.OldDate.ToString("yyyy-MM-dd");
            Date8 = e.NewDate.ToString("yyyy-MM-dd");
        }


        #region closing balence
        void Closingbalence_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence = newText;
        }
        void Closingbalence1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence1 = newText;
        }
        void Closingbalence2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence2 = newText;
        }
        void Closingbalence3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence3 = newText;
        }
        void Closingbalence4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence4 = newText;
        }
        void Closingbalence5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence5 = newText;
        }
        void Closingbalence6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence6 = newText;
        }
        void Closingbalence7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence7 = newText;
        }
        void Closingbalence8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Closingbalence8 = newText;
        }
        #endregion closing balence

        #region Remarks
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        void Remarks1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks1 = newText;
        }
        void Remarks2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks2 = newText;
        }
        void Remarks3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks3 = newText;
        }
        void Remarks4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks4 = newText;
        }
        void Remarks5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks5 = newText;
        }
        void Remarks6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks6 = newText;
        }
        void Remarks7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks7 = newText;
        }
        void Remarks8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks8 = newText;
        }
        #endregion Remarks



        void LoadData()
        {

            #region Data To Save
            if (Closingbalence != null && BankMasterId != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId;
                    scan.ClosingDate = Date + " " + TimeEntry.Time.ToString(@"hh\:mm\:ss");
                    scan.ClosingBalence = Closingbalence;
                    scan.Remarks = Remarks;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence1 != null && BankMasterId1 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId1;
                    scan.ClosingDate = Date1 + " " + TimeEntry1.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence1;
                    scan.Remarks = Remarks1;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence2 != null && BankMasterId2 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId2;
                    scan.ClosingDate = Date2 + " " + TimeEntry2.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence2;
                    scan.Remarks = Remarks2;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence3 != null && BankMasterId3 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId3;
                    scan.ClosingDate = Date3 + " " + TimeEntry3.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence3;
                    scan.Remarks = Remarks3;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence4 != null && BankMasterId4 != null)
            {
                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId4;
                    scan.ClosingDate = Date4 + " " + TimeEntry4.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence4;
                    scan.Remarks = Remarks4;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence5 != null && BankMasterId5 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId5;
                    scan.ClosingDate = Date5 + " " + TimeEntry5.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence5;
                    scan.Remarks = Remarks5;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence6 != null && BankMasterId6 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId6;
                    scan.ClosingDate = Date6 + " " + TimeEntry6.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence6;
                    scan.Remarks = Remarks6;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence7 != null && BankMasterId7 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId7;
                    scan.ClosingDate = Date7 + " " + TimeEntry7.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence7;
                    scan.Remarks = Remarks7;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (Closingbalence8 != null && BankMasterId8 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new AccountBalence();
                    scan.BankMasterId = BankMasterId8;
                    scan.ClosingDate = Date8 + " " + TimeEntry8.Time.ToString(@"hh\:mm");
                    scan.ClosingBalence = Closingbalence8;
                    scan.Remarks = Remarks8;

                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            #endregion Data To Save

        }

        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Closingbalence != null && BankMasterId != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostDailyAccountClosing";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Convert.ToInt32(Md) > 0)
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new Transection());
                            submit.IsEnabled = false;
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            submit.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        submit.IsEnabled = true;
                    });
                }
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    submit.IsEnabled = true;
                });
            }
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            Count++;

            if (Count == 1)
            {
                frame1.IsVisible = true;
                layout1.IsVisible = true;
            }

            if (Count == 2)
            {
                frame2.IsVisible = true;
                layout2.IsVisible = true;
            }

            if (Count == 3)
            {
                frame3.IsVisible = true;
                layout3.IsVisible = true;
            }

            if (Count == 4)
            {
                frame4.IsVisible = true;
                layout4.IsVisible = true;
            }

            if (Count == 5)
            {
                frame5.IsVisible = true;
                layout5.IsVisible = true;
            }

            if (Count == 6)
            {
                frame6.IsVisible = true;
                layout6.IsVisible = true;
            }

            if (Count == 7)
            {
                frame7.IsVisible = true;
                layout7.IsVisible = true;
            }

            if (Count == 8)
            {
                frame8.IsVisible = true;
                layout8.IsVisible = true;
            }



        }

    }
}