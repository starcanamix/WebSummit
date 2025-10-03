using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Models.ViewModels
{
    public class UploadProfilePictureModel
    {

        [FromForm]
        public IFormFile File { get; set; }

        [FromForm]
        public int UserId { get; set; }

        [FromForm]
        public string? MimeType { get; set; } = string.Empty;
    }
}
