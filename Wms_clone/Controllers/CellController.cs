using Microsoft.AspNetCore.Mvc;
using Wms_clone.Services;
using Wms_clone_Data.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Wms_clone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CellController : ControllerBase
    {
        private readonly CellService _cellService;
        public CellController(CellService cellService)
        {
            _cellService = cellService;
        }
        // GET: api/<ValuesController>
        [HttpGet]
        //public Task<ActionResult<List<>>> GetListByZoneAsync()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<ValuesController>/5
        [HttpGet("ListByZoneId/{zoneId}")]
        public async Task<ActionResult<List<ShortDtoObject>>> GetListByZone(int zoneId, CancellationToken ct)
        {
            var cells = await _cellService.GetListByZone(zoneId, ct);
            return await _cellService.GetListByZone(zoneId, ct);
        }
        [HttpGet("{id}")]
        public async Task<List<ShortDtoObject>> GeById(int zoneId, CancellationToken ct)
        {
            return await _cellService.GetListByZone(zoneId, ct);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
