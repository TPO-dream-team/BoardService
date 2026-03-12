using System.ComponentModel.DataAnnotations;

namespace src.Models
{
	public class BoardChat
	{
		public Guid Id { get; set; }
		[Required]
		public Guid UserId { get; set; }
		[Required]
		public Guid BoardId { get; set; } // Foreign Key
		public string? Message { get; set; }
		public DateTime Timestamp { get; set; }

	}
}