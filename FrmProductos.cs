using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace SeguimientoPedidos
{
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("InsertarProducto", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pNombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("pPrecio", txtPrecio.Text);
            cmd.Parameters.AddWithValue("pStock", txtStock.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto guardado");

            conexion.Close();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlDataAdapter da = new MySqlDataAdapter("MostrarProductos", conexion);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvProductos.DataSource = dt;

            conexion.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("EliminarProducto", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pId", txtId.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto eliminado");

            conexion.Close();
        }
    }
}
