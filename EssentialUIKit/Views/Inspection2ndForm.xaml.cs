using EssentialUIKit.Controls;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Border;
using Syncfusion.XForms.Buttons;
using Syncfusion.XForms.ComboBox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Flurl.Http;
using EssentialUIKit.Models;
using Xamarin.Forms.Xaml;
using Syncfusion.SfPicker.XForms;
using SQLite;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net;
using Xamarin.Essentials;
using Plugin.Connectivity;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{

    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Inspection2ndForm : ContentPage
    {

        StackLayout stack1 = new StackLayout { Spacing = 0, Padding = new Thickness(16, 24) };
        SfButton button, Savebutton, sub, add;
        string MajMin, DefectId, SkillId, ZoneId, RespersonId,BaseLink,InspUrl;
        string CompanyGpId, StatusId, NoOfDef, Remarks, DefectiveUnit;
        public SQLiteConnection conn;
        int i = 0, j = 0;
        SfComboBox dropdown5 = new SfComboBox();
        BorderlessEntry ent3 = new BorderlessEntry(), ent2 = new BorderlessEntry();
        List<QMSInspection> DataToSave = new List<QMSInspection>();
        List<QMSInspectionChild> ChildData = new List<QMSInspectionChild>();


        public Inspection2ndForm(List<QMSInspection> models)
        {

            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<UserInfo>();
            conn.CreateTable<AuthModel>();


            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = ID.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            InspUrl = "/api/QMSInspection/";

            sub = new SfButton();
            sub.Clicked += Submit_Clicked;
            sub.Text = "Submit";
            sub.Margin = new Thickness(0, 24, 0, 0);
            sub.WidthRequest = 180;
            sub.HeightRequest = 40;
            sub.CornerRadius = 20;
            sub.FontSize = 16;
            sub.BorderWidth = 0;
            sub.BackgroundColor = Color.White;
            sub.TextColor = Color.Black;
            sub.VerticalTextAlignment = TextAlignment.Center;

            var seconds = TimeSpan.FromSeconds(3);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            add = new SfButton();
            add.Clicked += Load_function;
            add.Text = "ADD";
            add.Margin = new Thickness(0, 24, 0, 0);
            add.WidthRequest = 180;
            add.BackgroundColor = Color.White;
            add.TextColor = Color.Black;
            add.HeightRequest = 40;
            add.CornerRadius = 20;
            add.FontSize = 16;
            add.BorderWidth = 0;
            add.VerticalTextAlignment = TextAlignment.Center;

            OuterStack.Children.Add(add);
            OuterStack.Children.Add(sub);

            DataToSave = models;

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
        async void Load_function(object sender, EventArgs e)
        {
            OuterStack.Children.Remove(add);
            OuterStack.Children.Remove(sub);
            StackLayout stack = new StackLayout { Spacing = 0, Padding = new Thickness(16, 24) };

            Label label1 = new Label
            {
                Text = "Defect *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label2 = new Label
            {
                Text = "Zone *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label3 = new Label
            {
                Text = "Major/Minor *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label4 = new Label
            {
                Text = "Skill Master *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label5 = new Label
            {
                Text = "Defect Responsible Person *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label6 = new Label
            {
                Text = "No of Defect *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            SfBorder border1 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border2 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border3 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border4 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border5 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border6 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };


            SfComboBox dropdown1 = new SfComboBox();
            SfComboBox dropdown2 = new SfComboBox();
            SfComboBox dropdown3 = new SfComboBox();
            SfComboBox dropdown4 = new SfComboBox();


            //Defect

            dropdown1.Watermark = "Choose Defect";
            string url = BaseLink + InspUrl + "Getdefectmasterlist";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown1.DataSource = data;
            dropdown1.DisplayMemberPath = "Text";
            dropdown1.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown1.SelectionChanged += Defect_select;
            dropdown1.Margin = new Thickness(8, 3, 0, -3);
            dropdown1.HeightRequest = 40;
            dropdown1.TextSize = 16;
            DropDownButtonSettings settings = new DropDownButtonSettings();
            dropdown1.ShowBorder = true;
            var dropdownlabel1 = new Label();
            dropdownlabel1.VerticalTextAlignment = TextAlignment.Center;
            dropdownlabel1.HorizontalTextAlignment = TextAlignment.Center;
            dropdownlabel1.FontSize = 25;
            settings.View = dropdownlabel1;
            dropdown1.DropDownButtonSettings = settings;
            border1.Content = dropdown1;

            // Zone

            dropdown2.Watermark = "Choose Zone";
            string url1 = BaseLink + InspUrl + "Getdefectzonelist";
            var datax = await url1.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown2.DataSource = datax;
            dropdown2.DisplayMemberPath = "Text";
            dropdown2.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown2.SelectionChanged += Zone_select;
            dropdown2.Margin = new Thickness(8, 3, 0, -3);
            dropdown2.HeightRequest = 40;
            dropdown2.TextSize = 16;
            dropdown2.ShowBorder = true;
            settings.View = dropdownlabel1;
            dropdown2.DropDownButtonSettings = settings;
            border2.Content = dropdown2;

            //Major Minor

            dropdown3.Watermark = "Choose ";
            List<String> majmin = new List<String>();
            majmin.Add("Major");
            majmin.Add("Minor");
            dropdown3.DataSource = majmin;
            dropdown3.SelectionChanged += MajMin_select;
            dropdown3.Margin = new Thickness(8, 3, 0, -3);
            dropdown3.HeightRequest = 40;
            dropdown3.TextSize = 16;
            dropdown3.ShowBorder = true;
            settings.View = dropdownlabel1;
            dropdown3.DropDownButtonSettings = settings;
            border3.Content = dropdown3;

            //Skill Master

            dropdown4.Watermark = "Choose Skill Master";
            string url2 = BaseLink + InspUrl+ "Getskilllist";
            var datay = await url2.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown4.DataSource = datay;
            dropdown4.DisplayMemberPath = "Text";
            dropdown4.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown4.SelectionChanged += Skill_select;
            dropdown4.Margin = new Thickness(8, 3, 0, -3);
            dropdown4.HeightRequest = 40;
            dropdown4.TextSize = 16;
            dropdown4.ShowBorder = true;
            settings.View = dropdownlabel1;
            dropdown4.DropDownButtonSettings = settings;
            border4.Content = dropdown4;



            //Defect Responsible Person
            SfAutoComplete autoComplete = new SfAutoComplete()
            {
                Watermark = "Search Person",
                AutoCompleteMode = AutoCompleteMode.SuggestAppend

            };


            string url3 = BaseLink + InspUrl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
            var dataz = await url3.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            autoComplete.DataSource = dataz;
            autoComplete.DisplayMemberPath = "Text";
            autoComplete.Margin = new Thickness(8, 3, 0, -3);
            autoComplete.SelectionChanged += respicker_select;
            autoComplete.HeightRequest = 40;
            autoComplete.TextSize = 16;
            autoComplete.ShowBorder = true;
            border5.Content = autoComplete;

            //No Of Defect
            var ent = new BorderlessEntry();
            ent.BindingContext = new Binding("NoOfDefect");
            ent.Placeholder = "0";
            ent.Keyboard = Keyboard.Numeric;
            ent.FontSize = 16;
            ent.TextColor = Color.Black;
            ent.HeightRequest = 40;
            ent.TextChanged += Defect_change;
            border6.Content = ent;

            //Delete Button
            button = new SfButton();
            button.CommandParameter = stack;
            button.Clicked += Delete_Clicked;
            button.Text = "Delete";
            button.Margin = new Thickness(0, 24, 0, 0);
            button.WidthRequest = 200;
            button.HeightRequest = 40;
            button.CornerRadius = 20;
            button.FontSize = 16;
            button.BorderWidth = 0;
            button.VerticalTextAlignment = TextAlignment.Center;



            stack.Children.Add(label1);
            stack.Children.Add(border1);
            stack.Children.Add(label2);
            stack.Children.Add(border2);
            stack.Children.Add(label3);
            stack.Children.Add(border3);
            stack.Children.Add(label6);
            stack.Children.Add(border6);
            stack.Children.Add(label4);
            stack.Children.Add(border4);
            stack.Children.Add(label5);
            stack.Children.Add(border5);
            stack.Children.Add(button);

            OuterStack.Children.Add(stack);
            OuterStack.Children.Add(add);
            OuterStack.Children.Add(sub);

            i = i + 1;
            CheckerFuncn();
        }

        void CheckerFuncn()
        {
            if (MajMin != null && ZoneId != null && RespersonId != null && DefectId != null && NoOfDef != null && SkillId != null)
            {
                InspChildFuncn();
            }

        }

        void InspChildFuncn()
        {
            j = j + 1;
            var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            string UserName = Info.SingleOrDefault();

            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }

            var inspchild = new QMSInspectionChild();
            inspchild.AddedDate = DateTime.Now.ToString();
            inspchild.UpdatedDate = DateTime.Now.ToString();
            inspchild.AddedFromIP = Ip.ToString();
            inspchild.UpdatedFromIP = Ip.ToString();
            inspchild.AddedBy = UserName;
            inspchild.UpdatedBy = UserName;
            inspchild.DefectResponsiblePersonId = RespersonId;
            inspchild.SkillId = SkillId;
            inspchild.QMSDefectZoneId = ZoneId;
            inspchild.QMSDefectMasterId = DefectId;
            inspchild.MajorMinor = MajMin;
            inspchild.NoOfDefect = NoOfDef;

            ChildData.Add(inspchild);

        }

        void Defect_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            NoOfDef = newText;
        }
    
        private void respicker_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            SfAutoComplete autoComplete = sender as SfAutoComplete;
            var selected = (MyClass)autoComplete.SelectedItem;
            var Id = selected.Value;
            RespersonId = Id;
        }

        private void Defect_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown1 = sender as SfComboBox;
            var selected = (MyClass)dropdown1.SelectedItem;
            var Id = selected.Value;
            DefectId = Id;
        }

        private void Zone_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown2 = sender as SfComboBox;
            var selected = (MyClass)dropdown2.SelectedItem;
            var Id = selected.Value;
            ZoneId = Id;
        }

        private void Skill_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown4 = sender as SfComboBox;
            var selected = (MyClass)dropdown4.SelectedItem;
            var Id = selected.Value;
            SkillId = Id;
        }

        private void MajMin_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown3 = sender as SfComboBox;
            var selected = dropdown3.SelectedItem;
            var val = selected.ToString();
            MajMin = val;
        }

        private async void Submit_Clicked(object sender, EventArgs e)
        {
            BorderlessEntry ent = sender as BorderlessEntry;

            Label label7 = new Label
            {
                Text = "No of Defective Unit *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label8 = new Label
            {
                Text = "Status *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label9 = new Label
            {
                Text = "Remarks",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            SfBorder border7 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border8 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };
            SfBorder border9 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };



            //No of Defective Unit

            ent2.BindingContext = new Binding("NoOfDefectiveUnit");
            ent2.Keyboard = Keyboard.Numeric;
            ent2.FontSize = 16;
            ent2.TextColor = Color.Black;
            ent2.HeightRequest = 40;
            ent2.TextChanged += NoOfDef_change;
            border7.Content = ent2;


            //Status
            dropdown5 = new SfComboBox();
            dropdown5.Watermark = "Choose Status";
            string url = BaseLink+InspUrl+ "GetStatusList";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown5.DataSource = data;
            dropdown5.DisplayMemberPath = "Text";
            dropdown5.SelectionChanged += Status_select;
            dropdown5.Margin = new Thickness(8, 3, 0, -3);
            dropdown5.HeightRequest = 40;
            DropDownButtonSettings settings = new DropDownButtonSettings();
            dropdown5.ShowBorder = true;
            var dropdownlabel1 = new Label();
            dropdownlabel1.VerticalTextAlignment = TextAlignment.Center;
            dropdownlabel1.HorizontalTextAlignment = TextAlignment.Center;
            dropdownlabel1.FontSize = 25;
            settings.View = dropdownlabel1;
            dropdown5.DropDownButtonSettings = settings;
            border8.Content = dropdown5;

            //Remarks 
            ent3.BindingContext = new Binding("Remarks");
            ent3.FontSize = 16;
            ent3.TextColor = Color.Black;
            ent3.HeightRequest = 40;
            ent3.TextChanged += remark_change;
            border9.Content = ent3;


            sub.IsVisible = false;

            //Save Button
            Savebutton = new SfButton();
            Savebutton.Clicked += Save_Clicked;
            Savebutton.Text = "Save";
            Savebutton.Margin = new Thickness(0, 24, 0, 0);
            Savebutton.WidthRequest = 200;
            Savebutton.HeightRequest = 40;
            Savebutton.CornerRadius = 20;
            Savebutton.FontSize = 16;
            Savebutton.BorderWidth = 0;
            Savebutton.VerticalTextAlignment = TextAlignment.Center;

            stack1.Children.Add(label7); stack1.Children.Add(border7);
            stack1.Children.Add(label8); stack1.Children.Add(border8);
            stack1.Children.Add(label9); stack1.Children.Add(border9);
            stack1.Children.Remove(sub);

            stack1.Children.Add(Savebutton);

            OuterStack.Children.Add(stack1);


        }
        void remark_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;
        }

        void NoOfDef_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            DefectiveUnit = newText;
        }

        private void Status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown5 = sender as SfComboBox;
            var selected = (MyClass)dropdown5.SelectedItem;
            var Id = selected.Value;
            StatusId = Id;
        }

        protected void Delete_Clicked(object sender, EventArgs e)
        {
            var btn = (SfButton)sender;
            var stack = (StackLayout)btn.CommandParameter;
            OuterStack.Children.Remove(stack);

        }

        private async void Save_Clicked(object sender, EventArgs e)
        {
            DataToSave[0].Remarks = Remarks;
            DataToSave[0].NoOfDefectiveUnit = DefectiveUnit;
            DataToSave[0].StatusId = StatusId;

            if (i != j)
            {
                InspChildFuncn();
            }
            if (DefectId != null && ZoneId != null && MajMin != null && SkillId != null && RespersonId != null && NoOfDef != null)
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {

                    try
                    {
                        string url = BaseLink + InspUrl  + "Create";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);

                        var result = await response.Content.ReadAsStringAsync();
                        var MasterId = JsonConvert.DeserializeObject(result);

                        if (MasterId != null)
                        {
                            string urlx = BaseLink + "/api/Ins/MasterId/" + MasterId;
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(ChildData),
                            Encoding.UTF8, "application/json");
                            

                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var value = responsex.StatusCode;
                         //   var resultx = await response.Content.ReadAsStringAsync();
                            if (responsex.IsSuccessStatusCode)
                            {
                                await Navigation.PushAsync(new InspectionDetailsForm());
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Alert", "Something Wrong has Happened", "Ok");
                        throw (ex);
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
            else
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Alert", "Add Atleast 1 Transaction", "Ok");
                });
            }
        }
    }
}
