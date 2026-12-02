using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace jajjajjaialed
{
    public partial class AgregarUsuarios : Form
    {
        Form1 menuPrincipal;
        public AgregarUsuarios(Form1 menuPrincipal)
        {
            InitializeComponent();
            this.menuPrincipal = menuPrincipal;
        }

        private void AgregarUsuarios_Formclosed(object sender, FormClosedEventArgs e)
        {
            menuPrincipal.Show();
            menuPrincipal.actualizarTabla();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexion = new Npgsql.NpgsqlConnection(Properties.Settings.Default.ConexionPG))
                {
                    conexion.Open();
                    string nom = label2.Text;
                    string usu = label3.Text;
                    string correo = label4.Text;
                    string contra = label5.Text;
                    string matricula = label6.Text;
                    string insertInto = $"INSERT INTO usuarios( nombre, usuario, contrasena, correo, matricula)" +
                        $"VALUES ('{nom}', '{usu}', '{correo}', '{contra}', '{matricula}');";
                    Npgsql.NpgsqlCommand sql = new Npgsql.NpgsqlCommand(insertInto, conexion);
                    sql.ExecuteNonQuery();
                    conexion.Close();
                    MessageBox.Show("Usuario agregado exitosamente");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error:\n" + ex.Message);
            }

            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
