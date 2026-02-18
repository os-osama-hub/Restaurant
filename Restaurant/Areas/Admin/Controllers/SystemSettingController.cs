using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositores;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class SystemSettingController : Controller
    {
        public IRepository<SystemSetting> SystemSetting { get; }
        public IHostingEnvironment Host { get; }

        public SystemSettingController(IRepository<SystemSetting> _SystemSetting, IHostingEnvironment _Host)
        {
            SystemSetting = _SystemSetting;
            Host = _Host;
        }
        // GET: SystemSettingController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                SystemSetting.Delete(DeleteId, null);
            }

            return View(SystemSetting.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
            SystemSetting.Active(id);
            return RedirectToAction("Index");
        }

        // GET: SystemSettingController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SystemSettingController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SystemSettingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SystemSettingModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = UploadImage(collection.FileLogoImageUrl);
                string ImageName2 = UploadImage(collection.FileLogoImageUrl2);
                string ImageName3 = UploadImage(collection.FileWelcomeNoteImageUrl);
                var data = new SystemSetting
                {
                    SystemSettingCopyright = collection.SystemSettingCopyright,
                    SystemSettingId = collection.SystemSettingId,
                    SystemSettingMapLocation = collection.SystemSettingMapLocation,
                    SystemSettingWelcomeNoteBreef = collection.SystemSettingWelcomeNoteBreef,
                    SystemSettingWelcomeNoteDesc = collection.SystemSettingWelcomeNoteDesc,
                    SystemSettingWelcomeNoteTitle = collection.SystemSettingWelcomeNoteTitle,
                    SystemSettingWelcomeNoteUrl = collection.SystemSettingWelcomeNoteUrl,
                    SystemSettingContactUsAddress = collection.SystemSettingContactUsAddress,
                    SystemSettingContactUsEmail = collection.SystemSettingContactUsEmail,
                    SystemSettingContactUsPhone = collection.SystemSettingContactUsPhone,
                    SystemSettingContactUsPhone2 = collection.SystemSettingContactUsPhone2,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,

                    SystemSettingLogoImageUrl = ImageName,
                    SystemSettingLogoImageUrl2 = ImageName2,
                    SystemSettingWelcomeNoteImageUrl = ImageName3,
                };
                SystemSetting.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: SystemSettingController/Edit/5
        public ActionResult Edit(int id)
        {
            SystemSetting data = SystemSetting.Find(id);
            var data2 = new SystemSettingModel()
            {
                SystemSettingId = data.SystemSettingId,
                SystemSettingCopyright = data.SystemSettingCopyright,
                SystemSettingMapLocation = data.SystemSettingMapLocation,
                SystemSettingWelcomeNoteBreef = data.SystemSettingWelcomeNoteBreef,
                SystemSettingWelcomeNoteDesc = data.SystemSettingWelcomeNoteDesc,
                SystemSettingWelcomeNoteTitle = data.SystemSettingWelcomeNoteTitle,
                SystemSettingWelcomeNoteUrl = data.SystemSettingWelcomeNoteUrl,
                SystemSettingContactUsAddress = data.SystemSettingContactUsAddress,
                SystemSettingContactUsEmail = data.SystemSettingContactUsEmail,
                SystemSettingContactUsPhone = data.SystemSettingContactUsPhone,
                SystemSettingContactUsPhone2 = data.SystemSettingContactUsPhone2,
                CreateId = data.CreateId,
                EditId = data.EditId,
                SystemSettingLogoImageUrl = data.SystemSettingLogoImageUrl,
                SystemSettingLogoImageUrl2 = data.SystemSettingLogoImageUrl2,
                SystemSettingWelcomeNoteImageUrl = data.SystemSettingWelcomeNoteImageUrl,

            };
            return View(data2);
        }

        // POST: SystemSettingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, SystemSettingModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = collection.FileLogoImageUrl != null ? UploadImage(collection.FileLogoImageUrl) : collection.SystemSettingLogoImageUrl;
                string ImageName2 = collection.FileLogoImageUrl2 != null ? UploadImage(collection.FileLogoImageUrl2) : collection.SystemSettingLogoImageUrl2;
                string ImageName3 = collection.FileWelcomeNoteImageUrl != null ? UploadImage(collection.FileWelcomeNoteImageUrl) : collection.SystemSettingWelcomeNoteImageUrl;
           
                var data = new SystemSetting
                {
                    SystemSettingCopyright = collection.SystemSettingCopyright,
                    SystemSettingId = collection.SystemSettingId,
                    SystemSettingMapLocation = collection.SystemSettingMapLocation,
                    SystemSettingWelcomeNoteBreef = collection.SystemSettingWelcomeNoteBreef,
                    SystemSettingWelcomeNoteDesc = collection.SystemSettingWelcomeNoteDesc,
                    SystemSettingWelcomeNoteTitle = collection.SystemSettingWelcomeNoteTitle,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    SystemSettingWelcomeNoteUrl = collection.SystemSettingWelcomeNoteUrl,
                    SystemSettingContactUsAddress = collection.SystemSettingContactUsAddress,
                    SystemSettingContactUsEmail = collection.SystemSettingContactUsEmail,
                    SystemSettingContactUsPhone = collection.SystemSettingContactUsPhone,
                    SystemSettingContactUsPhone2 = collection.SystemSettingContactUsPhone2,
                    SystemSettingLogoImageUrl = ImageName,
                    SystemSettingLogoImageUrl2 = ImageName2,
                    SystemSettingWelcomeNoteImageUrl = ImageName3,
          
                 

                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldDta = SystemSetting.Find(id);
                    oldDta.SystemSettingLogoImageUrl = data.SystemSettingLogoImageUrl;

                }
                if (string.IsNullOrEmpty(ImageName2))
                {
                    var oldDta = SystemSetting.Find(id);
                    oldDta.SystemSettingLogoImageUrl2 = data.SystemSettingLogoImageUrl2;

                }
                if (string.IsNullOrEmpty(ImageName3))
                {
                    var oldDta = SystemSetting.Find(id);
                    oldDta.SystemSettingWelcomeNoteImageUrl = data.SystemSettingWelcomeNoteImageUrl;

                }
                SystemSetting.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: SystemSettingController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SystemSettingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        string UploadImage(IFormFile File)
        {
            string ImageName = "";
            if (File != null)
            {
                string ImagePath = Path.Combine(Host.WebRootPath, "Admin", "ImgesAdd");
                FileInfo f = new FileInfo(File.FileName);
                ImageName = "Image" + Guid.NewGuid().ToString() + f.Extension;
                string FullPath = Path.Combine(ImagePath, ImageName);
                File.CopyTo(new FileStream(FullPath, FileMode.Create));


            }
            return ImageName;
        }
    }
}

