namespace TaskHub.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ContraHash { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public List<Project> Projects { get; set; } = new();
    }
}
