using Microsoft.EntityFrameworkCore;
using WebApplication_MVC_ITI.Models;

namespace WebApplication_MVC_ITI.DATA
{
	public class AppDbContext:DbContext
	{
		public AppDbContext(DbContextOptions options) : base(options)
		{ }

		public DbSet<Student> Students { get; set; }
		public DbSet<Department> Departments { get; set; }
	}
}



