using EntidadesCompartidas;
using Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LogicaSolicitud
    {
        public static int Agregar(Solicitud pSolicitud)
        {
            if (pSolicitud is null)
                throw new Exception("Debe ingresar una solicitud");
                     
            else
                PersistenciaSolicitud.Agregar(pSolicitud);

            return PersistenciaSolicitud.Agregar(pSolicitud);
        }

        //agregar
    }
}
