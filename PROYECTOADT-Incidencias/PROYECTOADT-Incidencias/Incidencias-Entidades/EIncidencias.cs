namespace Incidencias_Entidades
{

    /*Los campos que se grabaran en la base de datos.
     Las tres capas pueden acceder a ella.*/
    public class EIncidencias
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Estado { get; set; }
        public string Urgencia { get; set; }
        public DateTime Fecha { get; set; }
        public string Ubicacion { get; set; }

        public EIncidencias(int Id, string Titulo, string Descripcion, string Categoria, string Estado, string Urgencia, DateTime Fecha, string Ubicacion)
        {
            this.Id = Id;
            this.Titulo = Titulo;
            this.Descripcion = Descripcion;
            this.Categoria = Categoria;
            this.Estado = Estado;
            this.Urgencia = Urgencia;
            this.Fecha = Fecha;
            this.Fecha = Fecha;
            this.Ubicacion = Ubicacion;
        }

        /*
         1. Completar capa de Logica, validacion de datos. (Lucas) 05-12-2025
         2. Desarrollar metodo de grabar y eliminar incidencias de la base de datos. (Inas) 04-12-2025
         TERMINADO -> 3. Estilizar Interfaz grafica.  (Adrián) 03-12-2025
         4. Conectar logica e interfaz grafica. (Ruben) 07-12-2025
         5. Desarrollar filtros. (Felipe) 06-12-2025
         */
    }
}
