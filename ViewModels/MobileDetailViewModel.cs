using MobileStore.Models;
using System.Collections.Generic;

namespace MobileStore.ViewModels
{
    public class MobileDetailViewModel
    {
        public Mobile Mobile { get; set; }
        public IEnumerable<Review> Reviews { get; set; }
        public bool UserHasReviewed { get; set; }
        public double AverageRating { get; set; }
        public Review NewReview { get; set; }
    }
}