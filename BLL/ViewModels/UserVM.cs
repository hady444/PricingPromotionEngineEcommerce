namespace BLL.ViewModels
{
    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class CreateUserVM
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUserRolesVM
    {
        public List<string> Roles { get; set; }
    }

    // ── Response DTOs ─────────────────────────────────────────────────────────

    public class UserResponseVM
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public int Points { get; set; }
    }
}
