using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication_MVC_ITI.DATA;
using WebApplication_MVC_ITI.Models;

namespace WebApplication_MVC_ITI.Controllers
{
	public class StudentController : Controller
	{ 
		private readonly AppDbContext _context;
		private readonly IWebHostEnvironment _webHost;

		public StudentController(AppDbContext context, IWebHostEnvironment webHost)
		{
			_context = context;
			_webHost = webHost;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var students = await _context.Students.Include(s => s.department).ToListAsync();
			return View(students);
		}
		 

		[HttpGet]
		public IActionResult Create()
		{
			ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
			return View();
		}

 		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Student student)
		{
			if (ModelState.IsValid)
			{
 				if (student.ImageFile != null)
				{
					string wwwRootPath = _webHost.WebRootPath;
					string fileName = Guid.NewGuid().ToString() + Path.GetExtension(student.ImageFile.FileName);
					string path = Path.Combine(wwwRootPath + "/Images/", fileName);

					using (var stream = new FileStream(path, FileMode.Create))
					{
						await student.ImageFile.CopyToAsync(stream);
					}

					student.Imge = fileName;
				}

				_context.Add(student);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			return View(student);
		}




		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();

			var student = await _context.Students.FindAsync(id);
			if (student == null) return NotFound();

			ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepID);
			return View(student);
		}
     	[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Student student)
		{
			if (id != student.id) return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					if (student.ImageFile != null)
					{
						string wwwRootPath = _webHost.WebRootPath;
						string fileName = Guid.NewGuid().ToString() + Path.GetExtension(student.ImageFile.FileName);
						string path = Path.Combine(wwwRootPath + "/Images/", fileName);

						using (var stream = new FileStream(path, FileMode.Create))
						{
							await student.ImageFile.CopyToAsync(stream);
						}

						student.Imge = fileName;
					}

					_context.Update(student);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					throw ;
				}
				return RedirectToAction(nameof(Index));
			}
			return View(student);
		}




		[HttpGet]
		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();

			var student = await _context.Students
				.Include(s => s.department)
				.FirstOrDefaultAsync(m => m.id == id);

			if (student == null) return NotFound();

			return View(student);
		}


 		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var student = await _context.Students.FindAsync(id);
			if (student != null)
			{
				_context.Students.Remove(student);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Index));
		}


		[HttpGet]
		public async Task<IActionResult> Details(int? id)
		{
			if (id == null) return NotFound();

			var student = await _context.Students
				.Include(s => s.department)
				.FirstOrDefaultAsync(m => m.id == id);

			if (student == null) return NotFound();

			return View(student);
		}

	}
}
