using System.Diagnostics;
using System.Threading.Tasks;
using ASP.NETCore_Assessment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCore_Assessment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _appDbContext;
        public HomeController(ILogger<HomeController> logger, AppDbContext appDbContext)
        {
            _logger = logger;
            _appDbContext = appDbContext;
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}

        [HttpGet]
        public ActionResult Index()
        {
            try
            {
                var doctors_list =  _appDbContext.Doctors.ToList();
                _appDbContext.SaveChangesAsync();
                if (doctors_list == null)
                {
                    return View();
                }
                else
                {
                    return View(doctors_list);
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Error while fetching the doctor's list",ex);
            }
        }

        public IActionResult Create()
        {
            return View("Index");
        }

        [HttpPost]
        public ActionResult CreateDoctor(Doctor doc)
        {
            var doctor =  _appDbContext.Doctors.Add(doc);
            _appDbContext.SaveChanges();
            if (doctor == null)
            {
                return View();
            }
            else
            {
                return View(doctor);
            } 
        }

        [HttpPost]
        public bool delete(int id)
        {
            try
            {
                var find_doctor =  _appDbContext.Doctors.FirstOrDefault(d => d.DoctorId == id);
                if (find_doctor == null)
                {
                    return false;
                }
                else
                {
                    _appDbContext.Doctors.Remove(find_doctor);
                    _appDbContext.SaveChanges();
                    return true;
                }
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        public ActionResult Update(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Update(Doctor doc)
        {
            var find_Doctor = _appDbContext.Doctors.FirstOrDefault(d => d.DoctorId == doc.DoctorId);
            if (find_Doctor == null)
            {
                return View();
            }
            else
            {
                _appDbContext.Update(doc);
                _appDbContext.SaveChanges();
                return View(doc);
            }
        }
    }
}
