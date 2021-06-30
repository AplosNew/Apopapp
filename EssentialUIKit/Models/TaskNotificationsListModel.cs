using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Models
{
    
    [Preserve(AllMembers = true)]
    public class TaskNotificationsListModel : INotifyPropertyChanged
    {     
        private bool isRead;
        public string TaskType { get; set; }
        public string CommentText { get; set; }
        public string CommentedBy { get; set; }
        public string CommentCreatedTime { get; set; }
        public string Id { get; set; }
        public string UserName { get; set; }
        public string BackgroundColor { get; set; }            
        public string Description { get; set; }  
        public string AuthorizationType { get; set; }
        public string CurrentStatus { get; set; }
        public string TaskPriority { get; set; }
        public string TaskDescription { get; set; }
        public string Detail { get; set; }       
        public string TaskID { get; set; }
        public string Time { get; set; }
        public bool IsRead
        {
            get { return isRead; }
            set
            {
                isRead = value;
                this.NotifyPropertyChanged();
            }
        }

       public event PropertyChangedEventHandler PropertyChanged;

        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
