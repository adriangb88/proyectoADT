using Incidencias_AccesoDatos;
using Incidencias_Entidades;
using System.Configuration;
using System.Data.Odbc;

namespace Incidencias_LogicaNegocio
{
    /*Esta capa se encarga de validar los datos procedentes de la capa de presentacion
     Envia los datos a la capa presentacion mediante un objeto EIncidencias
     De la capa de Logica de negocio va a la de AccesoDatos
    + REFERENCIA*/
    public class LIncidencias
    {
        ADIncidencias adIncidencias;

        public LIncidencias()
        {
            this.adIncidencias = new ADIncidencias();
        }

        public void GrabarIncidencia(EIncidencias incidencia)
        {
            if (validarDatos(incidencia))
            {
                adIncidencias.ModificarEnBaseDeDatos(incidencia);
            }
            else
            {
                throw new Exception("Los datos no cumplen con los requisitos");
            }
        }

        public bool ModificarIncidencia(EIncidencias incidencia)
        {
            // Aquí podrías validar los datos primero
            return adIncidencias.ModificarEnBaseDeDatos(incidencia);
        }

        public bool EliminarIncidencia(EIncidencias incidencia)
        {
            adIncidencias.ConectarBaseDeDatos();
            bool resultadoBorrado = adIncidencias.EliminarEnBaseDeDatos(incidencia);
            adIncidencias.DesconectarbasdeDedatos();

            /*Si se borro con exito tiene que devolver un true sino un false*/
            return resultadoBorrado;
        }

        private bool validarDatos(EIncidencias incidencia)
        {
            if (incidencia == null) return false;

            if (string.IsNullOrWhiteSpace(incidencia.Titulo)) return false;
            if (string.IsNullOrWhiteSpace(incidencia.Categoria)) return false;
            if (string.IsNullOrWhiteSpace(incidencia.Estado)) return false;
            if (string.IsNullOrWhiteSpace(incidencia.Urgencia)) return false;
            if (string.IsNullOrWhiteSpace(incidencia.Ubicacion)) return false;

            if (incidencia.Id <= 0) return false;

            if (incidencia.Fecha > DateTime.Now) return false;

            return true;
        } 

        public void ExportarIncidencia(EIncidencias incidencia, String ruta)
        {
            /*Lo que se haya seleccionado en el Grid tiene que ser almacenando en un .txt, se tiene que almacenar
             * en la carpeta del proyecto (hay un metodo implementado en C# para ello)*/
        }

        public List<EIncidencias> ObtenerIncidenciasFiltradas(string categoria, string urgencia, string ubicacion)
        {
            List<EIncidencias> lista = new List<EIncidencias>();

            string connectionString = ConfigurationManager.ConnectionStrings["CadenaConexionODBC"].ConnectionString;

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                connection.Open();

                // Construimos la consulta dinámicamente
                string query = "SELECT * FROM Incidencias WHERE 1=1";

                // Añadir filtros si fueron seleccionados
                if (!string.IsNullOrWhiteSpace(categoria))
                    query += " AND Categoria = ?";
                
                if (!string.IsNullOrWhiteSpace(ubicacion))
                    query += " AND Ubicacion = ?";

                if (!string.IsNullOrWhiteSpace(urgencia))
                    query += " AND Urgencia = ?";



                using (OdbcCommand cmd = new OdbcCommand(query, connection))
                {
                    // Añadir parámetros en orden EXACTO
                    if (!string.IsNullOrWhiteSpace(categoria))
                        cmd.Parameters.AddWithValue("@Categoria", categoria);

                    if (!string.IsNullOrWhiteSpace(urgencia))
                        cmd.Parameters.AddWithValue("@Urgencia", urgencia);

                    if (!string.IsNullOrWhiteSpace(ubicacion))
                        cmd.Parameters.AddWithValue("@Ubicacion", ubicacion);

                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new EIncidencias(
                                Convert.ToInt32(reader.GetValue(0)),
                                reader.GetValue(1).ToString(),
                                reader.GetValue(2).ToString(),
                                reader.GetValue(3).ToString(),
                                reader.GetValue(4).ToString(),
                                reader.GetValue(5).ToString(),
                                Convert.ToDateTime(reader.GetValue(6)), // convierte texto → fecha
                                reader.GetValue(7).ToString()
                            ));
                        }
                    }
                }
            }

            return lista;
        }

        public List<EIncidencias> ObtenerTodasLasIncidencias()
        {
            List<EIncidencias> lista = new List<EIncidencias>();

            string connectionString = ConfigurationManager.ConnectionStrings["CadenaConexionODBC"].ConnectionString;

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Id, Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion FROM Incidencias";

                using (OdbcCommand cmd = new OdbcCommand(query, connection))
                {
                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int Id = int.Parse(reader.GetString(0));
                            string Titulo = reader.GetString(1);
                            string Descripcion = reader.GetString(2);
                            string Categoria = reader.GetString(3);
                            string Estado = reader.GetString(4);
                            string Urgencia = reader.GetString(5);
                            DateTime Fecha = Convert.ToDateTime(reader.GetString(6));  // Si da error, usa Convert.ToDateTime(reader.GetString(6))
                            string Ubicacion = reader.GetString(7);

                            lista.Add(new EIncidencias(Id,Titulo,Descripcion,Categoria,Estado,Urgencia,Fecha,Ubicacion));
                        }
                    }
                }
            }

            return lista;
        }

        public List<EIncidencias> OrdenarIncidencias(List<EIncidencias> incidencias, string criterioOrden)
        {
            switch (criterioOrden)
            {
                case "Fecha":
                    return incidencias.OrderBy(i => i.Fecha).ToList();
                case "Id":
                    return incidencias.OrderBy(i => i.Id).ToList();
                case "Urgencia":
                    return incidencias.OrderBy(i => i.Urgencia).ToList();
                default:
                    return incidencias;
            }
        }
    }
}
