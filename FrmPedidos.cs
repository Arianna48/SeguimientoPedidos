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
    public partial class FrmPedidos : Form
    {
        public FrmPedidos()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmPedidos_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
        }
        private void CargarClientes()
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT IdCliente, Nombre FROM Clientes", conexion);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "IdCliente";

            conexion.Close();
        }
        private void CargarProductos()
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT IdProducto, Nombre FROM Productos", conexion);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbProductos.DataSource = dt;
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "IdProducto";

            conexion.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("InsertarPedido", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pIdCliente", cmbClientes.SelectedValue);
            cmd.Parameters.AddWithValue("pFecha", dtFecha.Value);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Pedido registrado correctamente.");

            conexion.Close();
        }
        private void btnGuardarDetalle_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("InsertarDetalle", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            MySqlCommand ultimo = new MySqlCommand(
                "SELECT MAX(IdPedido) FROM Pedidos", conexion);

            int idPedido = Convert.ToInt32(ultimo.ExecuteScalar());

            cmd.Parameters.AddWithValue("pIdPedido", idPedido);
            cmd.Parameters.AddWithValue("pIdProducto", cmbProductos.SelectedValue);
            cmd.Parameters.AddWithValue("pCantidad", txtCantidad.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto agregado al pedido.");

            conexion.Close();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlDataAdapter da = new MySqlDataAdapter(
                "MostrarDetalle", conexion);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvPedidos.DataSource = dt;

            conexion.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand(
                "EliminarPedido", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pId", txtId.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Pedido eliminado.");

            conexion.Close();
        }
    }
}
