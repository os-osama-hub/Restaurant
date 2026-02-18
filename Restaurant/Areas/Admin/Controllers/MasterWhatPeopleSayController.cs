using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositores;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class MasterWhatPeopleSayController : Controller
    {
        public IRepository<MasterWhatPeopleSay> MasterWhatPeopleSay { get; }
        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Host { get; }

        public MasterWhatPeopleSayController(IRepository<MasterWhatPeopleSay> _MasterWhatPeopleSay ,IHostingEnvironment _Host)
        {
            MasterWhatPeopleSay = _MasterWhatPeopleSay;
            Host = _Host;
        }
        // GET: MasterWhatPeopleSayController
        public ActionResult Index(int DeleteId)
        {
            if (DeleteId > 0)
            {
                MasterWhatPeopleSay.Delete(DeleteId, null);
            }
            return View(MasterWhatPeopleSay.ViewAdmin());
        }

        public ActionResult Active(int id)
        {
            MasterWhatPeopleSay.Active(id);
            return RedirectToAction(nameof(Index));
        }


        // GET: MasterWhatPeopleSayController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MasterWhatPeopleSayController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterWhatPeopleSayController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterWhatPeopleSayModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }
                //when i but this code ..when i create new item ..it give me error ..so i coment it

                string ImageName = UploadImage(collection.File);
                var data = new MasterWhatPeopleSay
                {
                    MasterWhatPeopleSayDesc=collection.MasterWhatPeopleSayDesc,
                    MasterWhatPeopleSayId = collection.MasterWhatPeopleSayId,
                    MasterWhatPeopleSayName = collection.MasterWhatPeopleSayName,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterWhatPeopleSayImageUrl = ImageName,

                };
                MasterWhatPeopleSay.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWhatPeopleSayController/Edit/5
        public ActionResult Edit(int id)
        {
            MasterWhatPeopleSay data= MasterWhatPeopleSay.Find(id);
            var data2 = new MasterWhatPeopleSayModel
            {
                MasterWhatPeopleSayDesc = data.MasterWhatPeopleSayDesc,
                MasterWhatPeopleSayId= data.MasterWhatPeopleSayId,
                MasterWhatPeopleSayName = data.MasterWhatPeopleSayName,
                CreateId = data.CreateId,
                EditId = data.EditId,
                MasterWhatPeopleSayImageUrl = data.MasterWhatPeopleSayImageUrl,
            };
            return View(data2);
        }

        // POST: MasterWhatPeopleSayController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterWhatPeopleSayModel collection)
        {
            try
            {

                string ImageName = collection.File != null ? UploadImage(collection.File) : collection.MasterWhatPeopleSayImageUrl;
                var data = new MasterWhatPeopleSay
                {
                    MasterWhatPeopleSayDesc = collection.MasterWhatPeopleSayDesc,
                    MasterWhatPeopleSayId=collection.MasterWhatPeopleSayId,
                    MasterWhatPeopleSayName = collection.MasterWhatPeopleSayName,
                    CreateId = collection.CreateId,
                    EditId = collection.EditId,
                    MasterWhatPeopleSayImageUrl = ImageName,
                };
                if (string.IsNullOrEmpty(ImageName)) 
                {
                    var OldData = MasterWhatPeopleSay.Find(id);
                    data. MasterWhatPeopleSayImageUrl= OldData.MasterWhatPeopleSayImageUrl;
                }
                MasterWhatPeopleSay.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWhatPeopleSayController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterWhatPeopleSayController/Delete/5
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
