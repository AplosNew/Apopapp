using EssentialUIKit.ViewModels;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.Models
{
   
    [Preserve(AllMembers = true)]
    public class Article : BaseViewModel
    {
        private bool isBookmarked;
        private bool isFavourite; 
        public string ImagePath { get; set; }

        public string Name { get; set; }
        public string Author { get; set; }

        public string Date { get; set; }
        public string AverageReadingTime { get; set; }

        public string Description { get; set; }

        public bool IsBookmarked
        {
            get
            {
                return this.isBookmarked;
            }

            set
            {
                this.isBookmarked = value;
                this.NotifyPropertyChanged();
            }
        }

        public bool IsFavourite
        {
            get
            {
                return this.isFavourite;
            }

            set
            {
                this.isFavourite = value;
                this.NotifyPropertyChanged();
            }
        }

        public int BookmarkedCount { get; set; }

        public int FavouritesCount { get; set; }

        public int SharedCount { get; set; }

        }
}