using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems;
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
        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang)
        {
            return await _strapiBL.GetAgendasAsync(lang);
        }
    }
}