using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositores;

namespace Restaurant.Components
{
    public class MasterMenuComponent:ViewComponent
    {
        public IRepository<MasterMenu> MasterMenu { get; }
        public MasterMenuComponent(IRepository<MasterMenu> _MasterMenu)
        {
            MasterMenu = _MasterMenu;
        }
        public IViewComponentResult Invoke()
        {
            return View(MasterMenu.ViewClient());
        }

    }
}
