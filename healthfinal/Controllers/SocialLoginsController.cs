using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityHealthInsurance.Data;

namespace healthfinal.Controllers
{
    public class SocialLoginsController : Controller
    {
        private readonly HealthDbContext _context;

        public SocialLoginsController(HealthDbContext context)
        {
            _context = context;
        }

        // GET: SocialLogins
        public async Task<IActionResult> Index()
        {
            var healthDbContext = _context.SocialLogins.Include(s => s.User);
            return View(await healthDbContext.ToListAsync());
        }

        // GET: SocialLogins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var socialLogin = await _context.SocialLogins
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.SocialLoginID == id);
            if (socialLogin == null)
            {
                return NotFound();
            }

            return View(socialLogin);
        }

        // GET: SocialLogins/Create
        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email");
            return View();
        }

        // POST: SocialLogins/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SocialLoginID,UserID,ProviderName,ProviderID")] SocialLogin socialLogin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(socialLogin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", socialLogin.UserID);
            return View(socialLogin);
        }

        // GET: SocialLogins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var socialLogin = await _context.SocialLogins.FindAsync(id);
            if (socialLogin == null)
            {
                return NotFound();
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", socialLogin.UserID);
            return View(socialLogin);
        }

        // POST: SocialLogins/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SocialLoginID,UserID,ProviderName,ProviderID")] SocialLogin socialLogin)
        {
            if (id != socialLogin.SocialLoginID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(socialLogin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SocialLoginExists(socialLogin.SocialLoginID))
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
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", socialLogin.UserID);
            return View(socialLogin);
        }

        // GET: SocialLogins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var socialLogin = await _context.SocialLogins
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.SocialLoginID == id);
            if (socialLogin == null)
            {
                return NotFound();
            }

            return View(socialLogin);
        }

        // POST: SocialLogins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var socialLogin = await _context.SocialLogins.FindAsync(id);
            if (socialLogin != null)
            {
                _context.SocialLogins.Remove(socialLogin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SocialLoginExists(int id)
        {
            return _context.SocialLogins.Any(e => e.SocialLoginID == id);
        }
    }
}
