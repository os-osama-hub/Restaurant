
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;
using Restaurant.Models.Repositores;
using Restaurant.ViewModels;

namespace Restaurant.Controllers
{
    public class HomeController : Controller
    {
        public IRepository<MasterMenu> MasterMenu { get; }
        public IRepository<MasterSlider> MasterSlider { get; }
        public IRepository<SystemSetting> SystemSetting { get; }
        public IRepository<MasterWhatPeopleSay> MasterWhatPeopleSay { get; }
        public IRepository<MasterOffer> MasterOffer { get; }
        public IRepository<MasterItemMenu> MasterItemMenu { get; }
        public IRepository<MasterSponser> MasterSponser { get; }
        public IRepository<MasterSocialMedia> MasterSocialMedia { get; }
        public IRepository<MasterWorkingHours> MasterWorkingHours { get; }
        public IRepository<MasterServices> MasterServices { get; }
        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }

        public HomeController(IRepository<MasterMenu> _MasterMenu, IRepository<MasterSlider> _MasterSlider, IRepository<SystemSetting> _SystemSetting,
            IRepository<MasterWhatPeopleSay> _MasterWhatPeopleSay,
            IRepository<MasterOffer> _MasterOffer,IRepository<MasterItemMenu> _MasterItemMenu,IRepository<MasterSponser> _MasterSponser,
            IRepository<MasterSocialMedia> _MasterSocialMedia,IRepository<MasterWorkingHours> _MasterWorkingHours,
            IRepository<MasterServices> _MasterServices,IRepository<MasterCategoryMenu> _MasterCategoryMenu )
        {
            MasterMenu = _MasterMenu;
            MasterSlider = _MasterSlider;
            SystemSetting = _SystemSetting;
            MasterWhatPeopleSay = _MasterWhatPeopleSay;
            MasterOffer = _MasterOffer;
            MasterItemMenu = _MasterItemMenu;
            MasterSponser = _MasterSponser;
            MasterSocialMedia = _MasterSocialMedia;
            MasterWorkingHours = _MasterWorkingHours;
            MasterServices = _MasterServices;
            MasterCategoryMenu = _MasterCategoryMenu;
        }


        public IActionResult Index()
        {
            var data = new DataModel
            {
                ListMasterMenu = MasterMenu.ViewClient(),
                ListMasterSlider = MasterSlider.ViewClient(),
                SystemSetting = SystemSetting.ViewClient().FirstOrDefault(),
                TransactionBookTable = new TransactionBookTable(),
                ListMasterWhatPeopleSay = MasterWhatPeopleSay.ViewClient(),
                ListMasterOffer = MasterOffer.ViewClient(),
                ListMasterItemMenu = MasterItemMenu.ViewClient(),
                ListMasterSponser = MasterSponser.ViewClient(),
                ListMasterSocialMedia = MasterSocialMedia.ViewClient(),
                ListMasterWorkingHours = MasterWorkingHours.ViewClient(),
            };
            return View(data);
        }
        public IActionResult About()
        {
            var data = new DataModel
            {
                ListMasterMenu = MasterMenu.ViewClient(),
                SystemSetting = SystemSetting.ViewClient().FirstOrDefault(),
                ListMasterWorkingHours = MasterWorkingHours.ViewClient(),
                ListMasterSocialMedia = MasterSocialMedia.ViewClient(),
                ListMasterServices= MasterServices.ViewClient(),

            };
            return View(data);
        }
        public IActionResult ContactUs()
        {
            var data = new DataModel
            {

                ListMasterMenu = MasterMenu.ViewClient(),
                SystemSetting = SystemSetting.ViewClient().FirstOrDefault(),
                ListMasterWorkingHours = MasterWorkingHours.ViewClient(),
                ListMasterSocialMedia = MasterSocialMedia.ViewClient(),
                ListMasterServices = MasterServices.ViewClient(),

            };
            return View(data);

        }
        public IActionResult Menu()
        {
            var data = new DataModel
            {

                ListMasterMenu = MasterMenu.ViewClient(),
                SystemSetting = SystemSetting.ViewClient().FirstOrDefault(),
                ListMasterWorkingHours = MasterWorkingHours.ViewClient(),
                ListMasterSocialMedia = MasterSocialMedia.ViewClient(),
                ListMasterServices = MasterServices.ViewClient(),
                ListMasterSponser = MasterSponser.ViewClient(),
                ListMasterCategoryMenu= MasterCategoryMenu.ViewClient(),
                ListMasterItemMenu = MasterItemMenu.ViewClient(),


            };
            return View(data);

        }
        public IActionResult DetailsProduct(int id)
        {
            var item = MasterItemMenu.ViewClient().FirstOrDefault(x => x.MasterItemMenuId == id);

            if (item == null)
                return NotFound();

            var data = new DataModel
            {
                SystemSetting = SystemSetting.ViewClient().FirstOrDefault(),
                ListMasterWorkingHours = MasterWorkingHours.ViewClient(),
                ListMasterSocialMedia = MasterSocialMedia.ViewClient(),
                ListMasterMenu = MasterMenu.ViewClient(),
                SelectedItemMenu = item


            };
            return View(data);

        }

    }
}
