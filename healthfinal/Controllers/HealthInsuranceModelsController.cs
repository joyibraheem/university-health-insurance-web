using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityHealthInsurance.Data;
using UniversityHealthInsurance.Models;

namespace healthfinal.Controllers
{
    public class HealthInsuranceModelsController : Controller
    {
        private readonly HealthDbContext _context;

        public HealthInsuranceModelsController(HealthDbContext context)
        {
            _context = context;
        }

        // GET: HealthInsuranceModels
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
                return RedirectToAction("Login", "UserModels", new { returnUrl = "/HealthInsuranceModels/Index" });


            var healthInsurances = _context.HealthInsurances
                .Include(h => h.User)
                .Where(h => h.UserID == userId);

            return View(await healthInsurances.ToListAsync());
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (id == null || userId == null)
                return NotFound();

            var model = await _context.HealthInsurances
                .Include(h => h.User)
                .FirstOrDefaultAsync(m => m.InsuranceID == id && m.UserID == userId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PolicyDetails,ExpiryDate,Status")] HealthInsuranceModel healthInsuranceModel)
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
                return RedirectToAction("Login", "UserModels");

            healthInsuranceModel.UserID = userId.Value;

               if (ModelState.IsValid)
               {
                   _context.Add(healthInsuranceModel);
                   await _context.SaveChangesAsync();
                   return RedirectToAction(nameof(Index));
               }
               //الجزء اللي ضفته جديد عشان لو في ايرور اشوفه 
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage); // أو ضيفيها في ViewBag مثلاً لو عايزة تعرضيها
                }
            }

            return View(healthInsuranceModel);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (id == null || userId == null)
                return NotFound();

            var model = await _context.HealthInsurances
                .FirstOrDefaultAsync(h => h.InsuranceID == id && h.UserID == userId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InsuranceID,PolicyDetails,ExpiryDate,Status")] HealthInsuranceModel healthInsuranceModel)
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            var model = await _context.HealthInsurances.FindAsync(id);
            if (model == null || model.UserID != userId)
                return NotFound();

            if (ModelState.IsValid)
            {
                model.PolicyDetails = healthInsuranceModel.PolicyDetails;
                model.ExpiryDate = healthInsuranceModel.ExpiryDate;
                model.Status = healthInsuranceModel.Status;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(healthInsuranceModel);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (id == null || userId == null)
                return NotFound();

            var model = await _context.HealthInsurances
                .Include(h => h.User)
                .FirstOrDefaultAsync(m => m.InsuranceID == id && m.UserID == userId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            var model = await _context.HealthInsurances
                .FirstOrDefaultAsync(h => h.InsuranceID == id && h.UserID == userId);

            if (model != null)
            {
                _context.HealthInsurances.Remove(model);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool HealthInsuranceModelExists(int id)
        {
            return _context.HealthInsurances.Any(e => e.InsuranceID == id);
        }
        public async Task<IActionResult> HealthInsuranceManagement()
        {
            var healthDbContext = _context.Notifications.Include(p => p.User);
            return View("HealthInsuranceManagement", await healthDbContext.ToListAsync());
        }
        public async Task<IActionResult> HealthInsuranceListing()
        {
            var healthDbContext = _context.HealthInsurances.Include(p => p.User);
            return View("HealthInsuranceListing", await healthDbContext.ToListAsync());
        }
    }
}
