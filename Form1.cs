using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeguimientoPedidos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("InsertarCliente", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pNombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("pTelefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("pEmail", txtEmail.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente guardado");

            conexion.Close();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlDataAdapter da = new MySqlDataAdapter("MostrarClientes", conexion);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvClientes.DataSource = dt;

            conexion.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexion = Conexion.ObtenerConexion();

            MySqlCommand cmd = new MySqlCommand("EliminarCliente", conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("pId", txtId.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente eliminado");

            conexion.Close();
        }
    }
}
