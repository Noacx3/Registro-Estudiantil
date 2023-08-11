namespace ProyectoFinal_DCU
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Nombretxt = new TextBox();
            correotxt = new TextBox();
            matriculatxt = new TextBox();
            numtxt = new TextBox();
            BTNAgregaR = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            idtxt = new TextBox();
            label5 = new Label();
            pictureBoxImagen = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            Imagen = new Button();
            B_ID = new Button();
            label7 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(19, 329);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(811, 345);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Nombretxt
            // 
            Nombretxt.Location = new Point(138, 254);
            Nombretxt.Name = "Nombretxt";
            Nombretxt.Size = new Size(150, 31);
            Nombretxt.TabIndex = 1;
            // 
            // correotxt
            // 
            correotxt.Location = new Point(470, 254);
            correotxt.Name = "correotxt";
            correotxt.Size = new Size(150, 31);
            correotxt.TabIndex = 2;
            // 
            // matriculatxt
            // 
            matriculatxt.AcceptsReturn = true;
            matriculatxt.Location = new Point(307, 254);
            matriculatxt.Name = "matriculatxt";
            matriculatxt.Size = new Size(150, 31);
            matriculatxt.TabIndex = 3;
            // 
            // numtxt
            // 
            numtxt.Location = new Point(660, 254);
            numtxt.Name = "numtxt";
            numtxt.Size = new Size(150, 31);
            numtxt.TabIndex = 4;
            // 
            // BTNAgregaR
            // 
            BTNAgregaR.BackColor = Color.White;
            BTNAgregaR.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            BTNAgregaR.Location = new Point(34, 680);
            BTNAgregaR.Name = "BTNAgregaR";
            BTNAgregaR.Size = new Size(130, 53);
            BTNAgregaR.TabIndex = 5;
            BTNAgregaR.Text = "AGREGAR ";
            BTNAgregaR.UseVisualStyleBackColor = false;
            BTNAgregaR.Click += BTNAgregaR_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(199, 680);
            button1.Name = "button1";
            button1.Size = new Size(116, 55);
            button1.TabIndex = 6;
            button1.Text = "EDITAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(360, 680);
            button2.Name = "button2";
            button2.Size = new Size(113, 54);
            button2.TabIndex = 7;
            button2.Text = "ELIMINAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button3.Location = new Point(516, 680);
            button3.Name = "button3";
            button3.Size = new Size(115, 54);
            button3.TabIndex = 8;
            button3.Text = "NUEVO";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(328, 213);
            label1.Name = "label1";
            label1.Size = new Size(117, 32);
            label1.TabIndex = 9;
            label1.Text = "Matricula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(167, 213);
            label2.Name = "label2";
            label2.Size = new Size(103, 32);
            label2.TabIndex = 10;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(507, 213);
            label3.Name = "label3";
            label3.Size = new Size(88, 32);
            label3.TabIndex = 11;
            label3.Text = "Correo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(688, 213);
            label4.Name = "label4";
            label4.Size = new Size(107, 32);
            label4.TabIndex = 12;
            label4.Text = "Telefono";
            // 
            // idtxt
            // 
            idtxt.Location = new Point(34, 254);
            idtxt.Name = "idtxt";
            idtxt.Size = new Size(65, 31);
            idtxt.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(52, 213);
            label5.Name = "label5";
            label5.Size = new Size(35, 32);
            label5.TabIndex = 14;
            label5.Text = "Id";
            // 
            // pictureBoxImagen
            // 
            pictureBoxImagen.Location = new Point(866, 329);
            pictureBoxImagen.Name = "pictureBoxImagen";
            pictureBoxImagen.Size = new Size(274, 262);
            pictureBoxImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxImagen.TabIndex = 15;
            pictureBoxImagen.TabStop = false;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Imagen
            // 
            Imagen.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Imagen.Location = new Point(962, 628);
            Imagen.Name = "Imagen";
            Imagen.Size = new Size(112, 74);
            Imagen.TabIndex = 16;
            Imagen.Text = "AGREGAR IMAGEN";
            Imagen.UseVisualStyleBackColor = true;
            Imagen.Click += Imagen_Click;
            // 
            // B_ID
            // 
            B_ID.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            B_ID.Location = new Point(670, 680);
            B_ID.Name = "B_ID";
            B_ID.Size = new Size(125, 54);
            B_ID.TabIndex = 17;
            B_ID.Text = "BUSCAR ID";
            B_ID.UseVisualStyleBackColor = true;
            B_ID.Click += B_ID_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(962, 269);
            label7.Name = "label7";
            label7.Size = new Size(109, 32);
            label7.TabIndex = 19;
            label7.Text = "Imagen :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label6.Location = new Point(328, 56);
            label6.Name = "label6";
            label6.Size = new Size(551, 108);
            label6.TabIndex = 20;
            label6.Text = "REGISTRO DE ESTUDIANTE\r\n\r\n";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(1166, 746);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(B_ID);
            Controls.Add(Imagen);
            Controls.Add(pictureBoxImagen);
            Controls.Add(label5);
            Controls.Add(idtxt);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(BTNAgregaR);
            Controls.Add(numtxt);
            Controls.Add(matriculatxt);
            Controls.Add(correotxt);
            Controls.Add(Nombretxt);
            Controls.Add(dataGridView1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Principal";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox Nombretxt;
        private TextBox correotxt;
        private TextBox matriculatxt;
        private TextBox numtxt;
        private Button BTNAgregaR;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox idtxt;
        private Label label5;
        private PictureBox pictureBoxImagen;
        private OpenFileDialog openFileDialog1;
        private Button Imagen;
        private Button B_ID;
        private Label label7;
        private Label label6;
    }
}