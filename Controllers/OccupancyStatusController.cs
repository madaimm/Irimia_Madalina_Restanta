using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Restanta.Data;
using Irimia_Madalina_Restanta.Models;

namespace Irimia_Madalina_Restanta.Controllers
{
    public class OccupancyStatusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OccupancyStatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OccupancyStatus
        public async Task<IActionResult> Index()
        {
            return View(await _context.OccupancyStatuses.ToListAsync());
        }

        // GET: OccupancyStatus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var occupancyStatus = await _context.OccupancyStatuses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (occupancyStatus == null)
            {
                return NotFound();
            }

            return View(occupancyStatus);
        }

        // GET: OccupancyStatus/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: OccupancyStatus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StatusName")] OccupancyStatus occupancyStatus)
        {
            if (ModelState.IsValid)
            {
                _context.Add(occupancyStatus);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(occupancyStatus);
        }

        // GET: OccupancyStatus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var occupancyStatus = await _context.OccupancyStatuses.FindAsync(id);
            if (occupancyStatus == null)
            {
                return NotFound();
            }
            return View(occupancyStatus);
        }

        // POST: OccupancyStatus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StatusName")] OccupancyStatus occupancyStatus)
        {
            if (id != occupancyStatus.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(occupancyStatus);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OccupancyStatusExists(occupancyStatus.Id))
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
            return View(occupancyStatus);
        }

        // GET: OccupancyStatus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var occupancyStatus = await _context.OccupancyStatuses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (occupancyStatus == null)
            {
                return NotFound();
            }

            return View(occupancyStatus);
        }

        // POST: OccupancyStatus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var occupancyStatus = await _context.OccupancyStatuses.FindAsync(id);
            if (occupancyStatus != null)
            {
                _context.OccupancyStatuses.Remove(occupancyStatus);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OccupancyStatusExists(int id)
        {
            return _context.OccupancyStatuses.Any(e => e.Id == id);
        }
    }
}
