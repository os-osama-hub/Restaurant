using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;
using Restaurant.ViewModels;

namespace Restaurant.Data
{
    public class AppDbContext : IdentityDbContext
    {
         

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public   DbSet<MasterCategoryMenu> MasterCategoryMenu { get; set; }

        public   DbSet<MasterItemMenu> MasterItemMenu { get; set; }

        public   DbSet<MasterMenu> MasterMenu { get; set; }

        public   DbSet<MasterOffer> MasterOffer { get; set; }

        public   DbSet<MasterPartner> MasterPartner { get; set; }

        public   DbSet<MasterServices> MasterServices { get; set; }

        public   DbSet<MasterSlider> MasterSlider { get; set; }

        public   DbSet<MasterSocialMedia> MasterSocialMedia { get; set; }

        public   DbSet<MasterWorkingHours> MasterWorkingHours { get; set; }

        public   DbSet<SystemSetting> SystemSetting { get; set; }
        public DbSet<MasterWhatPeopleSay> MasterWhatPeopleSay { get; set; }
        public DbSet<MasterSponser> MasterSponser { get; set; }
        public   DbSet<TransactionBookTable> TransactionBookTable { get; set; }

        public   DbSet<TransactionContactUs> TransactionContactUs { get; set; }

        public   DbSet<TransactionNewsletter> TransactionNewsletter { get; set; }
        //public DbSet<Restaurant.ViewModels.MaterRegisterModel> MaterRegisterModel { get; set; } = default!;
        //public DbSet<Restaurant.ViewModels.MasterLoginModel> MasterLoginModel { get; set; } = default!;

    }
}