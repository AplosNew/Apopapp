using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using EssentialUIKit.Models;
using EssentialUIKit.Views;
using Flurl.Http;
using Newtonsoft.Json;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        public SQLiteConnection conn;
        private string newMessage,Md,EmpId; 
        List<TaskCommentsData> DataToSavey = new List<TaskCommentsData>();
        string BaseLink;
        private ObservableCollection<MyClass> chatMessageInfo = new ObservableCollection<MyClass>();

        public ChatViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<MasterIdFetchTable>();
            var ID = (from y in conn.Table<MasterIdFetchTable>() select y.MasterId).ToList();
            Md = ID.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            this.SendCommand = new Command(this.SendClicked);
            this.GenerateMessageInfo();
        }
        public Command SendCommand { get; set; }

        private async void SendClicked(object obj)
        {
            if (!string.IsNullOrWhiteSpace(this.NewMessage))
            {
                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                if (Ip != null)
                {
                    Ip.ToString();
                }
                var tak = new TaskCommentsData(); 
                tak.AddedBy = EmpId;
                tak.AddedFromIP = Ip.ToString();
                tak.AddedBy = EmpId;
                tak.CreatedById = EmpId;
                tak.CommentText = this.NewMessage;
                tak.TaskManagerMasterId = Md;
                DataToSavey.Add(tak);
            }

            try
            {
                string url = BaseLink + "/api/Com/MId/" + Md;
                var client = new HttpClient();
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSavey), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();
                var Mdx = JsonConvert.DeserializeObject(result);
                if (Mdx.Equals("true"))
                {
                    this.ChatMessageInfo = null;
                    this.NewMessage = null;
                    DataToSavey.Clear();
                    GenerateMessageInfo();
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public ObservableCollection<MyClass> ChatMessageInfo
        {
            get
            {
                return this.chatMessageInfo;
            }
            set
            {
                this.chatMessageInfo = value;
                this.NotifyPropertyChanged();
            }
        }
        public string NewMessage
        {
            get
            {
                return this.newMessage;
            }

            set
            {
                this.newMessage = value;
                this.NotifyPropertyChanged();
            }
        }

        public Command BackCommand { get; set; }

        private async void GenerateMessageInfo()
        {
            try {
                this.NewMessage = null;
                string url = BaseLink + "/api/MyTask/GetComments?Md=" + Md;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data != null)
                {
                    this.ChatMessageInfo = new ObservableCollection<MyClass>();
                    {
                        int counter = 0;
                        foreach (MyClass chat in data)
                        {
                            if (counter % 2 == 0)
                            {
                                this.ChatMessageInfo.Add(new MyClass()
                                {
                                    Time = chat.CreatedTime.Split(' ')[1] + " " + chat.CreatedTime.Split(' ')[2],
                                    Message = chat.CommentText,
                                    IsReceived = true,

                                });
                            }

                            else
                            {
                                this.ChatMessageInfo.Add(new MyClass()
                                {
                                    Time = chat.CreatedTime.Split(' ')[1] + " " + chat.CreatedTime.Split(' ')[2],
                                    Message = chat.CommentText,
                                    IsReceived = false,

                                });
                            }
                            counter++;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }

        }
    }
}
