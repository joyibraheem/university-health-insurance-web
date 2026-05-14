using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityHealthInsurance.Data;
using UniversityHealthInsurance.Models;
using System.Security.Claims;

namespace healthfinal.Controllers
{
    public class VirtualConsultationModelsController : Controller
    {
        private readonly HealthDbContext _context;

        public VirtualConsultationModelsController(HealthDbContext context)
        {
            _context = context;
        }

        // GET: VirtualConsultationModels
        public async Task<IActionResult> Index()
        {
            var healthDbContext = _context.VirtualConsultations.Include(v => v.User);
            return View(await healthDbContext.ToListAsync());
        }

        // GET: VirtualConsultationModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var virtualConsultationModel = await _context.VirtualConsultations
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.ConsultationID == id);
            if (virtualConsultationModel == null)
            {
                return NotFound();
            }

            return View(virtualConsultationModel);
        }

        // GET: VirtualConsultationModels/Create
        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email");
            return View();
        }

        // POST: VirtualConsultationModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ConsultationID,UserID,DoctorID,ConsultationDate,ConsultationNotes,VideoLink,ChatLink")] VirtualConsultationModel virtualConsultationModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(virtualConsultationModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", virtualConsultationModel.UserID);
            return View(virtualConsultationModel);
        }

        // GET: VirtualConsultationModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var virtualConsultationModel = await _context.VirtualConsultations.FindAsync(id);
            if (virtualConsultationModel == null)
            {
                return NotFound();
            }
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", virtualConsultationModel.UserID);
            return View(virtualConsultationModel);
        }
        // POST: VirtualConsultationModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConsultationID,UserID,DoctorID,ConsultationDate,ConsultationNotes,VideoLink,ChatLink")] VirtualConsultationModel virtualConsultationModel)
        {
            if (id != virtualConsultationModel.ConsultationID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(virtualConsultationModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VirtualConsultationModelExists(virtualConsultationModel.ConsultationID))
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
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", virtualConsultationModel.UserID);
            return View(virtualConsultationModel);
        }

        // GET: VirtualConsultationModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var virtualConsultationModel = await _context.VirtualConsultations
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.ConsultationID == id);
            if (virtualConsultationModel == null)
            {
                return NotFound();
            }

            return View(virtualConsultationModel);
        }
        


        // POST: VirtualConsultationModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var virtualConsultationModel = await _context.VirtualConsultations.FindAsync(id);
            if (virtualConsultationModel != null)
            {
                _context.VirtualConsultations.Remove(virtualConsultationModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VirtualConsultationModelExists(int id)
        {
            return _context.VirtualConsultations.Any(e => e.ConsultationID == id);
        }
        public IActionResult Chat(int? id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Auth", "Account");
            }

            // Get the current user's ID
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.CurrentUserId = userId ?? "0";

            if (id == null)
            {
                // If no consultation ID is provided, create a new consultation
                var newConsultation = new VirtualConsultationModel
                {
                    UserID = int.Parse(userId ?? "0"),
                    ConsultationDate = DateTime.Now
                };
                _context.VirtualConsultations.Add(newConsultation);
                _context.SaveChanges();
                ViewBag.ConsultationID = newConsultation.ConsultationID;
            }
            else
            {
                ViewBag.ConsultationID = id;
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveChatMessage(int consultationId, string message)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }

            var senderId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (senderId == 0 || string.IsNullOrEmpty(message))
            {
                return BadRequest();
            }

            var chatMessage = new ChatMessageModel
            {
                ConsultationID = consultationId,
                SenderID = senderId,
                MessageText = message,
                SentAt = DateTime.Now
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetChatMessages(int consultationId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }

            var messages = await _context.ChatMessages
                .Where(m => m.ConsultationID == consultationId)
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    m.MessageID,
                    m.SenderID,
                    m.MessageText,
                    m.SentAt
                })
                .ToListAsync();

            return Json(messages);
        }
    }
}