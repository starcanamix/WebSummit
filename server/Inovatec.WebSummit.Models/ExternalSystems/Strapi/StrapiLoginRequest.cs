namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class StrapiLoginRequest
    {
        public required string identifier { get; set; }
        public required string password { get; set; }
    }
}