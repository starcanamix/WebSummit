using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi
{
    public interface IStrapiProxy
    {
        Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize);

        Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId);

        Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbacksAsync(LectureFeedbackDTO lectureFeedbackDTO);

        Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(LectureFeedbackDTO lectureFeedbackDTO, string feedbackId);

        Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId);

        Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync();

        Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId);

        /// <summary>
        /// Retrieves a list of agendas from the external Strapi service for the specified language.
        /// </summary>
        /// <param name="lang">The language code used to filter agendas by locale (e.g., "en", "fr", "sr").</param>
        /// <returns>
        /// An <see cref="ActionResultResponse{List{AgendaModel}}"/> containing the list of agendas if the request is successful,
        /// or an json key indicating the reason for failure (e.g., "badRequest", "notFound", "unknownError").
        /// </returns>
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync();

        Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId);

        /// <summary>
        /// Fetches a sorted list of agenda items from the Strapi API based on query parameters.
        /// Handles authentication via JWT and retrieves the total count separately.
        /// </summary>
        /// <param name="query">Query parameters used to filter and sort agenda items.</param>
        /// <returns>An ActionResultResponse containing a list of AgendaModel objects and the total count.</returns>
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query);

        /// <summary>
        /// Registers a user as a participant for a specific agenda item in Strapi.
        /// Sends a PUT request with the participant payload.
        /// </summary>
        /// <param name="agendaId">The ID of the agenda item to register for.</param>
        /// <param name="userId">The ID of the user to be registered as a participant.</param>
        /// <returns>An ActionResultResponse containing a success message or error if already participating.</returns>
        Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId);

        /// <summary>
        /// Retrieves the list of participants for a specific agenda item from Strapi.
        /// Uses the populate query to include participant data in the response.
        /// </summary>
        /// <param name="agendaId">The ID of the agenda item whose participants are being retrieved.</param>
        /// <returns>An ActionResultResponse containing a list of ParticipantModel objects or error details.</returns>
        Task<ActionResultResponse<List<ParticipantModel>>> GetAgendaParticipantsAsync(string agendaId);

        /// <summary>
        /// Removes a user from the list of participants for a specific agenda item in Strapi.
        /// Sends a PUT request with the updated participant payload.
        /// </summary>
        /// <param name="agendaId">The ID of the agenda item to unregister from.</param>
        /// <param name="userId">The ID of the user to be removed from the participant list.</param>
        /// <returns>An ActionResultResponse containing a success message or error if not participating.</returns>
        Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId);

        /// <summary>
        /// Retrieves all agenda days and presenters.
        /// </summary>
        /// <returns>
        /// An <see cref="ActionResultResponse{T}"/> containing a list of <see cref="AgendaDaysAndPresentersModel"/> 
        /// if the request is successful; otherwise, contains error information.
        /// </returns>
        Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync();
    }
}