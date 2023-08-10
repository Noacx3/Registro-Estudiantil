using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ProyectoFinal_DCU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Conexion.Conectar();
            dataGridView1.DataSource = llenarGrid();
        }

        public DataTable llenarGrid()
        {
            DataTable dt = new DataTable();
            Conexion.Conectar();
            string Consulta = "select * from estudiante";
            SqlCommand cmd = new SqlCommand(Consulta, Conexion.Conectar());
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        private void BTNAgregaR_Click(object sender, EventArgs e)
        {
            Conexion.Conectar();
            string insertar = "Insert into estudiante (Id, Nombre, Matricula, Correo_Electronico, Telefono, Imagen) values (@Id, @Nombre, @Matricula, @Correo_Electronico, @Telefono, @Imagen)";
            SqlCommand cmd1 = new SqlCommand(insertar, Conexion.Conectar());
            cmd1.Parameters.AddWithValue("@Id", idtxt.Text);
            cmd1.Parameters.AddWithValue("@Nombre", Nombretxt.Text);
            cmd1.Parameters.AddWithValue("@Correo_Electronico", correotxt.Text);
            cmd1.Parameters.AddWithValue("@Matricula", matriculatxt.Text);
            cmd1.Parameters.AddWithValue("@Telefono", numtxt.Text);

            byte[] imageData = ImageToByteArray(pictureBoxImagen.Image);
            cmd1.Parameters.AddWithValue("@Imagen", imageData);

            cmd1.ExecuteNonQuery();

            MessageBox.Show("Los datos se han agregado exitosamente");
            dataGridView1.DataSource = llenarGrid();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                idtxt.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                Nombretxt.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                matriculatxt.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                correotxt.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                numtxt.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Conexion.Conectar();
            string actualizar = "Update estudiante set Id=@Id, Nombre=@Nombre, Matricula=@Matricula, Correo_Electronico=@Correo_Electronico, Telefono=@Telefono where Id=@Id";
            SqlCommand cmd2 = new SqlCommand(actualizar, Conexion.Conectar());

            cmd2.Parameters.AddWithValue("@Id", idtxt.Text);
            cmd2.Parameters.AddWithValue("@Nombre", Nombretxt.Text);
            cmd2.Parameters.AddWithValue("@Correo_Electronico ", correotxt.Text);
            cmd2.Parameters.AddWithValue("@Matricula", matriculatxt.Text);
            cmd2.Parameters.AddWithValue("@Telefono", numtxt.Text);
            cmd2.Parameters.AddWithValue("@Id", idtxt.Text);

            byte[] imageData = ImageToByteArray(pictureBoxImagen.Image);
            cmd2.Parameters.AddWithValue("@Imagen", imageData);

            cmd2.ExecuteNonQuery();

            MessageBox.Show("Los dataos se han Actualizado exictosamente ");
            dataGridView1.DataSource = llenarGrid();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Conexion.Conectar();
            string Eliminar = "delete  from estudiante where Id = @Id";
            SqlCommand cmd3 = new SqlCommand(Eliminar, Conexion.Conectar());
            cmd3.Parameters.AddWithValue("@Id", idtxt.Text);

            cmd3.ExecuteNonQuery();

            MessageBox.Show("Los datos se han eliminado");
            dataGridView1.DataSource = llenarGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            idtxt.Clear();
            Nombretxt.Clear();
            correotxt.Clear();
            matriculatxt.Clear();
            numtxt.Clear();
            pictureBoxImagen.Image = null;
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                return memoryStream.ToArray();
            }
        }

        private void Imagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedImagePath = openFileDialog.FileName;
                    pictureBoxImagen.Image = Image.FromFile(selectedImagePath);
                }
            }
        }

        private void B_ID_Click(object sender, EventArgs e)
        {
            BusquedasId busqueda = new BusquedasId();
            busqueda.ShowDialog();
        }
    }
}

