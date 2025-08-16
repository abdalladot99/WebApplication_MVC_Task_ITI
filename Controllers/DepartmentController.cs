using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication_MVC_ITI.DATA;
using WebApplication_MVC_ITI.Models;

namespace WebApplication_MVC_ITI.Controllers
{
	public class DepartmentController : Controller
	{
		
		private readonly AppDbContext _context;

		public DepartmentController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			return View(await _context.Departments.ToListAsync());
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

 		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Department department)
		{
			if (ModelState.IsValid)
			{
				department.CreationDate = DateTime.Now;
				_context.Add(department);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			return View(department);
		}




		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();

			var department = await _context.Departments.FindAsync(id);
			if (department == null) return NotFound();

			return View(department);
		}

 		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Department department)
		{
			if (id != department.Id) return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(department);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					throw;
				}
				return RedirectToAction(nameof(Index));
			}
			return View(department);
		}

		[HttpGet]
		public async Task<IActionResult> Details(int? id)
		{
			if (id == null) return NotFound();

			var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
			if (department == null) return NotFound();

			return View(department);
		}



		[HttpGet]
		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();

			var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
			if (department == null) return NotFound();

			return View(department);
		}

 		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var department = await _context.Departments.FindAsync(id);
			if (department != null)
			{
				_context.Departments.Remove(department);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Index));
		}
	}
}
