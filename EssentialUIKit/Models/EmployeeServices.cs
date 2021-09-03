using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class EmployeeServices
    {
        public string Id { get; set; }
        public string Shift { get; set; }
        public string BillOtherReferenceNo { get; set; }
        public string Amount { get; set; }
        public string AddedDate { get; set; }
        public string Quantity { get; set; }
        public string SelectionMode { get; set; }
        public string Particulars { get; set; }
        public string AddedBy { get; set; }
        public string Service { get; set; }
        public string Category { get; set; }
        public string Form { get; set; }
       
        public string UOM { get; set; }
    }
    public class AttndData
    {
        private string empid = null;
        public string EmpSystemID
        {
            get { return empid; }
            set
            {
                if (empid != value)
                {
                    empid = value;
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
        public string Date { get; set; }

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


        private string workdate = null;
        public string WorkDate
        {
            get { return workdate; }
            set
            {
                if (workdate != value)
                {
                    workdate = value;
                    OnPropertyChangedy();
                }
            }
        }

        private string Intime = null;
        public string InTime
        {
            get { return Intime; }
            set
            {
                if (Intime != value)
                {
                    Intime = value;
                    OnPropertyChanged7();
                }
            }
        }

        private string outTime = null;
        public string OutTime
        {
            get { return outTime; }
            set
            {
                if (outTime != value)
                {
                    outTime = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string Daystatus = null;
        public string DayStatus
        {
            get { return Daystatus; }
            set
            {
                if (Daystatus != value)
                {
                    Daystatus = value;
                    OnPropertyChanged8();
                }
            }
        }
      

       
        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string empid = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(empid));
        }
        protected void OnPropertyChangedy([CallerMemberName] string workdate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(workdate));
        }
       
        protected void OnPropertyChanged6([CallerMemberName] string outTime = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(outTime));
        }
        protected void OnPropertyChanged7([CallerMemberName] string Intime = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Intime));
        }

        protected void OnPropertyChanged8([CallerMemberName] string Daystatus = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Daystatus));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
        

    }
    public class AttdnRawDataFromApp
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string PDate { get; set; }
        public string InTime { get; set; }
        public string InTimeUI { get; set; }
        public string OutTime { get; set; }
        public string OutTimeUI { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string LatitudeOUT { get; set; }
        public string LongitudeOUT { get; set; }
        public string Remarks { get; set; }
        public string RemarksOUT { get; set; }
        public string INLocationDesc { get; set; }
        public string OutLocationDesc { get; set; }
        public string AttndType { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsLocked { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string PlantId { get; set; }

    }
      

}
