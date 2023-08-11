namespace ProyectoFinal_DCU
{
    partial class BusquedasId
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxImagen = new PictureBox();
            label1 = new Label();
            idTXT = new TextBox();
            label2 = new Label();
            busqueda = new Button();
            nombre = new Label();
            correo = new Label();
            matricula = new Label();
            telefono = new Label();
            id = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxImagen
            // 
            pictureBoxImagen.Location = new Point(25, 140);
            pictureBoxImagen.Name = "pictureBoxImagen";
            pictureBoxImagen.Size = new Size(325, 338);
            pictureBoxImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxImagen.TabIndex = 0;
            pictureBoxImagen.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(179, 40);
            label1.Name = "label1";
            label1.Size = new Size(464, 48);
            label1.TabIndex = 1;
            label1.Text = "DATOS DEL ESTUDIANTE";
            label1.Click += label1_Click;
            // 
            // idTXT
            // 
            idTXT.Location = new Point(538, 137);
            idTXT.Name = "idTXT";
            idTXT.Size = new Size(68, 31);
            idTXT.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(397, 140);
            label2.Name = "label2";
            label2.Size = new Size(121, 28);
            label2.TabIndex = 3;
            label2.Text = "INGRESE ID:";
            // 
            // busqueda
            // 
            busqueda.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            busqueda.Location = new Point(644, 134);
            busqueda.Name = "busqueda";
            busqueda.Size = new Size(112, 34);
            busqueda.TabIndex = 4;
            busqueda.Text = "BUSCAR";
            busqueda.UseVisualStyleBackColor = true;
            busqueda.Click += busqueda_Click;
            // 
            // nombre
            // 
            nombre.AutoSize = true;
            nombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            nombre.Location = new Point(529, 261);
            nombre.Name = "nombre";
            nombre.Size = new Size(88, 28);
            nombre.TabIndex = 5;
            nombre.Text = "Nombre";
            nombre.Click += nombre_Click;
            // 
            // correo
            // 
            correo.AutoSize = true;
            correo.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            correo.Location = new Point(529, 312);
            correo.Name = "correo";
            correo.Size = new Size(75, 28);
            correo.TabIndex = 6;
            correo.Text = "Correo";
            // 
            // matricula
            // 
            matricula.AutoSize = true;
            matricula.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            matricula.Location = new Point(529, 358);
            matricula.Name = "matricula";
            matricula.Size = new Size(102, 28);
            matricula.TabIndex = 7;
            matricula.Text = "Matricula";
            // 
            // telefono
            // 
            telefono.AutoSize = true;
            telefono.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            telefono.Location = new Point(529, 415);
            telefono.Name = "telefono";
            telefono.Size = new Size(94, 28);
            telefono.TabIndex = 8;
            telefono.Text = "Telefono";
            // 
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            id.Location = new Point(529, 208);
            id.Name = "id";
            id.Size = new Size(33, 28);
            id.TabIndex = 9;
            id.Text = "ID";
            // 
            // BusquedasId
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(800, 510);
            Controls.Add(id);
            Controls.Add(telefono);
            Controls.Add(matricula);
            Controls.Add(correo);
            Controls.Add(nombre);
            Controls.Add(busqueda);
            Controls.Add(label2);
            Controls.Add(idTXT);
            Controls.Add(label1);
            Controls.Add(pictureBoxImagen);
            Name = "BusquedasId";
            Text = "Busquedas Id";
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxImagen;
        private Label label1;
        private TextBox idTXT;
        private Label label2;
        private Button busqueda;
        private Label nombre;
        private Label correo;
        private Label matricula;
        private Label telefono;
        private Label id;
    }
}