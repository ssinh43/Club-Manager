using clubmanager.Models;
using clubmanager.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace clubmanager.Components
{
    [ViewComponent(Name = "MenuView")]
    public class MenuViewComponent : ViewComponent
    {
        private readonly DataContext _context;
        public MenuViewComponent(DataContext context) { _context = context; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfMenu = (from m in _context.Menus
                              where (m.IsActive == true)
                                    && (m.Position == 1)
                                    && (m.MenuName != "Thống kê của tôi")
                              select m).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", listOfMenu));
        }
    }
}