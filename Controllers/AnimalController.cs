using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class AnimalController : Controller
    {
        public IActionResult Index()
        {
            // kişiye ait hayvanlar bu kısımda gösterilecek.
            // hayvan oluşturma düzenleme ve silme kısımları burada yapılacak.
            return View();
        }

        public IActionResult AnimalAppointments()
        {
            // hayvanın randevuları ve aşı geçmişleri çekilip viewde gösterilecek hale getirilir.
            // hayvana randevu almak için bir alan tasarlanılır.
            return View();
        }

    }
}
