using DAL.Models;

namespace BLL.ViewModels
{
    public class CreateCategoryVM
    {
        public string Name { get; set; }
        public int? ParentId { get; set; }
        public string? Description { get; set; }
    }
}
