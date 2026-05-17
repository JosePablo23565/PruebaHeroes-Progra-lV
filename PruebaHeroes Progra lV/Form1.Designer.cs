namespace PruebaHeroes_Progra_lV
{
    partial class FrmSuperheroes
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            cbGenero = new ComboBox();
            label3 = new Label();
            clbPoderes = new CheckedListBox();
            btnGuardar = new Button();
            dgvHeroes = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvHeroes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 68);
            label1.Name = "label1";
            label1.Size = new Size(69, 19);
            label1.TabIndex = 0;
            label1.Text = "NOMBRE:";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(119, 68);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(145, 25);
            txtNombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 147);
            label2.Name = "label2";
            label2.Size = new Size(65, 19);
            label2.TabIndex = 2;
            label2.Text = "GENERO:";
            // 
            // cbGenero
            // 
            cbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGenero.FormattingEnabled = true;
            cbGenero.Items.AddRange(new object[] { "Masculino", "Femenino" });
            cbGenero.Location = new Point(118, 147);
            cbGenero.Name = "cbGenero";
            cbGenero.Size = new Size(146, 25);
            cbGenero.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 213);
            label3.Name = "label3";
            label3.Size = new Size(70, 19);
            label3.TabIndex = 4;
            label3.Text = "PODERES:";
            // 
            // clbPoderes
            // 
            clbPoderes.FormattingEnabled = true;
            clbPoderes.Items.AddRange(new object[] { "Volar", "Super Fuerza", "Velocidad", "Invisibilidad", "Telepatía", "Rayos laser", "Control mental", "Duplicación", "Cambio de forma" });
            clbPoderes.Location = new Point(119, 213);
            clbPoderes.Name = "clbPoderes";
            clbPoderes.Size = new Size(145, 104);
            clbPoderes.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.MenuHighlight;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = SystemColors.ButtonHighlight;
            btnGuardar.Location = new Point(669, 341);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(97, 41);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvHeroes
            // 
            dgvHeroes.AllowUserToAddRows = false;
            dgvHeroes.AllowUserToDeleteRows = false;
            dgvHeroes.AllowUserToResizeColumns = false;
            dgvHeroes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHeroes.BackgroundColor = SystemColors.ButtonHighlight;
            dgvHeroes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHeroes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHeroes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHeroes.Location = new Point(66, 388);
            dgvHeroes.MultiSelect = false;
            dgvHeroes.Name = "dgvHeroes";
            dgvHeroes.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHeroes.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHeroes.RowHeadersVisible = false;
            dgvHeroes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHeroes.Size = new Size(700, 138);
            dgvHeroes.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.InvenciblePNG;
            pictureBox1.Location = new Point(343, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(298, 309);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // FrmSuperheroes
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 553);
            Controls.Add(pictureBox1);
            Controls.Add(dgvHeroes);
            Controls.Add(btnGuardar);
            Controls.Add(clbPoderes);
            Controls.Add(label3);
            Controls.Add(cbGenero);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmSuperheroes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SuperHeroes";
            Load += FrmSuperheroes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHeroes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private Label label2;
        private ComboBox cbGenero;
        private Label label3;
        private CheckedListBox clbPoderes;
        private Button btnGuardar;
        private DataGridView dgvHeroes;
        private PictureBox pictureBox1;
    }
}
