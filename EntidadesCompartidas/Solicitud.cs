using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadesCompartidas
{
    public class Solicitud
    {
        public int ID { get; set; }
        public DateTime FechaActual { get; set; }
        public DateTime FechaEntrega { get; set; }
        public int Cantidad { get; set; }

        public Libreria Libreria_Solicitud { get; set; }

        public Libro Libro_Solicitud { get; set; }

        public Solicitud() { }

        public Solicitud(int id, DateTime fechaActual, DateTime fechaEntrega, int cantidad, Libreria libreria, Libro libro) 
        {
            ID = id;
            FechaActual = fechaActual;
            FechaEntrega = fechaEntrega;
            Cantidad = cantidad;
            Libreria_Solicitud = libreria;
            Libro_Solicitud = libro;
            Validar();
        }

        public void Validar()
        {
            if (Libreria_Solicitud == null)
                throw new Exception("Debe seleccionar una librería válida");
            if (Libro_Solicitud == null)
                throw new Exception("Debe seleccionar un libro válido");
            if (ID < 0)
                throw new Exception("El ID no puede ser negativo");
            if (FechaEntrega < FechaActual.AddHours(24))
                throw new Exception("La fecha de entrega debe ser al menos 24 horas posterior a la solicitud");
            if (Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero");
            if (Libro_Solicitud.StockActual <= 0)
                throw new Exception("El libro seleccionado no tiene stock disponible");
            
        }
    }
}
