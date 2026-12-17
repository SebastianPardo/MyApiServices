using Famnances.Core.Security;
using Famnances.Core.Security.Authorization;
using Famnances.DataCore.Entities;
using FamnancesServices.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FamnancesServices.Controllers
{
    [ServiceFilter(typeof(AuthorizeAttribute))]
    [Route("Api/[controller]")]
    [ApiController]
    public class PeriodDatesController : ControllerBase
    {
        IPeriodDatesManager _periodDatesManager;

        public PeriodDatesController(IPeriodDatesManager periodDatesManager)
        {
            _periodDatesManager = periodDatesManager;
        }

        [HttpGet("GetLastPeriod")]
        public async Task<ActionResult<PeriodDates>> GetLastPeriod()
        {
            HttpContext.Items.TryGetValue(Constants.ACCOUNT_ID, out var accountId);
            PeriodDates PeriodDates = _periodDatesManager.GetMostRecent(Guid.Parse(accountId.ToString()));
            return Ok(PeriodDates);
        }

        [HttpGet("GetCurrentPeriod")]
        public async Task<ActionResult<PeriodDates?>> GetCurrentPeriod()
        {
            HttpContext.Items.TryGetValue(Constants.ACCOUNT_ID, out var accountId);
            PeriodDates? PeriodDates = _periodDatesManager.GetByCurrentDay(Guid.Parse(accountId.ToString()));
            return Ok(PeriodDates);

        }

        [HttpGet("GetByDate/{date}")]
        public async Task<ActionResult<PeriodDates?>> GetByDate(DateTime date)
        {
            HttpContext.Items.TryGetValue(Constants.ACCOUNT_ID, out var accountId);
            PeriodDates? PeriodDates = _periodDatesManager.GetByDate(Guid.Parse(accountId.ToString()), date);
            return Ok(PeriodDates);

        }
    }
}
