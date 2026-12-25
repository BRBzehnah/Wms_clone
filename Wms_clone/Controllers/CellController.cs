using Microsoft.AspNetCore.Mvc;
using Wms_clone.Data.DTO.Cell;
using Wms_clone.Services;
using Wms_clone_Data.DTO.Cell;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Wms_clone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CellController : BaseController
    {
        private readonly CellService _cellService;
        public CellController(CellService cellService)
        {
            _cellService = cellService;
        }

        [HttpGet("ListByZoneId/{zoneId}")]
        public async Task<IActionResult> GetCellsByZone(int zoneId, CancellationToken ct)
        {
            return ToIActionResult( await _cellService.GetCellsByZone(zoneId, ct) );
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            return ToIActionResult(await _cellService.GetById(id, ct));
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CellToEdit cellDto, CancellationToken ct)
        {
            return ToIActionResult(await _cellService.Create(cellDto, ct));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CellToEdit cellPatchDto, CancellationToken ct)
        {
            return ToIActionResult(await _cellService.Put(id, cellPatchDto, ct));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return ToIActionResult(await _cellService.Delete(id, ct));
        }
    }
}
