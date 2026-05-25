using System.ComponentModel.DataAnnotations;

namespace LibraryCodeFirst.Models
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }

        [Required]
        public string GenreName { get; set; }

        public ICollection<Book>?Books { get; set; }
    }
}