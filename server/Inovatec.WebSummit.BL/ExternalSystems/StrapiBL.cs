using Inovatec.WebSummit.InterfacesBL.ExternalSystems;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL.ExternalSystems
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

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang)
        {
            return await _proxy.GetAgendasAsync(lang);
        }
    }
}