using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class CreatGameDTO
    {
        [Required(ErrorMessage = "Title is Required.")]
        [StringLength(50, ErrorMessage = "Title cannot exeed 50 characters.")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Slug is required.")]
        public required string Slug { get; set; }
        [Required(ErrorMessage = "Developer is Required.")]
        [StringLength(50, ErrorMessage = " Developer cannot exceed 50 characters")]
        public required string Developer { get; set; }

        public int ReleaseYear { get; set; }
        [Required (ErrorMessage ="Game Type is Require")]
        public required string GameType { get; set; }
    }
}
