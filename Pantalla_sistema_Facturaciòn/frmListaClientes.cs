using System;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace Pantalla_sistema_Facturaciòn
{
    public partial class frmListaClientes : MaterialForm
    {
        public frmListaClientes()
        {
            InitializeComponent();
            this.Load += frmListaClientes_Load; // Enlaza el evento Load
        }

        public void CargarClientes()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    string query = "SELECT id, nombre, documento, telefono FROM Clientes";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                   

                    dgClientes.AutoGenerateColumns = true;
                    dgClientes.DataSource = dt;   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        private void frmListaClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();

            if (dgClientes.Columns["btnEditar"] == null)
            {
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Editar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dgClientes.Columns.Add(btnEditar);
            }

            if (dgClientes.Columns["btnBorrar"] == null)
            {
                DataGridViewButtonColumn btnBorrar = new DataGridViewButtonColumn();
                btnBorrar.Name = "btnBorrar";
                btnBorrar.HeaderText = "Borrar";
                btnBorrar.Text = "Borrar";
                btnBorrar.UseColumnTextForButtonValue = true;
                dgClientes.Columns.Add(btnBorrar);
            }
        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            frmEditarCliente cliente = new frmEditarCliente();
            cliente.IdCliente = 0;
            cliente.ShowDialog();

            CargarClientes();
        }

        private void dgClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgClientes.Columns[e.ColumnIndex].Name == "btnBorrar")
            {
                int posActual = dgClientes.CurrentRow.Index;

                if (MessageBox.Show("¿Seguro de borrar este cliente?", "CONFIRMACIÓN", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgClientes[0, posActual].Value);

                    using (SqlConnection conn = Conexion.ObtenerConexion())
                    {
                        string query = "DELETE FROM Clientes WHERE id = @Id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cliente eliminado con éxito 🗑️");
                    CargarClientes(); 
                }
            }

            if (dgClientes.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                int posActual = dgClientes.CurrentRow.Index;

                frmEditarCliente cliente = new frmEditarCliente();
                cliente.IdCliente = int.Parse(dgClientes[0, posActual].Value.ToString());
                cliente.ShowDialog();


                CargarClientes();
            }

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    // Consulta SQL: buscar por documento
                    string query = "SELECT id, nombre, documento, telefono FROM Clientes WHERE documento LIKE @doc + '%'";


                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@doc", txtbuscar.Text.Trim()); 

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgClientes.DataSource = dt; 

                    // Mensaje de verificación
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show($"Clientes encontrados: {dt.Rows.Count}");
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron clientes con ese documento.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
        }

        private void btnnuevo_Click_1(object sender, EventArgs e)
        {
            frmEditarCliente cliente = new frmEditarCliente();
            cliente.IdCliente = 0; // Nuevo cliente
            cliente.TituloFormulario = "Ingreso de Nuevo Cliente";

            if (cliente.ShowDialog() == DialogResult.OK)
            {
                CargarClientes(); // Refresca la lista
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dgClientes.CurrentRow != null)
            {
                int posActual = dgClientes.CurrentRow.Index;

                
                if (int.TryParse(dgClientes.Rows[posActual].Cells["Id"].Value?.ToString(), out int idCliente))
                {
                    frmEditarCliente cliente = new frmEditarCliente();
                    cliente.IdCliente = idCliente;
                    cliente.TituloFormulario = "Modificar Cliente";

                    if (cliente.ShowDialog() == DialogResult.OK)
                    {
                        CargarClientes(); // Refresca la lista después de editar
                    }
                }
                else
                {
                    MessageBox.Show("El ID seleccionado no es válido.");
                }
            }
            else
            {
                MessageBox.Show("Por favor selecciona un cliente para editar.");
            }
        }



    }

}
