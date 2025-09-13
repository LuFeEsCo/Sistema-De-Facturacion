using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pantalla_sistema_Facturaciòn
{
    internal class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            
            string cadena = "Server=DESKTOP-75DTG8P\\SQLEXPRESS;Database=SistemaFacturacion;Integrated Security=True;";

            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}

