using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems
{
    public interface IStrapiProxy
    {
        /// <summary>
        /// Retrieves a list of agendas from the external Strapi service for the specified language.
        /// </summary>
        /// <param name="lang">The language code used to filter agendas by locale (e.g., "en", "fr", "sr").</param>
        /// <returns>
        /// An <see cref="ActionResultResponse{List{AgendaModel}}"/> containing the list of agendas if the request is successful,
        /// or an json key indicating the reason for failure (e.g., "badRequest", "notFound", "unknownError").
        /// </returns>
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang);
    }
}