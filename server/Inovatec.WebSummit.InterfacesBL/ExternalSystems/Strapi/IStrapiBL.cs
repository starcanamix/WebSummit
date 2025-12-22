using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi
{
    public interface IStrapiBL
    {
        Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync();
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync();
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query);
        Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync();
    }
}