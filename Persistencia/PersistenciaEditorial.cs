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
    public class PersistenciaEditorial
    {
        public static List<Editorial> ListadoEditorial ()
        {
            List<Editorial> colEditorial = new List<Editorial>();

            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("ListadoEditoriales", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;

            try
            {
                oConexion.Open();
                SqlDataReader oReader = oComando.ExecuteReader();

                if (oReader.HasRows)
                {
                    while (oReader.Read())
                    {
                        Editorial oEditorial = new Editorial(
                            oReader["NombreEditorial"].ToString(),
                            oReader["DireccionE"].ToString(),
                            oReader["CiudadE"].ToString(),
                            Convert.ToInt16(oReader["Antiguedad"])
                            );

                        colEditorial.Add(oEditorial);
                    }
                }
                oReader.Close();

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
            finally
            {
                oConexion.Close();
            }

            return colEditorial;
        }

        public static Editorial BuscarEditorial(string pNombreEditorial)
        {
            Editorial oEditorial = null;

            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("BuscarEditorial", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;
            oComando.Parameters.AddWithValue("@NombreEditorial", pNombreEditorial);

            try
            {
                oConexion.Open();
                SqlDataReader oReader = oComando.ExecuteReader();

                if (oReader.HasRows)
                {
                    if (oReader.Read())
                    {
                        oEditorial = new Editorial(
                            oReader["NombreEditorial"].ToString(),
                            oReader["DireccionE"].ToString(),
                            oReader["CiudadE"].ToString(),
                            Convert.ToInt32(oReader["Antiguedad"])

                            );
                    }
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                oConexion.Close();
            }
            return oEditorial;
        }

        //Listado de libros por editorial
        public static List<Libro> ListadoLibrosPorEditorial(string pNombreEditorial)
        {
            List<Libro> colLibros = new List<Libro>();
            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("LibrosEditoriales", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;
            oComando.Parameters.AddWithValue("@NombreEditorial", pNombreEditorial);
            try
            {
                oConexion.Open();
                SqlDataReader oReader = oComando.ExecuteReader();
                if (oReader.HasRows)
                {
                    while (oReader.Read())
                    {
                        Libro oLibro = new Libro(
                             oReader["ISBNLibro"].ToString(),
                             oReader["NombreL"].ToString(),
                             oReader["Resena"].ToString(),
                             oReader["Genero"].ToString(),
                             Convert.ToInt32(oReader["StockActual"]),
                             PersistenciaAutor.BuscarAutor(oReader["CodigoInternoAutor"].ToString()),
                             PersistenciaEditorial.BuscarEditorial(oReader["NombreEditorial"].ToString())
                             );

                        colLibros.Add(oLibro);
                    }
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                oConexion.Close();
            }
            return colLibros;
        }

        //Listado de solicitudes por editorial
        public static List<Solicitud> ListadoSolicitudesPorEditorial(string pNombreEditorial)
        {
            List<Solicitud> colSolicitudes = new List<Solicitud>();
            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("ListadoSolicitudesXEditoriales", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;
            oComando.Parameters.AddWithValue("@NombreEditorial", pNombreEditorial);
            try
            {
                oConexion.Open();
                SqlDataReader oReader = oComando.ExecuteReader();
                if (oReader.HasRows)
                {
                    while (oReader.Read())
                    {
                        Solicitud oSolicitud = new Solicitud(
                             Convert.ToInt32(oReader["ID"]),
                             Convert.ToDateTime(oReader["FechaA"]),
                             Convert.ToDateTime(oReader["FechaEntrega"]),
                             Convert.ToInt32(oReader["CantUnidadesSol"]),
                             PersistenciaLibreria.BuscarLibreria(oReader["RUTLibrerias"].ToString()),
                             PersistenciaLibro.BuscarLibro(oReader["ISBNLibro"].ToString())
                             );

                        colSolicitudes.Add(oSolicitud);
                    }
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                oConexion.Close();
            }
            return colSolicitudes;
        }
    }
}
