using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesUI
{
    public interface IAgendaUI
    {
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang);
    }
}