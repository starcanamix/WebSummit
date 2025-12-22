using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class LectureFeedbackUI: ILectureFeedbackUI
    {
        #region Injected services
        
        private readonly ILectureFeedbackBL _lectureFeedbackBL;

        #endregion

        public LectureFeedbackUI(ILectureFeedbackBL lectureFeedbackBL)
        {
            _lectureFeedbackBL = lectureFeedbackBL;
        }

        public Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize)
        {
            return _lectureFeedbackBL.GetLectureFeedbacksAsync(agendaId, pageIndex, pageSize);
        }

        public Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId)
        {
            return _lectureFeedbackBL.GetLectureFeedbackAsync(feedbackId);
        }

        public Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbackAsync(SaveLectureFeedbackRequest request)
        {
            return _lectureFeedbackBL.SaveLectureFeedbackAsync(request);
        }

        public Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(SaveLectureFeedbackRequest request, string feedbackId)
        {
            return _lectureFeedbackBL.UpdateLectureFeedbackAsync(request, feedbackId);
        }

        public Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId)
        {
            return _lectureFeedbackBL.DeleteLectureFeedbackAsync(feedbackId);
        }
    }
}