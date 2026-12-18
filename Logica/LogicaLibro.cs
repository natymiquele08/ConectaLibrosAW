using EntidadesCompartidas;
using Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LogicaLibro
    {
        public static void Agregar(Libro pLibro)
        {
            if (pLibro is null)
                throw new Exception("Debe ingresar un libro");

            else
                PersistenciaLibro.Agregar(pLibro);
        }

        public static List<Libro> ListadoLibro() => PersistenciaLibro.ListadoLibro();

        public static Libro BuscarLibro(string pISBN)
        {
            if (string.IsNullOrEmpty(pISBN))
                throw new Exception("Debe ingresar un ISBN");

            else
                return PersistenciaLibro.BuscarLibro(pISBN);
        }
    }
}
