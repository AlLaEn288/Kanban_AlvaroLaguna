using System;

namespace Kanban_AlvaroLaguna // Corregido
{
    public class TaskModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
    }
}
