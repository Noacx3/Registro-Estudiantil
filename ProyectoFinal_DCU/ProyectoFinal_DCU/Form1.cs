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
        //llenar el dataGridView1 al iniciar la app
        private void Form1_Load(object sender, EventArgs e)
        {
            Conexion.Conectar();
            dataGridView1.DataSource = llenarGrid();
        }

        //llenar data dataGrid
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

        //agregar 
        private void BTNAgregaR_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(idtxt.Text) ||
            string.IsNullOrEmpty(Nombretxt.Text) ||
            string.IsNullOrEmpty(correotxt.Text) ||
            string.IsNullOrEmpty(matriculatxt.Text) ||
            string.IsNullOrEmpty(numtxt.Text) ||
            pictureBoxImagen.Image == null)
            {
                MessageBox.Show("Debe llenar todos los campos antes de agregar los datos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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

        //poner datos automaticamente al tocar un fila
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                idtxt.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                Nombretxt.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                matriculatxt.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                correotxt.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                numtxt.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();

                if (dataGridView1.CurrentRow.Cells[5].Value != DBNull.Value)
                {
                    byte[] imageData = (byte[])dataGridView1.CurrentRow.Cells[5].Value;
                    Image image = ByteArrayToImage(imageData);
                    pictureBoxImagen.Image = image;
                }
                else
                {
                    pictureBoxImagen.Image = null;
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        //EDITAR
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idtxt.Text) ||
             string.IsNullOrEmpty(Nombretxt.Text) ||
             string.IsNullOrEmpty(correotxt.Text) ||
            string.IsNullOrEmpty(matriculatxt.Text) ||
            string.IsNullOrEmpty(numtxt.Text) ||
             pictureBoxImagen.Image == null)
            {
                MessageBox.Show("Debe llenar todos los campos antes de actualizar los datos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion.Conectar();

            int studentId = Convert.ToInt32(idtxt.Text);

            byte[] currentImageData = (byte[])dataGridView1.CurrentRow.Cells["Imagen"].Value;

            string eliminarImagen = "Update estudiante set Imagen=NULL where Id=@Id";
            SqlCommand eliminarCmd = new SqlCommand(eliminarImagen, Conexion.Conectar());
            eliminarCmd.Parameters.AddWithValue("@Id", studentId);
            eliminarCmd.ExecuteNonQuery();

            string actualizar = "Update estudiante set Nombre=@Nombre, Matricula=@Matricula, Correo_Electronico=@Correo_Electronico, Telefono=@Telefono, Imagen=@Imagen where Id=@Id";
            SqlCommand cmd2 = new SqlCommand(actualizar, Conexion.Conectar());

            cmd2.Parameters.AddWithValue("@Id", studentId);
            cmd2.Parameters.AddWithValue("@Nombre", Nombretxt.Text);
            cmd2.Parameters.AddWithValue("@Correo_Electronico", correotxt.Text);
            cmd2.Parameters.AddWithValue("@Matricula", matriculatxt.Text);
            cmd2.Parameters.AddWithValue("@Telefono", numtxt.Text);
            cmd2.Parameters.AddWithValue("@Imagen", ImageToByteArray(pictureBoxImagen.Image));

            cmd2.ExecuteNonQuery();

            MessageBox.Show("Los datos se han Actualizado exictosamente");
            dataGridView1.DataSource = llenarGrid();
        }

        //Eliminar
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idtxt.Text))
            {
                MessageBox.Show("Ingrese un ID antes de realizar la búsqueda.", "ID vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion.Conectar();
            string Eliminar = "delete  from estudiante where Id = @Id";
            SqlCommand cmd3 = new SqlCommand(Eliminar, Conexion.Conectar());
            cmd3.Parameters.AddWithValue("@Id", idtxt.Text);

            cmd3.ExecuteNonQuery();

            MessageBox.Show("Los datos se han eliminado");
            dataGridView1.DataSource = llenarGrid();
        }

        //limpiar
        private void button3_Click(object sender, EventArgs e)
        {
            idtxt.Clear();
            Nombretxt.Clear();
            correotxt.Clear();
            matriculatxt.Clear();
            numtxt.Clear();
            pictureBoxImagen.Image = null;
        }

        // convertir imagen 
        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                return memoryStream.ToArray();
            }
        }

        //para buscar la imagen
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

        //boton de busqueda por id 
        private void B_ID_Click(object sender, EventArgs e)
        {
            BusquedasId busqueda = new BusquedasId();
            busqueda.ShowDialog();
        }

        // Método para convertir un arreglo de bytes en una imagen
        private Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                Image image = Image.FromStream(ms);
                return image;
            }
        }
    }
}

