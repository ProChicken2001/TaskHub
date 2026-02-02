namespace TaskHub.Models
{
    public class TaskItem
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public Guid ProyectoId { get; set; }

        public Project? Proyecto { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int Estado { get; set; } = 0;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
