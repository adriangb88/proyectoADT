using System.Configuration;
using System.Data.Odbc;
using Incidencias_Entidades;

namespace Incidencias_AccesoDatos
{
    /*Esta capa se encarga de grabar los datos en la base de datos.
     * Estos datos estaran en un objeto tipo EIncidencia.
     + REFERENCIA*/
    public class ADIncidencias
    {
        /*"CadenaConexionODBC" esta en App.Config*/
        /*Instale el ConfigurationManager*/
        private string cadenaConexion = null;
        private OdbcConnection odbcConnection;
        public ADIncidencias() 
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["CadenaConexionODBC"].ConnectionString; //Esto ponía CadenaConexionODB en vez de CadenaConexionODBC -Rvp
            odbcConnection = new OdbcConnection(cadenaConexion);
        }
        public void ConectarBaseDeDatos()
        {
            odbcConnection.Open();
        }
        public void DesconectarbasdeDedatos()
        {
            odbcConnection.Close();
        }
        public bool ModificarEnBaseDeDatos(EIncidencias incidencia)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["CadenaConexionODBC"].ConnectionString;

                using (OdbcConnection connection = new OdbcConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Incidencias 
                             SET Titulo = ?, Descripcion = ?, Categoria = ?, Estado = ?, Urgencia = ?, Fecha = ?, Ubicacion = ?
                             WHERE Id = ?";

                    using (OdbcCommand cmd = new OdbcCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Titulo", incidencia.Titulo);
                        cmd.Parameters.AddWithValue("@Descripcion", incidencia.Descripcion);
                        cmd.Parameters.AddWithValue("@Categoria", incidencia.Categoria);
                        cmd.Parameters.AddWithValue("@Estado", incidencia.Estado);
                        cmd.Parameters.AddWithValue("@Urgencia", incidencia.Urgencia);
                        cmd.Parameters.AddWithValue("@Fecha", incidencia.Fecha);
                        cmd.Parameters.AddWithValue("@Ubicacion", incidencia.Ubicacion);
                        cmd.Parameters.AddWithValue("@Id", incidencia.Id);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool EliminarEnBaseDeDatos(EIncidencias incidencias)
        {

            using (OdbcCommand odbcCommand = new OdbcCommand())
            {
                odbcCommand.Connection = odbcConnection;
                odbcCommand.CommandText = "DELETE FROM Incidencias WHERE Id = ?";
                
                /*Una forma limpia para añadir parametros, ademas no hace falta especificar el limite de caracteres o el tipo*/
                odbcCommand.Parameters.AddWithValue("@Id", incidencias.Id);

                /*Obtenemos todas las filas afectadas*/
                int filasBorradas = odbcCommand.ExecuteNonQuery();

                if (filasBorradas == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        public void ExportarIncidencia(EIncidencias incidencia, string ruta)
        {
            if (incidencia == null)
                throw new Exception("No hay incidencia para exportar.");

            string contenido =
                $"ID: {incidencia.Id}\n" +
                $"Título: {incidencia.Titulo}\n" +
                $"Categoría: {incidencia.Categoria}\n" +
                $"Estado: {incidencia.Estado}\n" +
                $"Urgencia: {incidencia.Urgencia}\n" +
                $"Fecha: {incidencia.Fecha}\n" +
                $"Ubicación: {incidencia.Ubicacion}";

            File.WriteAllText(ruta, contenido);
        }

    }
}
