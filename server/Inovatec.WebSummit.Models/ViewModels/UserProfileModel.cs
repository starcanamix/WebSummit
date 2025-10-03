using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.Models.ViewModels
{
    public class UserProfileModel
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? JobTitle { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string? Department { get; set; } = string.Empty;
        public string? OfficeLocation { get; set; } = string.Empty;
        public string? Position { get; set; } = string.Empty;
        public int? ProfilePicture { get; set; } = 0;
        public byte[]? ProfilePictureFile { get; set; }
        public string? MimeType { get; set; } = string.Empty;
    }
}
