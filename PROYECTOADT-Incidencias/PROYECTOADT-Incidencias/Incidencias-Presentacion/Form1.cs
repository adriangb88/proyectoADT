using Incidencias_AccesoDatos;
using Incidencias_Entidades;
using Incidencias_LogicaNegocio;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Text;
using System.Web;

namespace Incidencias_Presentacion
{
    public partial class Form1 : Form
    {
        LIncidencias lincidencias;
        List<EIncidencias> eIncidencias;

        public Form1()
        {
            InitializeComponent();
            lincidencias = new LIncidencias();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Id", "Id");
            dataGridView1.Columns.Add("Titulo", "Título");
            dataGridView1.Columns.Add("Descripcion", "Descripción");
            dataGridView1.Columns.Add("Categoria", "Categoría");
            dataGridView1.Columns.Add("Estado", "Estado");
            dataGridView1.Columns.Add("Urgencia", "Urgencia");
            dataGridView1.Columns.Add("Fecha", "Fecha");
            dataGridView1.Columns.Add("Ubicacion", "Ubicación");

            dataGridView1.Columns["Id"].ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            loadTable();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para modificar");
                return;
            }

            DataGridViewRow fila = dataGridView1.SelectedRows[0];

            try
            {
                EIncidencias incidencia = new EIncidencias(
                    Convert.ToInt32(fila.Cells["Id"].Value),
                    fila.Cells["Titulo"].Value.ToString(),
                    fila.Cells["Descripcion"].Value.ToString(),
                    fila.Cells["Categoria"].Value.ToString(),
                    fila.Cells["Estado"].Value.ToString(),
                    fila.Cells["Urgencia"].Value.ToString(),
                    Convert.ToDateTime(fila.Cells["Fecha"].Value),
                    fila.Cells["Ubicacion"].Value.ToString()
                );

                bool modificado = lincidencias.ModificarIncidencia(incidencia);

                if (modificado)
                {
                    MessageBox.Show("Incidencia modificada correctamente.");
                }
                else
                {
                    MessageBox.Show("No se pudo modificar la incidencia.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            /*Cambiamos las caracteristicas del Grid y especificamos que se puedne hacer selecciones multiples y cuando se seleccione una fila
             que se seleccionen todas las columnas de dicha fila*/
            /*Nos aseguramos de que solo se seleccione una fila*/
            if (dataGridView1.SelectedRows.Count > 0)
            {
                /*Nos aseguramos de que el usuairo quiera realziar la opracion*/
                DialogResult verificar = MessageBox.Show("Estas seguro de que quieres borrar la fila seleccionada??", null, MessageBoxButtons.OKCancel);
                /*En todo caso se creara un objeto tipo EIncidencias que contendra los atributos correspondientes y ser borrado de la base de datos
                 con el metodo ".EliminarIncidencia", que en el caso de que se borre devolvera un true sino un false*/
                if (verificar == DialogResult.OK)
                {
                    /*Almacenamos todas las filas seleccionadas en una lista*/
                    List<bool> borradoCorrecto = new List<bool>();

                    foreach (DataGridViewRow fila in dataGridView1.SelectedRows)
                    {
                        DataGridViewRow incidenciaSeleccionada = fila;
                        EIncidencias incidencia = new EIncidencias(
                            Convert.ToInt32(incidenciaSeleccionada.Cells["Id"].Value),
                            incidenciaSeleccionada.Cells["Titulo"].Value.ToString(),
                            incidenciaSeleccionada.Cells["Descripcion"].Value.ToString(),
                            incidenciaSeleccionada.Cells["Categoria"].Value.ToString(),
                            incidenciaSeleccionada.Cells["Estado"].Value.ToString(),
                            incidenciaSeleccionada.Cells["Urgencia"].Value.ToString(),
                            Convert.ToDateTime(incidenciaSeleccionada.Cells["Fecha"].Value),
                            incidenciaSeleccionada.Cells["Ubicacion"].Value.ToString()
                            );
                        /*Se borra de la base de datos*/
                        bool borradoBaseDeDatos = lincidencias.EliminarIncidencia(incidencia);
                        borradoCorrecto.Add(borradoBaseDeDatos);
                        /*Se borra del Grid*/
                        dataGridView1.Rows.Remove(incidenciaSeleccionada);
                    }
                    /*En el caso de que no se haya borrado correctamente alguna incidencia se avisara*/
                    int errores = 0;
                    int exitos = 0;

                    /*Recuento de incidencia borradas y las no borradas*/
                    foreach (bool borrado in borradoCorrecto)
                    {
                        if (borradoCorrecto.Contains(false))
                        {
                            errores++;
                        }
                        else
                        {
                            exitos++;
                        }
                    }

                    if (!borradoCorrecto.Contains(false))
                    {
                        MessageBox.Show("Todo se elimino correctamente de la base de datos : " + exitos + "Incidencias borradas");
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar de la base de datos: " + errores + "Incidencias no borradas");
                    }
                }
                else
                {
                    MessageBox.Show("Operacion cancelada");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una incidencia para poder borrar");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            // Obtener valores seleccionados
            string categoria = cmbCategoria.SelectedItem?.ToString();
            string urgencia = cmbUrgencia.SelectedItem?.ToString();
            string ubicacion = cmbUbicacion.SelectedItem?.ToString();

            // Llamar al método que devuelve una lista filtrada
            List<EIncidencias> incidenciasFiltradas =
                lincidencias.ObtenerIncidenciasFiltradas(categoria, urgencia, ubicacion);

            // Limpiar el grid
            dataGridView1.Rows.Clear();

            // Mostrar la lista filtrada en el DataGridView
            foreach (var incidencia in incidenciasFiltradas)
            {
                dataGridView1.Rows.Add(
                    incidencia.Id,
                    incidencia.Titulo,
                    incidencia.Descripcion,
                    incidencia.Categoria,
                    incidencia.Estado,
                    incidencia.Urgencia,
                    incidencia.Fecha.ToString("dd/MM/yyyy"),
                    incidencia.Ubicacion
                );
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            // 1. Obtener todas las incidencias actuales
            LIncidencias logica = new LIncidencias();
            var lista = logica.ObtenerTodasLasIncidencias();

            // 2. Detectar el criterio elegido (ComboBox o RadioButtons)
            string criterio = cmbOrdenar.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(criterio))
            {
                MessageBox.Show("Seleccione un criterio de orden.");
                return;
            }

            // 3. Ordenar
            var listaOrdenada = logica.OrdenarIncidencias(lista, criterio);

            // 4. Mostrar resultados
            dataGridView1.Rows.Clear();

            foreach (var inc in listaOrdenada)
            {
                dataGridView1.Rows.Add(
                    inc.Id,
                    inc.Titulo,
                    inc.Descripcion,
                    inc.Categoria,
                    inc.Estado,
                    inc.Urgencia,
                    inc.Fecha,
                    inc.Ubicacion
                );
            }
        }

        /*No elimineis funciones de elementos sin refactorizar a menos que
          querais romper el designer y posiblemente dar errores de compilación.
          Tuve que reimplementar el método vacío para poder hacer... -Rvp */
        private void cmbUbicacion_SelectedIndexChanged(object sender, EventArgs e) { }

        /*Mi reacción al ver que esto está mal estructurado de forma fundamental
          y no puedo hacer nada mejor que una chapuza por pura falta de tiempo 
          -Rvp*/
        private void loadTable()
        {
            try
            {

                string connectionString = ConfigurationManager.ConnectionStrings["CadenaConexionODBC"].ConnectionString;
                OdbcConnection connection = new OdbcConnection(connectionString);
                connection.Open();
                OdbcCommand cmd = new OdbcCommand();
                cmd.CommandText = "select * from Incidencias";
                cmd.Connection = connection;
                OdbcDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader.GetString(0);
                    string titulo = reader.GetString(1);
                    string descripcion = reader.GetString(2);
                    string categoria = reader.GetString(3);
                    string estado = reader.GetString(4);
                    string urgencia = reader.GetString(5);
                    string fecha = reader.GetString(6);
                    string ubicacion = reader.GetString(7);

                    dataGridView1.Rows.Add(id, titulo, descripcion, categoria, estado, urgencia, fecha, ubicacion);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnExportar_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No hay incidencias para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo CSV (*.csv)|*.csv";
                sfd.Title = "Guardar incidencias exportadas";
                sfd.FileName = "IncidenciasExportadas.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            // Cabecera CSV
                            sw.WriteLine("Id,Titulo,Descripcion,Categoria,Estado,Urgencia,Fecha,Ubicacion");

                            foreach (DataGridViewRow fila in dataGridView1.Rows)
                            {
                                if (!fila.IsNewRow)
                                {
                                    string id = fila.Cells["Id"].Value.ToString();
                                    string titulo = EscapeCsv(fila.Cells["Titulo"].Value.ToString());
                                    string descripcion = EscapeCsv(fila.Cells["Descripcion"].Value.ToString());
                                    string categoria = EscapeCsv(fila.Cells["Categoria"].Value.ToString());
                                    string estado = EscapeCsv(fila.Cells["Estado"].Value.ToString());
                                    string urgencia = EscapeCsv(fila.Cells["Urgencia"].Value.ToString());
                                    string fecha = Convert.ToDateTime(fila.Cells["Fecha"].Value).ToString("yyyy-MM-dd");
                                    string ubicacion = EscapeCsv(fila.Cells["Ubicacion"].Value.ToString());

                                    sw.WriteLine($"{id},{titulo},{descripcion},{categoria},{estado},{urgencia},{fecha},{ubicacion}");
                                }
                            }
                        }

                        MessageBox.Show("Incidencias exportadas correctamente en CSV.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al exportar: " + ex.Message, "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // MÃ©todo auxiliar para manejar comas y comillas en campos CSV
        private string EscapeCsv(string campo)
        {
            if (campo.Contains(",") || campo.Contains("\"") || campo.Contains("\n"))
            {
                campo = campo.Replace("\"", "\"\""); // Doble comilla para escapar
                campo = $"\"{campo}\""; // Encerrar entre comillas
            }
            return campo;
        }

    }
}
