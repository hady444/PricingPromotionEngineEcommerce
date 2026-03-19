namespace BLL.ViewModels
{
    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class UpdateInventoryVM
    {
        public int Stock { get; set; }
        public string Warehouse { get; set; }
    }

    // ── Response DTOs ─────────────────────────────────────────────────────────

    public class InventoryResponseVM
    {
        public int ProductId { get; set; }
        public int Stock { get; set; }
        public string Warehouse { get; set; }
    }
}
