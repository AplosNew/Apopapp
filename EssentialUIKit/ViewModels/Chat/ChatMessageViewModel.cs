using System;
using System.Collections.ObjectModel;
using EssentialUIKit.Models.Chat;
using EssentialUIKit.Views;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels.Chat
{
    
    [Preserve(AllMembers = true)]
    public class ChatMessageViewModel : BaseViewModel
    {
        private readonly string[] descriptions = { "Hi, can you tell me the specifications of the Dell Inspiron 5370 laptop?",
            " * Processor: Intel Core i5-8250U processor " +
            "\n" + " * OS: Pre-loaded Windows 10 with lifetime validity" +
            "\n" + " * Display: 13.3-inch FHD (1920 x 1080) LED display" +
            "\n" + " * Memory: 8GB DDR RAM with Intel UHD 620 Graphics" +
            "\n" + " * Battery: Lithium battery",
            "How much battery life does it have with wifi and without?",
            "Approximately 5 hours with wifi. About 7 hours without.",
        };

        private string newMessage;

        private string profileImage = App.BaseImageUrl + "ProfileImage3.png";

        private ObservableCollection<ChatMessage> chatMessageInfo = new ObservableCollection<ChatMessage>();
                
        public ChatMessageViewModel()
        {
            this.BackCommand = new Command(this.BackButtonClicked);
         
            this.GenerateMessageInfo();
        }

        public string ProfileImage
        {
            get
            {
                return this.profileImage;
            }

            set
            {
                this.profileImage = value;
                this.NotifyPropertyChanged();
            }
        }

        public ObservableCollection<ChatMessage> ChatMessageInfo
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
      
        public Command MenuCommand { get; set; }

        public Command BackCommand { get; set; }
        
       private void GenerateMessageInfo()
        {
            var currentTime = DateTime.Now;
            this.ChatMessageInfo = new ObservableCollection<ChatMessage>
            {
                new ChatMessage
                {
                    Message = this.descriptions[0],
                    Time = currentTime.AddMinutes(-2517),
                    IsReceived = true,
                },
                new ChatMessage
                {
                    Message = this.descriptions[1],
                    Time = currentTime.AddMinutes(-2408),
                },
                new ChatMessage
                {
                    ImagePath = App.BaseImageUrl + "Electronics.png",                    
                    Time = currentTime.AddMinutes(-2405),
                },
                new ChatMessage
                {
                    Message = this.descriptions[2],
                    Time = currentTime.AddMinutes(-1103),
                    IsReceived = true,
                },
                new ChatMessage
                {
                    Message = this.descriptions[3],
                    Time = currentTime.AddMinutes(-1006),
                },
            };
        }      

        private void SendClicked(object obj)
        {
            if (!string.IsNullOrWhiteSpace(this.NewMessage))
            {
                this.ChatMessageInfo.Add(new ChatMessage
                {
                    Message = this.NewMessage,
                    Time = DateTime.Now
                });
            }

            this.NewMessage = null;
        }
        private async void BackButtonClicked(object obj)
        {
            await Application.Current.MainPage.Navigation.PopAsync();

        }
    }
}
