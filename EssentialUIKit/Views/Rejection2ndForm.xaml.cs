using EssentialUIKit.Controls;
using Syncfusion.XForms.Border;
using Syncfusion.XForms.Buttons;
using Syncfusion.XForms.ComboBox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Flurl.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Collections;
using System.Net.Http;
using Newtonsoft.Json;
using EssentialUIKit.Models;
using System.Net.Http.Headers;
using SQLite;
using System.Net;
using Xamarin.Essentials;
using Plugin.Connectivity;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Rejection2ndForm : ContentPage
    {
        StackLayout stack1 = new StackLayout { Spacing = 0, Padding = new Thickness(16, 24) };
        SfButton button, Savebutton, add, sub;
        public SQLiteConnection conn;
        string NoOfPcs, RepairablePcs;
        BorderlessEntry ent, ent2, ent3;
        string SKUId, GradeId, DefectId, Remarks;
        int i = 0, j = 0;
        string BaseLink,RejUrl;


        List<QMSRejection> DataToSave = new List<QMSRejection>();
        List<QMSRejectionChild> ChildData = new List<QMSRejectionChild>();


        public Rejection2ndForm(List<QMSRejection> models,string BL)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<UserInfo>();
            BaseLink = BL;
            RejUrl = "/api/QMSRejection/";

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

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            add = new SfButton();
            add.Clicked += Load_Function;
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
        async void Load_Function(object sender, EventArgs e)
        {
            StackLayout stack = new StackLayout { Spacing = 0, Padding = new Thickness(16, 24) };

            OuterStack.Children.Remove(add);
            OuterStack.Children.Remove(sub);

            Label label1 = new Label
            {
                Text = "SKU *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label2 = new Label
            {
                Text = "Defect *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label3 = new Label
            {
                Text = "Grade *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label4 = new Label
            {
                Text = "No of Pcs *",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };

            Label label5 = new Label
            {
                Text = "Repairable Pcs *",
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


            SfComboBox dropdown1 = new SfComboBox();
            SfComboBox dropdown2 = new SfComboBox();
            SfComboBox dropdown3 = new SfComboBox();

            // SKU

            dropdown1.Watermark = "Choose SKU";
            string url =BaseLink+ RejUrl+ "GetSKUList";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown1.DataSource = data;
            dropdown1.DisplayMemberPath = "Text";
            dropdown1.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown1.SelectionChanged += SKU_select;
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


            // Grades

            dropdown2.Watermark = "Choose Grade";
            string urlx = BaseLink+RejUrl + "GetGradeList";
            var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown2.DataSource = datax;
            dropdown2.DisplayMemberPath = "Text";
            dropdown2.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown2.SelectionChanged += Grade_select;
            dropdown2.Margin = new Thickness(8, 3, 0, -3);
            dropdown2.HeightRequest = 40;
            dropdown2.TextSize = 16;
            dropdown2.ShowBorder = true;
            settings.View = dropdownlabel1;
            dropdown2.DropDownButtonSettings = settings;
            border3.Content = dropdown2;

            // Defect

            dropdown3.Watermark = "Choose Defect";
            string urly = BaseLink + RejUrl + "GetDefectMasterList";
            var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            dropdown3.DataSource = datay;
            dropdown3.DisplayMemberPath = "Text";
            dropdown3.VerticalOptions = LayoutOptions.CenterAndExpand;
            dropdown3.SelectionChanged += Defect_select;
            dropdown3.Margin = new Thickness(8, 3, 0, -3);
            dropdown3.HeightRequest = 40;
            dropdown3.TextSize = 16;
            dropdown3.ShowBorder = true;
            settings.View = dropdownlabel1;
            dropdown3.DropDownButtonSettings = settings;
            border2.Content = dropdown3;


            // Delete Button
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

            // NO of Pcs
            ent = new BorderlessEntry();
            ent.BindingContext = new Binding("NoOfPcs");
            ent.Placeholder = "0";
            ent.Keyboard = Keyboard.Numeric;
            ent.FontSize = 16;
            ent.TextChanged += Nopcschange;
            ent.TextColor = Color.Black;
            ent.HeightRequest = 40;
            border4.Content = ent;

            // repairable pcs
            ent2 = new BorderlessEntry();
            ent2.BindingContext = new Binding("RepairablePcs");
            ent2.Placeholder = "0";
            ent2.Keyboard = Keyboard.Numeric;
            ent2.FontSize = 16;
            ent2.TextColor = Color.Black;
            ent2.TextChanged += Reppcs_change;
            ent2.HeightRequest = 40;
            border5.Content = ent2;

            stack.Children.Add(label1);
            stack.Children.Add(border1);
            stack.Children.Add(label2);
            stack.Children.Add(border2);
            stack.Children.Add(label3);
            stack.Children.Add(border3);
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
            if (NoOfPcs != null && RepairablePcs != null && GradeId != null && DefectId != null && SKUId != null)
            {
                RejChildFuncn();
            }

        }
        void Nopcschange(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            NoOfPcs = newText;
        }

        void Reppcs_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            RepairablePcs = newText;
        }

        void RejChildFuncn()
        {
            j = j + 1;
            var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            string UserName = Info.SingleOrDefault();

            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }

            var rejChild = new QMSRejectionChild();
            rejChild.StockKeepingUnitId = SKUId;
            rejChild.QMSDefectMasterId = DefectId;
            rejChild.GradeMasterId = GradeId;
            rejChild.RepairablePics = RepairablePcs;
            rejChild.NoOfPics = NoOfPcs;
            rejChild.AddedDate = DateTime.Now.ToString();
            rejChild.AddedFromIP = Ip.ToString();
            rejChild.UpdatedBy = UserName;
            rejChild.UpdatedDate = DateTime.Now.ToString();
            rejChild.UpdatedFromIP = Ip.ToString();
            rejChild.AddedBy = UserName;

            ChildData.Add(rejChild);
        }

        private void SKU_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown1 = sender as SfComboBox;
            var selected = (MyClass)dropdown1.SelectedItem;
            var Id = selected.Value;
            SKUId = Id;
        }

        private void Grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown2 = sender as SfComboBox;
            var selected = (MyClass)dropdown2.SelectedItem;
            var Id = selected.Value;
            GradeId = Id;
        }

        private void Defect_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            SfComboBox dropdown3 = sender as SfComboBox;
            var selected = (MyClass)dropdown3.SelectedItem;
            var Id = selected.Value;
            DefectId = Id;
        }

        private void Delete_Clicked(object sender, EventArgs e)
        {
            var btn = (SfButton)sender;
            var stack = (StackLayout)btn.CommandParameter;
            OuterStack.Children.Remove(stack);
        }

        private void Submit_Clicked(object sender, EventArgs e)
        {

            Label label6 = new Label
            {
                Text = "Remarks",
                FontFamily = "{StaticResource Montserrat-Medium}",
                FontSize = 12,
                HeightRequest = 18,
                Margin = new Thickness(0, 24, 0, 4),
                TextColor = Color.Black
            };
            SfBorder border6 = new SfBorder { CornerRadius = 12, BorderWidth = 1, BorderColor = Color.Gray, BackgroundColor = Color.White };

            ent3 = new BorderlessEntry();
            ent3.BindingContext = new Binding("Remarks");
            ent3.FontSize = 16;
            ent3.TextColor = Color.Black;
            ent3.HeightRequest = 40;
            border6.Content = ent3;
            ent3.TextChanged += remark_change;

            sub.IsVisible = false;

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

            stack1.Children.Add(label6); stack1.Children.Add(border6);
            stack1.Children.Remove(sub); stack1.Children.Add(Savebutton);

            OuterStack.Children.Add(stack1);


        }


        void remark_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;
        }
        async void ChildApiCall(object MasterId)
        {
            string urlx = BaseLink + "/api/Rej/MasterId/" + MasterId;
            var clientx = new HttpClient();
            clientx.BaseAddress = new Uri(urlx);
            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
            StringContent contentx = new StringContent(JsonConvert.SerializeObject(ChildData),
            Encoding.UTF8, "application/json");

            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
          //  var resultx = await responsex.Content.ReadAsStringAsync();
            if (responsex.IsSuccessStatusCode) // resultx != null)
            {
                await Navigation.PushAsync(new RejectionDetailsForm());
            }

        }
        private async void Save_Clicked(object sender, EventArgs e)
        {
            if (i != j)
            {
                RejChildFuncn();
            }

            DataToSave[0].Remarks = Remarks;
            if (SKUId != null && DefectId != null && GradeId != null && NoOfPcs != null && RepairablePcs != null)
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {

                    try
                    {
                        string url = BaseLink + RejUrl + "Create";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);

                        var result = await response.Content.ReadAsStringAsync();
                        var MasterId = JsonConvert.DeserializeObject(result);

                        if (MasterId != null)
                        {
                            ChildApiCall(MasterId);
                        }
                    }

                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("Alert", "Something Wrong has Happened", "Ok");
                        });
                        throw ex;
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