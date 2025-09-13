using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantalla_sistema_Facturaciòn
{
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        private void CargarProductos()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string query = "SELECT Id, Nombre, Precio, Stock FROM Productos";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgProductos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void frmProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }


        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string query = @"SELECT Id, Nombre, Precio, Stock 
                             FROM Productos
                             WHERE CAST(Id AS VARCHAR) LIKE '%' + @Buscar + '%' 
                             OR Nombre LIKE '%' + @Buscar + '%'";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Buscar", txtBuscar.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgProductos.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron productos con ese criterio de búsqueda.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgProductos.CurrentRow != null)
            {
                try
                {
                    //  Obtener el Id desde la fila seleccionada
                    int idProducto = Convert.ToInt32(dgProductos.CurrentRow.Cells["Id"].Value);

                    using (SqlConnection conn = Conexion.ObtenerConexion())
                    {
                        string query = "SELECT Id, Nombre, Precio, Stock FROM Productos WHERE Id = @Id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", idProducto);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtNombre.Text = reader["Nombre"].ToString();
                            txtPrecio.Text = reader["Precio"].ToString();
                            txtStock.Text = reader["Stock"].ToString();

                            // 🔹 Guardar Id en Tag para usar al actualizar
                            btnGuardar.Tag = idProducto;
                        }
                        else
                        {
                            MessageBox.Show("Producto no encontrado.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar producto: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para editar.");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string query;

                    // Si btnGuardar.Tag tiene un Id, actualizamos
                    if (btnGuardar.Tag != null)
                    {
                        query = "UPDATE Productos SET Nombre=@Nombre, Precio=@Precio, Stock=@Stock WHERE Id=@Id";
                    }
                    else
                    {
                        query = "INSERT INTO Productos (Nombre, Precio, Stock) VALUES (@Nombre, @Precio, @Stock)";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Stock", int.Parse(txtStock.Text));

                    if (btnGuardar.Tag != null)
                        cmd.Parameters.AddWithValue("@Id", btnGuardar.Tag);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Producto guardado correctamente.");
                        CargarProductos();
                        LimpiarCampos();
                        btnGuardar.Tag = null; // 🔹 Reset para que vuelva a modo 'Nuevo'
                    }
                    else
                    {
                        MessageBox.Show("No se pudo guardar el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgProductos.CurrentRow != null)
            {
                int idProducto = Convert.ToInt32(dgProductos.CurrentRow.Cells["Id"].Value);

                if (MessageBox.Show("¿Seguro que deseas eliminar este producto?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = Conexion.ObtenerConexion())
                        {
                            string query = "DELETE FROM Productos WHERE Id = @Id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@Id", idProducto);

                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                MessageBox.Show("Producto eliminado correctamente.");
                                CargarProductos();
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar el producto.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
            }
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string criterio = txtBuscar.Text.Trim();

                    if (string.IsNullOrEmpty(criterio))
                    {
                        MessageBox.Show("Por favor, ingresa un ID o un nombre para buscar.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"SELECT Id, Nombre, Precio, Stock 
                 FROM Productos
                 WHERE Id = @Id OR Nombre LIKE '%' + @Nombre + '%'";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Si el texto es un número, se asigna a @Id
                    if (int.TryParse(criterio, out int idBusqueda))
                    {
                        cmd.Parameters.AddWithValue("@Id", idBusqueda);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Id", DBNull.Value); // Para que no falle si es texto
                    }

                    // Siempre pasamos el texto a @Nombre
                    cmd.Parameters.AddWithValue("@Nombre", criterio);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgProductos.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron productos.",
                                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar producto: " + ex.Message);
            }

        }


        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        
    }
}
