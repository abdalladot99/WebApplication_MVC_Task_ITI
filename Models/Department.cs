using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication_MVC_ITI.Models
{
	public class Department
	{ 
		public int Id { get; set; }

		[StringLength(50)]
		public string Name { get; set; }
		[StringLength(200)]
		public string? Description { get; set; }

		public DateTime? CreationDate { get; set; }

		public virtual ICollection<Student>? Students { get; set; }
	}
}
