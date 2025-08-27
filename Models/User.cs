using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BincomTest.Models
{
    public class User
    {

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public required string Experience { get; set; }
        public required string Qualification { get; set; }

        public string? ImageFile { get; set; }

        [NotMappedAttribute]
        public IFormFile? ImageForm { get; set; }

        [NotMappedAttribute]
        public string ImageFullUrl => $"/uploads/{ImageFile}";


    }
}
