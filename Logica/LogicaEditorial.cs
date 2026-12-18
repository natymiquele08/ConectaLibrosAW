using EntidadesCompartidas;
using Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LogicaEditorial
    {
        public static List<Editorial> ListadoEditorial() => PersistenciaEditorial.ListadoEditorial();

        public static Editorial BuscarEditorial(string pNombreEditorial)
        {
            Editorial editorial = PersistenciaEditorial.BuscarEditorial(pNombreEditorial);
            return editorial;
        }

        public static List<Libro> ListadoLibrosPorEditorial(string nombreEditorial) => PersistenciaEditorial.ListadoLibrosPorEditorial(nombreEditorial);

        public static List<Solicitud> ListadoSolicitudesPorEditorial(string nombreEditorial) => PersistenciaEditorial.ListadoSolicitudesPorEditorial(nombreEditorial);

    }
}
