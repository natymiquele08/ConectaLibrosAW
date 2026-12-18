using EntidadesCompartidas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public class PersistenciaSolicitud
    {
        //Agregar SOLICITUD
        public static int Agregar(Solicitud pSolicitud)

        {
            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("AgregarSolicitud", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;

            oComando.Parameters.Add("@FechaEntrega", SqlDbType.DateTime).Value = pSolicitud.FechaEntrega;
            oComando.Parameters.Add("@CantUnidadesSol", SqlDbType.Int).Value = pSolicitud.Cantidad;
            oComando.Parameters.Add("@RUTLibrerias", SqlDbType.VarChar, 12).Value = pSolicitud.Libreria_Solicitud.RUT;
            oComando.Parameters.Add("@ISBNLibro", SqlDbType.VarChar, 13).Value = pSolicitud.Libro_Solicitud.ISBN;
            

            SqlParameter oRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            oRetorno.Direction = ParameterDirection.ReturnValue;
            oComando.Parameters.Add(oRetorno);


            int resultado = 0;

            try
            {
                oConexion.Open();
                oComando.ExecuteNonQuery();

                resultado = (int)oRetorno.Value; 

                if (resultado == -1)
                    throw new Exception("No existe la libreria");
                else if (resultado == -2)
                    throw new Exception("No existe el libro");
                else if (resultado == -3)
                    throw new Exception("No pasaron 24 horas de la solicitud");
                else if (resultado == -4)
                    throw new Exception("No hay stock del libro solicitado");
                else if (resultado == -5)
                    throw new Exception("Ocurrio un error inesperado");
                else if (resultado == -6)
                    throw new Exception("Ocurrio un error inesperado");


            }
            catch (Exception ex)
            {

                throw new Exception("Error al agregar la solicitud " + ex.Message);
            }
            finally
            {
                oConexion.Close();
            }

            return resultado;

        }
    }
}
