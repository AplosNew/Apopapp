using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
   public class EmpDescpModel
    {
        public string Id { get; set; }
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
        public string SOId
        {
            get { return so; }
            set
            {
                if (so != value)
                {
                    so = value;
                    OnPropertyChanged5();
                }
            }
        }

        public string POId
        {
            get { return pr; }
            set
            {
                if (pr != value)
                {
                    pr = value;
                    OnPropertyChanged6();
                }
            }
        }
        public string Operation
        {
            get { return op; }
            set
            {
                if (op != value)
                {
                    op = value;
                    OnPropertyChanged1();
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
        public string Employee
        {
            get { return emp; }
            set
            {
                if (emp != value)
                {
                    emp = value;
                    OnPropertyChanged7();
                }
            }
        }
        

        private string emp = null;
        private string time = null;
        private string buyer = null;
        private string qty = null;
        private string op = null;
        private string so = null;
        private string pr = null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged2([CallerMemberName] string time = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(time));
        }
        protected void OnPropertyChanged1([CallerMemberName] string op = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(op));
        }
        protected void OnPropertyChanged3([CallerMemberName] string qty = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(qty));
        }
        protected void OnPropertyChanged4([CallerMemberName] string buyer = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(buyer));
        }
        protected void OnPropertyChanged5([CallerMemberName] string so = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(so));
        }
        protected void OnPropertyChanged6([CallerMemberName] string pr = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(pr));
        }
        protected void OnPropertyChanged7([CallerMemberName] string emp = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(emp));
        }

    }
}
