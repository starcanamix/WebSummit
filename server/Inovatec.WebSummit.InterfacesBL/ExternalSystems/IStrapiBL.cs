using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems
{
    public interface IStrapiBL
    {
        Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang);
    }
}