namespace Inovatec.WebSummit.Models.Entity
{
    public partial class FileStorage
    {
        public string? ConvertToBase64()
        {
            if (ObjectData == null || string.IsNullOrEmpty(MimeType))
                return null;

            string base64String = Convert.ToBase64String(ObjectData);
            return $"data:{MimeType}; base64,{base64String}";
        }
    }
}