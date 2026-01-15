using System.ComponentModel.DataAnnotations;

namespace GuestBook._2._0.Models
{
    public class GuestbookEntry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please leave a message.")]
        [StringLength(500)]
        public string Message { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}