using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class AgendaBL : IAgendaBL
    {
        #region Injected services

        private readonly IStrapiBL _strapiBL;

        #endregion

        public AgendaBL(IStrapiBL strapiBL)
        {
            _strapiBL = strapiBL;
        }

        #region Implementations

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync()
        {
            return await _strapiBL.GetAgendasAsync();
        }
        public async Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            return await _strapiBL.GetNewsAsync();
        }

        public async Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId)
        {
            return await _strapiBL.GetAgendaAsync(agendaId);
        }

        public async Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId)
        {
            return await _strapiBL.GetLectureAsync(lectureId);
        }

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query)
        {
            return await _strapiBL.GetAgendasSortedAsync(query);
        }

        public async Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId)
        {
            return await _strapiBL.RegisterAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId)
        {
            return await _strapiBL.RemoveAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync()
        {
            return await _strapiBL.GetAllDaysAndPresentersAsync();
        }

        #endregion
    }
}