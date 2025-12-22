using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi
{
    public interface IStrapiBL
    {
        Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize);
        Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId);
        Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId);
        Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId);
        Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbackAsync(SaveLectureFeedbackRequest request);
        Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(SaveLectureFeedbackRequest request, string feedbackId);
        Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync();
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync();

        Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId);
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query);
        Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId);
        Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync();
    }
}