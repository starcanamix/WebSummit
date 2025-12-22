using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.UI
{
    public class NewsUI: INewsUI
    {
        #region Injected services

        private readonly INewsBL _newsBL;

        #endregion

        public NewsUI(INewsBL newsBL)
        {
            _newsBL = newsBL;
        }

        #region Implementation of IAgendaUI

        public Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            return _newsBL.GetNewsAsync();
        }

        #endregion
    }
}