using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IAgendaBL
    {
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync();
        Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId);
        Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId);
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query);
        Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync();
    }
}