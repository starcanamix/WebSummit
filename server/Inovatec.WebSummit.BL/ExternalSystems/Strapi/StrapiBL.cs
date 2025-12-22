using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL.ExternalSystems.Strapi
{
    public class StrapiBL : IStrapiBL
    {
        #region Injected services

        private readonly IStrapiProxy _proxy;

        #endregion

        public StrapiBL(IStrapiProxy proxy)
        {
            _proxy = proxy;
        }

        #region Implementations

        public async Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            return await _proxy.GetNewsAsync();
        }

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync()
        {
            return await _proxy.GetAgendasAsync();
        }

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query)
        {
            return await _proxy.GetAgendasSortedAsync(query);
        }
        public async Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId)
        {
            return await _proxy.RegisterAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId)
        {
            return await _proxy.RemoveAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync()
        {
            return await _proxy.GetAllDaysAndPresentersAsync();
        }

        #endregion
    }
}