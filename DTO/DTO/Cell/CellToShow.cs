using Wms_clone.Data.DataModel;

namespace Wms_clone.Data.DTO.Cell
{
    public class CellToShow
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public string? Barcode { get; init; }
        public int? Row { get; init; }
        public int? Rack { get; init; }
        public int ZoneId { get; init; }
        public bool IsBlocked { get; init; }
    }
}
