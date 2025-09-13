using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantalla_sistema_Facturaciòn
{
    public partial class Frmprincipal : MaterialForm
    {
        public Frmprincipal()
        {
            InitializeComponent();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btnclientes_Click(object sender, EventArgs e)
        {
            try
            {
                var conn = Conexion.ObtenerConexion();
                MessageBox.Show("Conexión exitosa ✅ Estado: " + conn.State);
                conn.Close();

                
                frmListaClientes clientes = new frmListaClientes();
                clientes.ShowDialog(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void Btnproductos_Click(object sender, EventArgs e)
        {
            frmProductos productos = new frmProductos(); // Instancia el formulario
            productos.ShowDialog();
        }
    }
}
