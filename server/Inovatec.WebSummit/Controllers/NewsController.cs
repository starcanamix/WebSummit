using Inovatec.WebSummit.InterfacesUI;
using Microsoft.AspNetCore.Mvc;

namespace Inovatec.WebSummit.Controllers
{
    [Route("api/news")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        #region Services

        private readonly INewsUI _newsUI;


        #endregion

        public NewsController(INewsUI newsUI)
        {
            _newsUI = newsUI;
        }

        [HttpGet]
        public async Task<IActionResult> GetNews()
        {
            return Ok(await _newsUI.GetNewsAsync());
        }
    }
}