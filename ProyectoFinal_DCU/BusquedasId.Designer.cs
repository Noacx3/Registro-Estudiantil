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
            pictureBoxImagen.Location = new Point(12, 31);
            pictureBoxImagen.Name = "pictureBoxImagen";
            pictureBoxImagen.Size = new Size(263, 244);
            pictureBoxImagen.TabIndex = 0;
            pictureBoxImagen.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(437, 115);
            label1.Name = "label1";
            label1.Size = new Size(175, 25);
            label1.TabIndex = 1;
            label1.Text = "Datos del Estudiante";
            // 
            // idTXT
            // 
            idTXT.Location = new Point(489, 51);
            idTXT.Name = "idTXT";
            idTXT.Size = new Size(68, 31);
            idTXT.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(373, 57);
            label2.Name = "label2";
            label2.Size = new Size(105, 25);
            label2.TabIndex = 3;
            label2.Text = " Ingrese Id :";
            // 
            // busqueda
            // 
            busqueda.Location = new Point(613, 48);
            busqueda.Name = "busqueda";
            busqueda.Size = new Size(112, 34);
            busqueda.TabIndex = 4;
            busqueda.Text = "Buscar";
            busqueda.UseVisualStyleBackColor = true;
            busqueda.Click += busqueda_Click;
            // 
            // nombre
            // 
            nombre.AutoSize = true;
            nombre.Location = new Point(489, 212);
            nombre.Name = "nombre";
            nombre.Size = new Size(59, 25);
            nombre.TabIndex = 5;
            nombre.Text = "label3";
            // 
            // correo
            // 
            correo.AutoSize = true;
            correo.Location = new Point(489, 262);
            correo.Name = "correo";
            correo.Size = new Size(59, 25);
            correo.TabIndex = 6;
            correo.Text = "label4";
            // 
            // matricula
            // 
            matricula.AutoSize = true;
            matricula.Location = new Point(489, 314);
            matricula.Name = "matricula";
            matricula.Size = new Size(59, 25);
            matricula.TabIndex = 7;
            matricula.Text = "label5";
            // 
            // telefono
            // 
            telefono.AutoSize = true;
            telefono.Location = new Point(489, 372);
            telefono.Name = "telefono";
            telefono.Size = new Size(59, 25);
            telefono.TabIndex = 8;
            telefono.Text = "label6";
            // 
            // id
            // 
            id.AutoSize = true;
            id.Location = new Point(489, 159);
            id.Name = "id";
            id.Size = new Size(59, 25);
            id.TabIndex = 9;
            id.Text = "label7";
            // 
            // BusquedasId
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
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
            Text = "BusquedasId";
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