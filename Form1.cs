using jajjajjaialed.Properties;
using System.Data;
using Npgsql;

namespace jajjajjaialed
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            actualizarTabla();
        }

        public void actualizarTabla()
        {
            try
            {
                using (var conexion = new Npgsql.NpgsqlConnection(Settings.Default.ConexionPG))
                {
                    conexion.Open();

                    string query = "SELECT * FROM usuarios;";
                    using (var adaptador = new Npgsql.NpgsqlDataAdapter(query, conexion))
                    {
                        DataTable datoUsuarios = new DataTable();
                        adaptador.Fill(datoUsuarios);
                        dataGridView1.DataSource = datoUsuarios;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error:\n" + ex.Message);
            }

            //Agregar columna de botones
            DataGridViewButtonColumn columEliminar = new DataGridViewButtonColumn();
            columEliminar.Name = "colEliminar";
            columEliminar.HeaderText = "Eliminar";
            columEliminar.Text = "Eliminar";
            columEliminar.UseColumnTextForButtonValue = true;

            //Diseño de columnas
            columEliminar.FlatStyle = FlatStyle.Flat;
            columEliminar.DefaultCellStyle.BackColor = Color.Red;
            columEliminar.DefaultCellStyle.ForeColor = Color.White;
            columEliminar.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            columEliminar.DefaultCellStyle.SelectionForeColor = Color.White;
            columEliminar.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            DataGridViewButtonColumn columnmodificar = new DataGridViewButtonColumn();
            columnmodificar.Name = "colModificar";
            columnmodificar.HeaderText = "Modificar";
            columnmodificar.Text = "modificar";
            columnmodificar.UseColumnTextForButtonValue = true;



        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
