using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantalla_sistema_Facturaciòn
{
    public partial class frmEditarCliente : MaterialForm
    {
        public frmEditarCliente()
        {
            InitializeComponent();
        }

        public int IdCliente { get; set; }
        private void frmEditarCliente_Load(object sender, EventArgs e)
        {
            if (IdCliente == 0) 
            {
                lblTitulo.Text = "Ingreso Nuevo Cliente";
            }
            else 
            {
                lblTitulo.Text = "Modificar Cliente";
                txtIdCliente.Text = IdCliente.ToString();
                txtNombre.Text = "nombre 1 apellido";
                txtDocumento.Text = "343534460";
                txtTelefono.Text = "35435464";

            }

           
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string query;

                    if (IdCliente == 0) // Nuevo cliente
                    {
                        query = "INSERT INTO Clientes (Nombre, Documento, Telefono) " +
                                "VALUES (@Nombre, @Documento, @Telefono)";
                    }
                    else // Actualizar cliente
                    {
                        query = "UPDATE Clientes SET Nombre=@Nombre, Documento=@Documento, Telefono=@Telefono " +
                                "WHERE Id=@Id";
                    }

                    // 🔹 Crear el comando
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // 🔹 Asignar parámetros
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Documento", txtDocumento.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);

                    if (IdCliente != 0)
                        cmd.Parameters.AddWithValue("@Id", IdCliente);

                    // 🔹 Ejecutar
                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Cliente guardado correctamente ✅");
                        this.Close(); // Cierra el formulario
                    }
                    else
                    {
                        MessageBox.Show("No se pudo guardar el cliente ❌");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
         
                this.Close();
            
        }

        public string TituloFormulario
        {
            get { return lblTitulo.Text; }
            set { lblTitulo.Text = value; }
        }


    }
}
