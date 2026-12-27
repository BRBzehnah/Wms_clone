using Microsoft.AspNetCore.Mvc;
using Wms_clone.Services;
using Wms_clone_Data.DTO.Cell;
using Wms_clone_Data.DTO.Warehouse;

namespace Wms_clone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : BaseController
    {
        private readonly WhService _whService;
        public WarehouseController(WhService whService)
        {
            _whService = whService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            return ToIActionResult(await _whService.GetById(id, ct));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            return ToIActionResult(await _whService.GetAll(ct));
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] WhToEdit whDto, CancellationToken ct)
        {
            return ToIActionResult(await _whService.Create(whDto, ct));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] WhToEdit whDto, CancellationToken ct)
        {
            return ToIActionResult(await _whService.Put(id, whDto, ct));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return ToIActionResult(await _whService.Delete(id, ct));
        }
    }
}
