using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/agenda/")]
    [ApiController]
    public class AgendaController : ControllerBase
    {
        #region Services

        private readonly IAgendaUI _agendaUI;
        private readonly IUserService _userService;

        #endregion

        public AgendaController(IAgendaUI agendaUI, IUserService userService)
        {
            _agendaUI = agendaUI;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAgendas()
        {
            return Ok(await _agendaUI.GetAgendasAsync());
        }

        [HttpGet("{agendaId}")]
        public async Task<IActionResult> GetAgenda(string agendaId)
        {
            return Ok(await _agendaUI.GetAgendaAsync(agendaId));
        }

        [HttpGet("lecture/{lectureId}")]
        public async Task<IActionResult> GetLecture(string lectureId)
        {
            return Ok(await _agendaUI.GetLectureAsync(lectureId));
        }

        [HttpGet("sorted")]
        public async Task<IActionResult> GetAgendaSorted([FromQuery] AgendaQueryParams query)
        {
            return Ok(await _agendaUI.GetAgendasSortedAsync(query));
        }

        [HttpPut("{agendaId}/participants")]
        [Authorize]
        public async Task<IActionResult> RegisterAgendaParticipant([FromBody] UpdateParticipantRequest model, string agendaId)
        {
            if (_userService.GetCurrentUserId() != model.UserId)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "unauthorized";
                return Ok(arr);
            }

            return Ok(await _agendaUI.RegisterAgendaParticipantAsync(agendaId, model.UserId));
        }

        [HttpDelete("{agendaId}/participants/{userId}")]
        [Authorize]
        public async Task<IActionResult> RemoveAgendaParticipant(string agendaId, int userId)
        {
            if (_userService.GetCurrentUserId() != userId)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = "unauthorized";
                return Ok(arr);
            }

            return Ok(await _agendaUI.RemoveAgendaParticipantAsync(agendaId, userId));
        }

        [HttpGet("days-and-presenters")]
        public async Task<IActionResult> GetAllDaysAndPresenters()
        {
            return Ok(await _agendaUI.GetAllDaysAndPresentersAsync());
        }
    }
}