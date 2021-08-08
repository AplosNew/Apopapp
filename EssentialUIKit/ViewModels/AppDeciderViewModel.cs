using Xamarin.Forms;
using System.Collections.ObjectModel;
using Syncfusion.XForms.Buttons;
using Xamarin.Forms.Internals;
using Model = EssentialUIKit.Models.Article;

namespace EssentialUIKit.ViewModels
{
    [Preserve(AllMembers = true)]
    public class AppDeciderViewModel : BaseViewModel
    {
        
        private Command<object> itemTappedCommand;

       public ObservableCollection<Model> Articles { get; set; }

        public Command<object> ItemTappedCommand
        {
            get
            {
                return this.itemTappedCommand ?? (this.itemTappedCommand = new Command<object>(this.NavigateToNextPage));
            }
        }             

        public AppDeciderViewModel()
        {

            this.BookmarkCommand = new Command(this.BookmarkButtonClicked);
            this.AddFavouriteCommand = new Command(this.FavouriteButtonClicked);
            this.ShareCommand = new Command(this.ShareButtonClicked);

            this.Articles = new ObservableCollection<Model>()
            {
                new Model
                {
                    Name = "MyApp",
                    Author = System.DateTime.Now.ToString("MMMM dd"),
                    Date = "Hi",
                    AverageReadingTime = "Hello",
                    ImagePath="MyApp", 
                    BookmarkedCount= 157,
                    FavouritesCount= 100,
                    SharedCount = 170
                },
                new Model
                {
                    Name = "Employee Utility",
                    Author = System.DateTime.Now.ToString("MMMM dd"),
                    Date = "Hi",
                    AverageReadingTime = "Hello",
                    ImagePath= "utility",
                    BookmarkedCount= 123,
                    FavouritesCount= 60,
                    SharedCount = 100
                },
                new Model
                {
                    Name = "Operations",
                    Author = System.DateTime.Now.ToString("MMMM dd"),
                    Date = "Hi",
                    AverageReadingTime = "Hello",
                    ImagePath= "operation",
                    BookmarkedCount= 123,
                    FavouritesCount= 60,
                    SharedCount = 100
                },
                
                new Model
                {
                    Name = "Daily Attendance",
                    Author = System.DateTime.Now.ToString("MMMM dd"),
                    Date = "Hi",
                    AverageReadingTime = "Hello",
                    ImagePath= "dailyattnd",
                    BookmarkedCount= 123,
                    FavouritesCount= 60,
                    SharedCount = 100
                }
            };
        }

      

      private void NavigateToNextPage(object obj)
        {
            // Do something
        }

         private void FavouriteButtonClicked(object obj)
        {
            if (obj != null && (obj is Model))
            {
                (obj as Model).IsFavourite = (obj as Model).IsFavourite ? false : true;
            }
            else
            {
                var button = obj as SfButton;
                if (button != null)
                {
                    button.Text = (button.Text == "\ue701") ? "\ue732" : "\ue701";
                }
            }
        }

        public void BookmarkButtonClicked(object obj)
        {
            if (obj != null && (obj is Model))
            {
                (obj as Model).IsBookmarked = (obj as Model).IsBookmarked ? false : true;
            }
            else
            {
                var button = obj as SfButton;
                if (button != null)
                {
                    button.Text = (button.Text == "\ue72f") ? "\ue734" : "\ue72f";
                }
            }
        }

        private void ShareButtonClicked(object obj)
        {
            // Do Something.
        }
      
        public Command BookmarkCommand { get; set; }

        public Command AddFavouriteCommand { get; set; }
               
        public Command ShareCommand { get; set; }

       
    }
}
