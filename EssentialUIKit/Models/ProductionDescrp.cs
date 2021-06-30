using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class ProductionDescrp:INotifyPropertyChanged
    {
             
        public string AddedBy
        {
            get { return add; }
            set
            {
                if (add != value)
                {
                    add = value;
                    OnPropertyChanged1();
                }
            }
        }

        public string Time
        {
            get { return time; }
            set
            {
                if (time != value)
                {
                    time = value;
                    OnPropertyChanged2();
                }
            }
        }

        public string Buyer 
        {
            get { return buyer; }
            set
            {
                if (buyer != value)
                {
                    buyer = value;
                    OnPropertyChanged4();
                }
            }
        }

        public string Quantity
        {
            get { return qty; }
            set
            {
                if (qty != value)
                {
                    qty = value;
                    OnPropertyChanged3();
                }
            }
        }

        private string time = null;
        private string buyer = null;
        private string add = null;
        private string qty = null;
        private string soid = null;
        private string poid = null;
        public string SalesOrderId
        {
            get
            {
                return soid;
            }
            set
            {
                if(soid!=value)
                {
                    soid = value;
                    OnPropertyChanged7();
                }
            }

        }
        public string ProductionOrderId
        {
            get
            {
                return poid;
            }
            set
            {
                if (poid != value)
                {
                    poid = value;
                    OnPropertyChanged8();
                }
            }

        }

        public string ResponsiblePerson { get; set; }
        private string shift = null;
        public string ProductionShift { 
            get 
            { 
                return shift;
            }
            set
            {
                if (shift != value)
                { 
                    shift = value;
                    OnPropertyChanged5();
                }
            }
        }

        private string process = null;
        public string Process
        {
            get { return process; }
            set
            {
                if (process != value)
                {
                    process = value;
                    OnPropertyChanged6();
                }
            }
        }

        public string Id { get; set; }
        public string WorkCenter { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged1([CallerMemberName] string add = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(add));
        }
        protected void OnPropertyChanged2([CallerMemberName] string time = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(time));
        }
        protected void OnPropertyChanged3([CallerMemberName] string qty = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(qty));
        }
        protected void OnPropertyChanged4([CallerMemberName] string buyer = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(buyer));
        }
        protected void OnPropertyChanged5([CallerMemberName] string shift = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(shift));
        }
        protected void OnPropertyChanged6([CallerMemberName] string process = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(process));
        }
        protected void OnPropertyChanged7([CallerMemberName] string soid = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(soid));
        }
        protected void OnPropertyChanged8([CallerMemberName] string poid = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(poid));
        }

    }
}
