using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class AgendaUI : IAgendaUI
    {
        #region Injected services

        private readonly IAgendaBL _agendaBL;

        #endregion

        public AgendaUI(IAgendaBL agendaBL)
        {
            _agendaBL = agendaBL;
        }

        #region Implementation of IAgendaUI

        public Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync()
        {
            return _agendaBL.GetAgendasAsync();
        }

        public Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId)
        {
            return _agendaBL.GetAgendaAsync(agendaId);
        }

        public Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId)
        {
            return _agendaBL.GetLectureAsync(lectureId);
        }
        public Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query)
        {
            return _agendaBL.GetAgendasSortedAsync(query);
        }
        
        public Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId)
        {
            return _agendaBL.RegisterAgendaParticipantAsync(agendaId, userId);
        }

        public Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId)
        {
            return _agendaBL.RemoveAgendaParticipantAsync(agendaId, userId);
        }

        public Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync()
        {
            return _agendaBL.GetAllDaysAndPresentersAsync();
        }

        #endregion
    }
}