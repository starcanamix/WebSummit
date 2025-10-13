using Inovatec.WebSummit.InterfacesUI;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/agenda/")]
    [ApiController]
    public class AgendaController : ControllerBase
    {
        #region Services

        private readonly IAgendaUI _agendaUI;

        #endregion

        public AgendaController(IAgendaUI agendaUI)
        {
            _agendaUI = agendaUI;
        }

        [HttpGet("agendas/{lang}")]
        public async Task<IActionResult> GetAgenda(string lang)
        {
            return Ok(await _agendaUI.GetAgendasAsync(lang));
        }
    }
}