using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Restanta.Data;
using Irimia_Madalina_Restanta.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace Irimia_Madalina_Restanta.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PropertiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Properties
        public async Task<IActionResult> Index(string sortOrder, string searchString)
        {
            ViewData["PriceSortParm"] = String.IsNullOrEmpty(sortOrder) ? "price_desc" : "";
            ViewData["CurrentFilter"] = searchString;

            var properties = _context.Properties
                .Include(p => p.Location)
                .Include(p => p.Status)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                properties = properties.Where(s => s.Title.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "price_desc":
                    properties = properties.OrderByDescending(s => s.PriceInTaka);
                    break;
                default:
                    properties = properties.OrderBy(s => s.PriceInTaka);
                    break;
            }

            return View(await properties.AsNoTracking().ToListAsync());
        }

        // METODA PENTRU PREDICȚIE - Folosește portul tău 58349
        [HttpPost]
        public async Task<IActionResult> Predict(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Location)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (property == null) return NotFound();

            // Pregătim datele folosind float (Single) pentru a se potrivi cu modelul ML
            var input = new
            {
                Bedrooms = (float)property.Bedrooms,
                Bathrooms = (float)property.Bathrooms,
                FloorNo = (float)property.FloorNo,
                FloorArea = (float)property.FloorArea
            };

            try
            {
                using var client = new HttpClient();
                // Utilizăm portul identificat de tine în browser
                var response = await client.PostAsJsonAsync("https://localhost:58349/predict", input);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<dynamic>();
                    // ML.NET returnează rezultatul în variabila "score"
                    ViewBag.PredictedPrice = result.GetProperty("score").GetSingle();
                }
                else
                {
                    ViewBag.Error = "Eroare API: Serviciul ML nu a putut calcula prețul.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Nu s-a putut contacta serviciul ML: " + ex.Message;
            }

            return View("Details", property);
        }

        // GET: Properties/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties
                .Include(p => p.Location)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (property == null) return NotFound();

            return View(property);
        }

        // GET: Properties/Create
        public IActionResult Create()
        {
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "Name");
            // Am folosit denumirea corectă pentru tabelul de statusuri
            ViewData["StatusId"] = new SelectList(_context.OccupancyStatuses, "Id", "StatusName");
            return View();
        }

        // POST: Properties/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Bedrooms,Bathrooms,FloorNo,FloorArea,PriceInTaka,LocationId,StatusId")] Property property)
        {
            if (ModelState.IsValid)
            {
                _context.Add(property);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "Name", property.LocationId);
            ViewData["StatusId"] = new SelectList(_context.OccupancyStatuses, "Id", "StatusName", property.StatusId);
            return View(property);
        }

        // GET: Properties/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "Name", property.LocationId);
            ViewData["StatusId"] = new SelectList(_context.OccupancyStatuses, "Id", "StatusName", property.StatusId);
            return View(property);
        }

        // POST: Properties/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Bedrooms,Bathrooms,FloorNo,FloorArea,PriceInTaka,LocationId,StatusId")] Property property)
        {
            if (id != property.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(property);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PropertyExists(property.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "Name", property.LocationId);
            ViewData["StatusId"] = new SelectList(_context.OccupancyStatuses, "Id", "StatusName", property.StatusId);
            return View(property);
        }

        // GET: Properties/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties
                .Include(p => p.Location)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (property == null) return NotFound();

            return View(property);
        }

        // POST: Properties/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PropertyExists(int id)
        {
            return (_context.Properties?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}