using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication_MVC_ITI.Models
{
	public class Student
	{
		[Key]
		public int id { get; set; }
		[Required]
		[StringLength(100)]
		public string FullName { get; set; }
		[Range(20, 25)]
		public int Age { get; set; }
		[StringLength(200)]
		public string? Address { get; set; }
		public string? Imge { get; set; }

		[NotMapped]
		public IFormFile? ImageFile { get; set; }

		[EmailAddress]
		public string? Email { get; set; }

		[ForeignKey("department")]
		public int? DepID { get; set; }
		public virtual Department? department { get; set; }
	}
}
