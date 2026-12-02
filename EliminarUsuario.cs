using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace jajjajjaialed
{
    public partial class EliminarUsuario : Form
    {
        Form1 menuprincipal;
        string idEliminar;

        public EliminarUsuario(Form1 menuPrincipal, string idEliminar, string nombre)
        {
            InitializeComponent();
            this.menuprincipal = menuPrincipal;
            this.idEliminar = idEliminar;
            label1.Text = nombre;
        }


        private void EliminarUsuario_Formclosed(object sender, FormClosedEventArgs e)
        {
            menuprincipal.Show();
            menuprincipal.actualizarTabla();
        }

        private void EliminarUsuario_Formclosed_1(object sender, FormClosedEventArgs e)
        {
            menuprincipal.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexion = new Npgsql.NpgsqlConnection(Properties.Settings.Default.ConexionPG))
                {
                    conexion.Open();
                    string query = "Delete From usuarios Where id = " + idEliminar;
                    Npgsql.NpgsqlCommand sql = new Npgsql.NpgsqlCommand(query, conexion);
                    sql.ExecuteNonQuery();
                    conexion.Close();
                    this.Close();
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
