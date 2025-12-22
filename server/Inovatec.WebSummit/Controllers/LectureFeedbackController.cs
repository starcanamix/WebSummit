using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/lecture-feedback")]
    [ApiController]
    public class LectureFeedbackController : ControllerBase
    {
        #region InjectedServices

        private readonly ILectureFeedbackUI _lectureFeedbackUI;

        #endregion

        public LectureFeedbackController(ILectureFeedbackUI lectureFeedback)
        {
            _lectureFeedbackUI = lectureFeedback;
        }

        [HttpGet("agenda/{agendaId}")]
        public async Task<IActionResult> GetLectureFeedbacks(string agendaId, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            return Ok(await _lectureFeedbackUI.GetLectureFeedbacksAsync(agendaId, pageIndex, pageSize));
        }

        [HttpGet("{feedbackId}")]
        [Authorize]
        public async Task<IActionResult> GetLectureFeedback(string feedbackId)
        {
            return Ok(await _lectureFeedbackUI.GetLectureFeedbackAsync(feedbackId));
        }

        [HttpPost("")]
        [Authorize]
        public async Task<IActionResult> SaveLectureFeedback([FromBody] SaveLectureFeedbackRequest request)
        {
            return Ok(await _lectureFeedbackUI.SaveLectureFeedbackAsync(request));
        }

        [HttpDelete("{feedbackId}")]
        [Authorize]
        public async Task<IActionResult> DeleteLectureFeedback(string feedbackId)
        {
            return Ok(await _lectureFeedbackUI.DeleteLectureFeedbackAsync(feedbackId));
        }

        [HttpPut("{feedbackId}")]
        [Authorize]
        public async Task<IActionResult> UpdateLectureFeedback([FromBody] SaveLectureFeedbackRequest request, string feedbackId)
        {
            return Ok(await _lectureFeedbackUI.UpdateLectureFeedbackAsync(request, feedbackId));
        }
    }
}