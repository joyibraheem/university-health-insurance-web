using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityHealthInsurance.Data;
using UniversityHealthInsurance.Models;

namespace healthfinal.Controllers
{
    public class PreventiveHealthAlertModelsController : Controller
    {
        private readonly HealthDbContext _context;

        public PreventiveHealthAlertModelsController(HealthDbContext context)
        {
            _context = context;
        }

        // GET: PreventiveHealthAlertModels
        public async Task<IActionResult> Index()
        {
            var healthDbContext = _context.PreventiveHealthAlerts.Include(p => p.User);
            return View(await healthDbContext.ToListAsync());
        }

        // GET: PreventiveHealthAlertModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var preventiveHealthAlertModel = await _context.PreventiveHealthAlerts
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.AlertID == id);
            if (preventiveHealthAlertModel == null)
            {
                return NotFound();
            }

            return View(preventiveHealthAlertModel);
        }

        // GET: PreventiveHealthAlertModels/Create
        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email");
            return View();
        }

        // POST: PreventiveHealthAlertModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlertID,AlertName,UserID,AlertType,AlertDate,Status")] PreventiveHealthAlertModel preventiveHealthAlertModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(preventiveHealthAlertModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", preventiveHealthAlertModel.UserID);
            return View(preventiveHealthAlertModel);
        }
        public async Task<IActionResult> PreventiveHealthAlerts()
        {
            var healthDbContext = _context.PreventiveHealthAlerts.Include(p => p.User);
            return View("PreventiveHealthAlerts", await healthDbContext.ToListAsync());
        }
        // GET: PreventiveHealthAlertModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var preventiveHealthAlertModel = await _context.PreventiveHealthAlerts.FindAsync(id);
            if (preventiveHealthAlertModel == null)
            {
                return NotFound();
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", preventiveHealthAlertModel.UserID);
            return View(preventiveHealthAlertModel);
        }

        // POST: PreventiveHealthAlertModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlertID,UserID,AlertType,AlertDate,Status")] PreventiveHealthAlertModel preventiveHealthAlertModel)
        {
            if (id != preventiveHealthAlertModel.AlertID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(preventiveHealthAlertModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PreventiveHealthAlertModelExists(preventiveHealthAlertModel.AlertID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", preventiveHealthAlertModel.UserID);
            return View(preventiveHealthAlertModel);
        }

        // GET: PreventiveHealthAlertModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var preventiveHealthAlertModel = await _context.PreventiveHealthAlerts
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.AlertID == id);
            if (preventiveHealthAlertModel == null)
            {
                return NotFound();
            }

            return View(preventiveHealthAlertModel);
        }

        // POST: PreventiveHealthAlertModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var preventiveHealthAlertModel = await _context.PreventiveHealthAlerts.FindAsync(id);
            if (preventiveHealthAlertModel != null)
            {
                _context.PreventiveHealthAlerts.Remove(preventiveHealthAlertModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PreventiveHealthAlertModelExists(int id)
        {
            return _context.PreventiveHealthAlerts.Any(e => e.AlertID == id);
        }
    }
}
