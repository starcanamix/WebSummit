using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface INewsUI
    {
        Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync();
    }
}