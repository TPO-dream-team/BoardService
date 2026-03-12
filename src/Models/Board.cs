using System.ComponentModel.DataAnnotations;

namespace src.Models
{
	public class Board
	{
		public Guid Id {  get; set; }
		public DateOnly ExpiryDate { get; set; }
		[Required]
		public Guid UserId { get; set; }
		[Required]
		public Guid MountainId { get; set; }
		[Range(1, int.MaxValue)]
		public int TourTime { get; set; }
		[Range(1,5)]
		public int Difficulty { get; set; }
	}
}