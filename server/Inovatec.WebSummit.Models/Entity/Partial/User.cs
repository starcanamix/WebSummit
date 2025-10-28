using System.ComponentModel.DataAnnotations.Schema;

namespace Inovatec.WebSummit.Models.Entity
{
    public partial class User
    {
        [NotMapped]
        public byte[]? ProfilePictureFile { get; set; }

        [NotMapped]
        public string? MimeType { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}