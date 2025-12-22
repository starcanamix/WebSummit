using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL
{
    public class NewsBL: INewsBL
    {
        #region Injected services

        private readonly IStrapiBL _strapiBL;

        #endregion

        public NewsBL(IStrapiBL strapiBL)
        {
            _strapiBL = strapiBL;
        }

        #region Implementations

        public async Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            return await _strapiBL.GetNewsAsync();
        }

        #endregion
    }
}
