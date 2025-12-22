using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface ILectureFeedbackUI
    {
        Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize);
        Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId);
        Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbackAsync(SaveLectureFeedbackRequest request);
        Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(SaveLectureFeedbackRequest request, string feedbackId);
        Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId);
    }
}