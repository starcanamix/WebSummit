using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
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

        public Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang)
        {
            return _agendaBL.GetAgendasAsync(lang);
        }
    }
}