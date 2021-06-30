using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class TaskDetailData
    {
        private string id = null;
        public string Id
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChangedx();
                }
            }
        }

        private string cardtype = null;
        public string CardTypeIcon
        {
            get
            {
                return cardtype;
            }
            set
            {
                if (cardtype != value)
                {
                    cardtype = value;
                    OnPropertyChanged3();
                }
            }
        }

        private string backstart = null;

        public string DueDateFilter { get; set; }
        public string BackgroundGradientStart
        {
            get { return backstart; }
            set
            {
                if (backstart != value)
                {
                    backstart = value;
                    OnPropertyChanged4();

                }
            }
        }

        private string backend = null;

        public string BackgroundGradientEnd
        {
            get
            {
                return backend;
            }
            set
            {
                if (backend != value)
                {
                    backend = value;
                    OnPropertyChanged5();
                }
            }
        }

        private string taskdes = null;
        public string TaskDescription
        {
            get { return taskdes; }
            set
            {
                if (taskdes != value)
                {
                    taskdes = value;
                    OnPropertyChanged7();
                }
            }
        }

        private string currentst = null;
        public string CurrentStatus
        {
            get { return currentst; }
            set
            {
                if (currentst != value)
                {
                    currentst = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string duedate = null;
        public string DueDate
        {
            get { return duedate; }
            set
            {
                if (duedate != value)
                {
                    duedate = value;
                    OnPropertyChanged9();
                }
            }
        }
   
        private string taskt = null;
        public string TaskType
        {
            get { return taskt; }
            set
            {
                if (taskt != value)
                {
                    taskt = value;
                    OnPropertyChanged8();
                }
            }
        }
        public string IsRead { get; set; }
        public string isDone { get; set; }
        public string TaskPriority { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }

        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string id = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(id));
        }
        protected void OnPropertyChanged6([CallerMemberName] string currentst = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(currentst));
        }
        protected void OnPropertyChanged7([CallerMemberName] string taskdes = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(taskdes));
        }

        protected void OnPropertyChanged8([CallerMemberName] string taskt = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(taskt));
        }
        protected void OnPropertyChanged9([CallerMemberName] string duedate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(duedate));
        }

        
    }
}
