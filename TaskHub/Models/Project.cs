namespace TaskHub.Models
{
    public class Project
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Nombre { get; set; } = string.Empty;

        public Guid UsuarioId { get; set; }

        public User? Usuario { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public List<TaskItem> Tasks { get; set; } = new();
    }
}
