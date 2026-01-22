using System;

namespace Kanban_AlvaroLaguna
{
    public class TaskModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; } // "Pendiente", "En Proceso", "Completado"

        // Nuevos campos para el informe
        public string Prioridad { get; set; } = "Media"; // "Alta", "Media", "Baja"
        public string Responsable { get; set; } = "Sin asignar";
    }
}