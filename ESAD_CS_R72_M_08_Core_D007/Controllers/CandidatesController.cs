using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D007.Controllers
{
    public class CandidatesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
    }
}
