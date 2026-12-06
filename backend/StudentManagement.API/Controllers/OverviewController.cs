using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "PasswordChanged")]
    public class OverviewController : ControllerBase
    {
        private readonly IPortalService _portal;

        public OverviewController(IPortalService portal)
        {
            _portal = portal;
        }

        // GET: api/overview  - institute-wide numbers for the home dashboard
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _portal.GetOverviewAsync());
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "PasswordChanged")]
    public class SearchController : ControllerBase
    {
        private readonly IPortalService _portal;

        public SearchController(IPortalService portal)
        {
            _portal = portal;
        }

        // GET: api/search?q=asha  - students, teachers and subjects
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string? q)
            => Ok(await _portal.SearchAsync(q));
    }
}
