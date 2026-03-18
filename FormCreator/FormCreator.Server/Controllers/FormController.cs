using Domain.Interfaces;
using Domain.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FormCreator.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FormController : ControllerBase
    {
        private readonly IFormService _formService;
        public FormController(IFormService formService)
        {
            _formService = formService;
        }
        [HttpGet("QueryFormList")]
        public async Task<IActionResult> QueryFormList()
        {
            return Ok(await _formService.QueryFormList());
        }

        [HttpPost("CreateForm")]
        public async Task CreateForm(CreateFormParam param)
        {
            await _formService.CreateForm(param);
        }

        [HttpPost("DeleteForm")]
        public async Task DeleteForm(DeleteFormParam param)
        {
            await _formService.DeleteForm(param);
        }
    }
}
