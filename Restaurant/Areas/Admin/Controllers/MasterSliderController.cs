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

    public class MasterSliderController : Controller
    {
        public IRepository<MasterSlider> MasterSlider { get; }
        public IHostingEnvironment Host { get; }

        public MasterSliderController(IRepository<MasterSlider> _MasterSlider,IHostingEnvironment _Host)
        {
            MasterSlider = _MasterSlider;
            Host = _Host;
        }
        // GET: MasterSliderController
        public ActionResult Index(int id, int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterSlider.Delete(DeleteId, null);
            }

            return View(MasterSlider.ViewAdmin());
        }
        public ActionResult Active(int id)
        {
            MasterSlider.Active(id);
            return RedirectToAction("Index");
        }

        // GET: MasterSliderController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterSliderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterSliderModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                string ImageName = UploadImage(collection.File);
                var data = new MasterSlider
                {
                    MasterSliderBreef = collection.MasterSliderBreef,
                    MasterSliderTitle = collection.MasterSliderTitle,
                    MasterSliderDesc = collection.MasterSliderDesc,
                    MasterSliderId = collection.MasterSliderId,
                    CreateId= collection.CreateId,
                    EditId= collection.EditId,
                    MasterSliderImageUrl = ImageName
                };
                MasterSlider.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSliderController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterSlider data = MasterSlider.Find(id);  
            var data2 = new MasterSliderModel
            {
                MasterSliderBreef = data.MasterSliderBreef,
                MasterSliderTitle = data.MasterSliderTitle,
                MasterSliderDesc = data.MasterSliderDesc,
                MasterSliderId = data.MasterSliderId,
                    CreateId = data.CreateId,
                    EditId = data.EditId,
                MasterSliderImageUrl = data.MasterSliderImageUrl
            };
         
            return View(data2);
        }

        // POST: MasterSliderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterSliderModel collection)
        {
            try
            {
                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterSliderImageUrl;
                var data = new MasterSlider
                {
                    MasterSliderBreef = collection.MasterSliderBreef,
                    MasterSliderTitle = collection.MasterSliderTitle,
                    MasterSliderDesc = collection.MasterSliderDesc,
                    MasterSliderId = collection.MasterSliderId,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterSliderImageUrl = ImageName
                };
                if (string.IsNullOrEmpty(ImageName))
                {
                    var oldData = MasterSlider.Find(id);    
                    data.MasterSliderImageUrl = oldData.MasterSliderImageUrl;
                }
                MasterSlider.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSliderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterSliderController/Delete/5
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
