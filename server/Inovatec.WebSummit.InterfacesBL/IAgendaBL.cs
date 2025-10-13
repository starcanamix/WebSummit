using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL
{
    public interface IAgendaBL
    {
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang);
    }
}