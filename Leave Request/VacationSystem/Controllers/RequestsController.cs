using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using VacationSystem.Areas.Identity.Data;
using VacationSystem.Services;

namespace VacationSystem.Controllers
{
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _um;
        private readonly MailjetService _mjs;

        public RequestsController(ApplicationDbContext context, UserManager<ApplicationUser> um, MailjetService mjs)
        {
            _context = context;
            _um = um;
            _mjs = mjs;
        }

        // GET: Requests
        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _um.FindByIdAsync(currentUserId);
            ViewBag.AvailabelDays = user.AvailabelDays;
            if (User.IsInRole("Admin"))
            {
                return View(await _context.Requests.Include(u => u.ApplicationUser).OrderByDescending(a=>a.Id).ToListAsync());

            }
            else
            {
                return View(await _context.Requests.Include(u => u.ApplicationUser).OrderByDescending(a => a.Id).Where(t => t.UserId == currentUserId).ToListAsync());

            }
        }
        // GET: Requests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.ApplicationUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // GET: Requests/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: Requests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Reason,OtherReason,StartDate,EndDate,UserId")] Request request)
        {
            if (ModelState.IsValid)
            {
                var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
                request.UserId = user;
                _context.Add(request);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", request.UserId);
            return View(request);
        }


        public IActionResult CreateLeave()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: Requests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLeave([Bind("Reason,StartTime,EndTime,UserId")] Request request)
        {
            if (ModelState.IsValid)
            {
                var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
                request.UserId = user;
                _context.Add(request);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", request.UserId);
            return View(request);
        }

        // GET: Requests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(Status)));
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", request.UserId);
            return View(request);
        }

        // POST: Requests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Status status)
        {
            var request = await _context.Requests.FindAsync(id);
            var user = await _um.FindByIdAsync(request.UserId);

            if (id != request.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    request.Status = status;

                    if (request.Status == Status.Approved &&( request.Reason == "AnnualLeave"|| request.Reason == "AnotherReason"))
                    {
                        int x = 0;
                        if (request.StartDate.HasValue && request.EndDate.HasValue)
                        {
                            x = (request.EndDate.Value.ToDateTime(TimeOnly.MinValue) - request.StartDate.Value.ToDateTime(TimeOnly.MinValue)).Days;
                        }

                        if (user != null)
                        {
                            user.AvailabelDays -= x ;
                            user.AvailabelDays -= 1;
                        }
                    }
                    if (request.Status == Status.Approved && request.Reason == "PersonalLeave")
                    {
                        if (request.StartTime.HasValue && request.EndTime.HasValue && user != null)
                        {
                            // Calculate the total hours between start and end time
                            var start = request.StartTime.Value;
                            var end = request.EndTime.Value;

                            // If end is before start, assume it's for the next day (optional based on your use case)
                            if (end < start)
                            {
                                end = end.Add(TimeSpan.FromDays(1));
                            }

                            // Calculate duration in hours
                            double totalHours = (end - start).TotalHours;

                            // Convert hours to days (assuming 8 working hours = 1 day)
                            double daysTaken = totalHours / 8.0;
                            // Deduct from available days
                            user.AvailabelDays -= daysTaken ;
                        }
                    }

                    _context.Update(request);

                    await _context.SaveChangesAsync();
                    if (request.Status == Status.Approved)
                    {
                        await _mjs.SendEmail(user.Email, "your request has been approved , " + request.Reason.ToString());
                    }
                    if (request.Status == Status.Rejected)
                    {
                        await _mjs.SendEmail(user.Email, "your request has been Rejected , " + request.Reason.ToString());

                    }
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestExists(request.Id))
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
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", request.UserId);
            return View(request);
        }

        // GET: Requests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.ApplicationUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // POST: Requests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.Requests.FindAsync(id);
            if (request != null)
            {
                _context.Requests.Remove(request);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequestExists(int id)
        {
            return _context.Requests.Any(e => e.Id == id);
        }
    }
}