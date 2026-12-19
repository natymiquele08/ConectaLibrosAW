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
    public class PersistenciaLibro
    {
        //Agregar LIBRO
        public static int Agregar(Libro pLibro)
        
        {
            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("AgregarLibro", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;

            oComando.Parameters.Add("@ISBNLibro", SqlDbType.VarChar, 13).Value = pLibro.ISBN;
            oComando.Parameters.Add("@NombreL", SqlDbType.VarChar, 30).Value = pLibro.NombreLibro;
            oComando.Parameters.Add("@Resena", SqlDbType.VarChar, 100).Value = pLibro.Resenia;
            oComando.Parameters.Add("@Genero", SqlDbType.VarChar, 30).Value = pLibro.Genero;
            oComando.Parameters.Add("@StockActual", SqlDbType.Int).Value = pLibro.StockActual;
            oComando.Parameters.Add("@CodigoInternoAutor", SqlDbType.VarChar, 10).Value = pLibro.Aut.CodigoInternoAutor;
            oComando.Parameters.Add("@NombreEditorial", SqlDbType.VarChar, 20).Value = pLibro.Edi.NombreEditorial;

            SqlParameter oRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            oRetorno.Direction = ParameterDirection.ReturnValue;
            oComando.Parameters.Add(oRetorno);

            
            int resultado = 0;

            try
            {
                oConexion.Open();
                oComando.ExecuteNonQuery();

                resultado = (int)oRetorno.Value; //el valor que devuelve el procedimiento almacenado

                if (resultado == -1)
                    throw new Exception("Ya existe un libro con ese ISBN");
                else if (resultado == -2)
                    throw new Exception("No existe ese autor");
                else if (resultado == -3)
                    throw new Exception("No existe esa editorial");
                else if (resultado == -4)
                    throw new Exception("El stock no puede ser negativo");
                else if (resultado == -5)
                    throw new Exception("Ocurrio un error inesperado");


            }
            catch (Exception ex)
            {

                throw new Exception("Error al agregar el libro " + ex.Message);
            }
            finally
            {
                oConexion.Close();
            }

            return resultado;

        }

        public static List<Libro> ListadoLibro()
        {
            List<Libro> colLibros = new List<Libro>();

            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("ListadoLibro", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;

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

        //buscar libro
        public static Libro BuscarLibro(string pISBNLibro)
        {
            Libro oLibro = null;

            SqlConnection oConexion = new SqlConnection(Conexion.STR);
            SqlCommand oComando = new SqlCommand("BuscarLibro", oConexion);
            oComando.CommandType = CommandType.StoredProcedure;
            oComando.Parameters.AddWithValue("@ISBNLibro", pISBNLibro);

            try
            {
                oConexion.Open();
                SqlDataReader oReader = oComando.ExecuteReader();

                if (oReader.HasRows)
                {
                    if (oReader.Read())
                    {
                        oLibro = new Libro(
                            oReader["ISBNLibro"].ToString(),
                            oReader["NombreL"].ToString(),
                            oReader["Resena"].ToString(),
                            oReader["Genero"].ToString(),
                            Convert.ToInt32(oReader["StockActual"]),
                            PersistenciaAutor.BuscarAutor(oReader["CodigoInternoAutor"].ToString()),
                            PersistenciaEditorial.BuscarEditorial(oReader["NombreEditorial"].ToString())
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
            return oLibro;
        }
    }
}
