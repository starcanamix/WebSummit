using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface INewsBL
    {
        Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync();
    }
}