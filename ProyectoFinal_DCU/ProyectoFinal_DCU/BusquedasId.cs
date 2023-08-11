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

namespace ProyectoFinal_DCU
{
    public partial class BusquedasId : Form
    {
        public BusquedasId()
        {
            InitializeComponent();
        }

        //busqyeda
        private void busqueda_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(idTXT.Text))
            {
                MessageBox.Show("Ingrese un ID antes de realizar la búsqueda.", "ID vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ids = int.Parse(idTXT.Text);
            Conexion.Conectar();
            string busqueda = "SELECT * FROM estudiante WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(busqueda, Conexion.Conectar());
            cmd.Parameters.AddWithValue("@Id", ids);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                id.Text = reader["Id"].ToString();
                nombre.Text = reader["Nombre"].ToString();
                correo.Text = reader["Correo_Electronico"].ToString();
                matricula.Text = reader["Matricula"].ToString();
                telefono.Text = reader["Telefono"].ToString();

                byte[] imageData = (byte[])reader["Imagen"];
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    pictureBoxImagen.Image = Image.FromStream(ms);
                }
            }
            else
            {
                MessageBox.Show("Estudiante no encontrado");
            }

            reader.Close();


        }

        private void nombre_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
