using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace EssentialUIKit.Models
{    
    public class VisitorModel
    {
        #region Fixed Fields
        public string AddedBy { get; set; }
        public DateTime AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedFromIP { get; set; }
        #endregion

        #region Other Fields
        public string param { get; set; }
        public string VehicleNo { get; set; }
        public string VisitorLocation { get; set; }
        public string Id { get; set; }
        public string CardNo { get; set; }
        public string Purpose { get; set; }
        public string Remarks { get; set; }
        public string ExpectedDate { get; set; }
        public string ExpectedTime { get; set; }
        public string InDate { get; set; }
        public string InTime { get; set; }
        public string OutDate { get; set; }
        public string OutTime { get; set; }
        public string VisitorType { get; set; }
        public string VisitorCategory { get; set; }
        public string VisitorName { get; set; }
        public string MobileNo { get; set; }
        public string ToMeet { get; set; }
        public string NoOfPerson { get; set; }
        public string InDone { get; set; }
        public string OutDone { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }

        #endregion
    }

    public class ExpectedVisitorModel
    {
        private string vname = null;
        public string VisitorName
        {
            get { return vname; }
            set
            {
                if (vname != value)
                {
                    vname = value;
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

        private string exptime = null;
        public string ExpectedTime
        {
            get { return exptime; }
            set
            {
                if (exptime != value)
                {
                    exptime = value;
                    OnPropertyChangedy();
                }
            }
        }
            
        private string catg = null;
        public string VisitorCategory
        {
            get { return catg; }
            set
            {
                if (catg != value)
                {
                    catg = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string type = null;
        public string VisitorType
        {
            get { return type; }
            set
            {
                if (type != value)
                {
                    type = value;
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
        protected void OnPropertyChangedx([CallerMemberName] string vname = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(vname));
        }
        protected void OnPropertyChangedy([CallerMemberName] string exptime = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(exptime));
        }

        protected void OnPropertyChanged6([CallerMemberName] string catg = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(catg));
        }
     
        protected void OnPropertyChanged8([CallerMemberName] string type = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(type));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
    }

    public class DataGridVisitorVerification
    {
        #region Variables
        private string category;
        private string tomeet;
        private string name;
        private string type;
        private string purp;
        private string id;
        private string desg;
        private string dep;
        #endregion

        #region Objects
        public string VisitorCategory
        {
            get { return category; }
            set { this.category = value; }
        }
        public string Department
        {
            get { return dep; }
            set { this.dep = value; }
        }
        public string Designation
        {
            get { return desg; }
            set { this.desg = value; }
        }

        public string VisitorName
        {
            get { return name; }
            set { this.name = value; }
        }

        public string VisitorType
        {
            get { return type; }
            set { this.type = value; }
        }

        public string ToMeet
        {
            get { return tomeet; }
            set { this.tomeet = value; }
        }
        public string Purpose
        {
            get { return purp; }
            set { this.purp = value; }
        }
        public string Id
        {
            get { return id; }
            set { this.id = value; }
        }
        
       
        #endregion

        #region Constructor
        public DataGridVisitorVerification(string category, string name, string tomeet, string type, string purp, string id,string desg,string dep)
        {
            this.VisitorCategory = category;
            this.VisitorName = name;
            this.ToMeet = tomeet;
            this.VisitorType = type;
            this.Id = id;
            this.Purpose = purp;
            this.Designation = desg;
            this.Department = dep;
        }
        #endregion
    }

    public class DataGridVisitorVerificationOutScreen
    {
        #region Variables
        private string category;
        private string tomeet;
        private string name;
        private string type;
        private string purp;
        private string id;
        private string desg;
        private string dep;
        private string intime;
        private string indate;
        #endregion

        #region Objects
        public string VisitorCategory
        {
            get { return category; }
            set { this.category = value; }
        }
        public string Department
        {
            get { return dep; }
            set { this.dep = value; }
        }
        public string Designation
        {
            get { return desg; }
            set { this.desg = value; }
        }

        public string VisitorName
        {
            get { return name; }
            set { this.name = value; }
        }

        public string VisitorType
        {
            get { return type; }
            set { this.type = value; }
        }

        public string ToMeet
        {
            get { return tomeet; }
            set { this.tomeet = value; }
        }
        public string Purpose
        {
            get { return purp; }
            set { this.purp = value; }
        }
        public string Id
        {
            get { return id; }
            set { this.id = value; }
        }
        public string InDate
        {
            get { return indate; }
            set { this.indate = value; }
        }
        public string InTime
        {
            get { return intime; }
            set { this.intime = value; }
        }

        #endregion

        #region Constructor
        public DataGridVisitorVerificationOutScreen(string category, string name, string tomeet, string type, string purp, string id, string desg, string dep,string intime,string indate)
        {
            this.VisitorCategory = category;
            this.VisitorName = name;
            this.ToMeet = tomeet;
            this.VisitorType = type;
            this.Id = id;
            this.Purpose = purp;
            this.Designation = desg;
            this.Department = dep;
            this.InTime = intime;
            this.InDate = indate;
        }
        #endregion
    }
}
