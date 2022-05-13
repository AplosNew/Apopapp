using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class EmployeeData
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

        public event PropertyChangedEventHandler PropertyChanged;

        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeStatus { get; set; }

        private string empcode = null;
        public string EmployeeCode
        {
            get { return empcode; }
            set
            {
                if (empcode != value)
                {
                    empcode = value;
                    OnPropertyChangedy();
                }
            }
        }

        private string date = null;
        public string Date
        {
            get { return date; }
            set
            {
                if (date != value)
                {
                    date = value;
                    OnPropertyChanged7();
                }
            }
        }
        public string Amount { get; set; }
        public string BillOtherReferenceNo { get; set; }

        public string Time { get; set; }
        public string ShiftId { get; set; }
        public string Shift { get; set; }
       
        private string service = null;
        public string Service
        {
            get { return service; }
            set
            {
                if (service != value)
                {
                    service = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string category = null;
        public string Category
        {
            get { return category; }
            set
            {
                if (category != value)
                {
                    category = value;
                    OnPropertyChanged8();
                }
            }
        }

        public string EmployeeServiceCategoryId { get; set; }
        public string Chargeable { get; set; }
       
        public string IsProcessed { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Quantity { get; set; }
        public string Particulars { get; set; }                           
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string id = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(id));
        }
        protected void OnPropertyChangedy([CallerMemberName] string empcode = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(empcode));
        }
        protected void OnPropertyChanged6([CallerMemberName] string service = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(service));
        }
        protected void OnPropertyChanged7([CallerMemberName] string date = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(date));
        }

        protected void OnPropertyChanged8([CallerMemberName] string category = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(category));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }

    }

    public class EmployeeFeedBackModel 
    {
      
        public string Id { get; set; }
        public string EmpSystemId { get; set; }
        public string Date { get; set; }
        public string ReasoningId { get; set; }
        public string Action { get; set; }
        public string Remarks { get; set; }

        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

    }

}
