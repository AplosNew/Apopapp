using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Essentials;
using System.Net.Http;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Views;

namespace EssentialUIKit.ViewModels
{

    [Preserve(AllMembers = true)]
    public class LoginPageViewModel : LoginViewModel
    {

        private string password;

        private string userid;
        public LoginPageViewModel()
        {

            BackToPage = new Command(async () => {
                await Application.Current.MainPage.Navigation.PushAsync(new AuthPage());
            });

        }

        public string Password
        {
            get
            {
                return this.password;
            }

            set
            {
                if (this.password == value)
                {
                    return;
                }

                this.password = value;
                this.NotifyPropertyChanged();
            }
        }

        public string UserID
        {
            get
            {
                return this.userid;
            }

            set
            {
                if (this.userid == value)
                {
                    return;
                }

                this.userid = value;
                this.NotifyPropertyChanged();
            }
        }

        public ICommand BackToPage { get; private set; }

    }
}