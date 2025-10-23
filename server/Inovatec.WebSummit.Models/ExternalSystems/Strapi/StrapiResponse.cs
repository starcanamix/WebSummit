namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class StrapiResponse<T>
    {
        public required T Data { get; set; }
    }
}