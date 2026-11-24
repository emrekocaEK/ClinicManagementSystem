using ClinicManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    // bu kısımlar yönetici için olucak zaten ek rol eklemek isterse burdan açabilecek.
    public class RoleController : Controller
    {
        private readonly RoleServices _roleServices;

        public RoleController(RoleServices roleServices)
        {
            _roleServices = roleServices;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
