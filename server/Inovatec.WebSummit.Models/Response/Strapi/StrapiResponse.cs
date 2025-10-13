namespace Inovatec.WebSummit.Models.Response.Strapi
{
    public class StrapiResponse<T>
    {
        public required List<T> Data { get; set; }
    }
}