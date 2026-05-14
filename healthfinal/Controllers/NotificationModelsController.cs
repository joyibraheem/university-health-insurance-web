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
    public class NotificationModelsController : Controller
    {
        private readonly HealthDbContext _context;

        public NotificationModelsController(HealthDbContext context)
        {
            _context = context;
        }

        // GET: NotificationModels
        public async Task<IActionResult> Index()
        {
            var healthDbContext = _context.Notifications.Include(n => n.User);
            return View(await healthDbContext.ToListAsync());
        }

        // GET: NotificationModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notificationModel = await _context.Notifications
                .Include(n => n.User)
                .FirstOrDefaultAsync(m => m.NotificationID == id);
            if (notificationModel == null)
            {
                return NotFound();
            }

            return View(notificationModel);
        }

        // GET: NotificationModels/Create
        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email");
            return View();
        }

        // POST: NotificationModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NotificationID,UserID,NotificationMessage,NotificationDate,Status")] NotificationModel notificationModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(notificationModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", notificationModel.UserID);
            return View(notificationModel);
        }

        // GET: NotificationModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notificationModel = await _context.Notifications.FindAsync(id);
            if (notificationModel == null)
            {
                return NotFound();
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", notificationModel.UserID);
            return View(notificationModel);
        }

        // POST: NotificationModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NotificationID,UserID,NotificationMessage,NotificationDate,Status")] NotificationModel notificationModel)
        {
            if (id != notificationModel.NotificationID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(notificationModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NotificationModelExists(notificationModel.NotificationID))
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
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", notificationModel.UserID);
            return View(notificationModel);
        }

        // GET: NotificationModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notificationModel = await _context.Notifications
                .Include(n => n.User)
                .FirstOrDefaultAsync(m => m.NotificationID == id);
            if (notificationModel == null)
            {
                return NotFound();
            }

            return View(notificationModel);
        }

        // POST: NotificationModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notificationModel = await _context.Notifications.FindAsync(id);
            if (notificationModel != null)
            {
                _context.Notifications.Remove(notificationModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NotificationModelExists(int id)
        {
            return _context.Notifications.Any(e => e.NotificationID == id);
        }
        
        
        public async Task<IActionResult> NotificationsAlerts()
        {
            var healthDbContext = _context.Notifications.Include(p => p.User);
            return View("NotificationsAlerts", await healthDbContext.ToListAsync());
        }
    }
}
