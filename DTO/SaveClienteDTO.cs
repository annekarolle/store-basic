using StoreWiz.Enums;

namespace StoreWiz.DTO
{
    public class SaveClienteDTO
    {
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public PermitionsTypes Permitions { get; internal set; }
    }
}
