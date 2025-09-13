using System.Data.SqlClient;

namespace Pantalla_sistema_Facturación
{
    public class Conexion
    {
        
        private static string cadena = "Server=DESKTOP-75DTG8P\\SQLEXPRESS;Database=SistemaFacturacion;Integrated Security=True;";

        // Método que devuelve una conexión abierta
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}

