using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        public UserManager<IdentityUser> UserManager { get; }
        public SignInManager<IdentityUser> SignInManager { get; }
        public IHostingEnvironment Host { get; }

        public AccountController(UserManager<IdentityUser> _UserManager, SignInManager<IdentityUser> _SignInManager,IHostingEnvironment _Host)
        {
            UserManager = _UserManager;
            SignInManager = _SignInManager;
            Host = _Host;
        }


        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(MaterRegisterModel collectoin)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }


                 var user = new IdentityUser
                {
                    Email = collectoin.Email,
                    UserName = collectoin.Email.Split('@')[0],

                    
                };
                var Res = await UserManager.CreateAsync(user, collectoin.Password);
                if (Res.Succeeded)
                {
                    //await SignInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "MasterItemMenu");

                }
                else
                {
                    foreach (var error in Res.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(collectoin); // اعرض نفس الصفحة مع الأخطاء
                    //عشان نعرض الخطأ
                }


            }
            catch
            {
                return View();
            }
        }

        //[HttpPost]
        //[AllowAnonymous]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Login(MasterLoginModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    // تسجيل الدخول باستخدام UserName
        //    var result = await SignInManager.PasswordSignInAsync(
        //        model.UserName,
        //        model.Password,
        //        model.RememberMe,
        //        lockoutOnFailure: false
        //    );

        //    if (result.Succeeded)
        //    {
        //        return RedirectToAction("Home", "");
        //    }

        //    ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة");
        //    return View(model);
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(MasterLoginModel collectoin)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Required Dataaa...!");
                    return View();
                }

                var Res = await SignInManager.PasswordSignInAsync(
                 collectoin.UserName,
                collectoin.Password,
                isPersistent: collectoin.RememberMe ,false
                   );

                if (Res.Succeeded)
                {

                    return RedirectToAction("Index", "");
                }
                return RedirectToAction(nameof(Login));

            }
            catch
            {
                return View();
            }
        }  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Logout()
        {
            await SignInManager.SignOutAsync();
            return RedirectToAction("Login", "Account","Admin");
        }
         

    }
}