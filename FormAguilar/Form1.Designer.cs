namespace FormAguilar
{
    partial class FrmRegistroEstudiantes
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
            lblCédula = new Label();
            lblNombres = new Label();
            lblApellidos = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            lblFechaNacimiento = new Label();
            cmbCarrera = new ComboBox();
            lblcarrera = new Label();
            lblJornada = new Label();
            cmbJornada = new ComboBox();
            btnGrabar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblCédula
            // 
            lblCédula.AutoSize = true;
            lblCédula.Location = new Point(82, 55);
            lblCédula.Name = "lblCédula";
            lblCédula.Size = new Size(51, 19);
            lblCédula.TabIndex = 0;
            lblCédula.Text = "Cédula";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(68, 87);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(65, 19);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(69, 119);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(64, 19);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos";
            // 
            // txtCedula
            // 
            txtCedula.BackColor = SystemColors.ActiveCaption;
            txtCedula.Location = new Point(133, 48);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(105, 26);
            txtCedula.TabIndex = 3;
            // 
            // txtNombres
            // 
            txtNombres.BackColor = SystemColors.ActiveCaption;
            txtNombres.Location = new Point(133, 80);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(282, 26);
            txtNombres.TabIndex = 4;
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = SystemColors.ActiveCaption;
            txtApellidos.Location = new Point(133, 112);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(282, 26);
            txtApellidos.TabIndex = 5;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.CalendarMonthBackground = SystemColors.ActiveCaption;
            dtpFechaNacimiento.Location = new Point(133, 141);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(337, 26);
            dtpFechaNacimiento.TabIndex = 6;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(16, 148);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(117, 19);
            lblFechaNacimiento.TabIndex = 7;
            lblFechaNacimiento.Text = "Fecha Nacimiento";
            // 
            // cmbCarrera
            // 
            cmbCarrera.BackColor = SystemColors.ActiveCaption;
            cmbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Items.AddRange(new object[] { "Tecnologia Superior en Acción Pastoral", "Tecnologia Superior en Asistencia Pedagógica", "Tecnologia Superior en Administración", "Tecnologia Superior en Desarrollo de Software" });
            cmbCarrera.Location = new Point(133, 175);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(335, 27);
            cmbCarrera.TabIndex = 8;
            // 
            // lblcarrera
            // 
            lblcarrera.AutoSize = true;
            lblcarrera.Location = new Point(73, 183);
            lblcarrera.Name = "lblcarrera";
            lblcarrera.Size = new Size(54, 19);
            lblcarrera.TabIndex = 9;
            lblcarrera.Text = "Carrera";
            // 
            // lblJornada
            // 
            lblJornada.AutoSize = true;
            lblJornada.Location = new Point(73, 216);
            lblJornada.Name = "lblJornada";
            lblJornada.Size = new Size(57, 19);
            lblJornada.TabIndex = 11;
            lblJornada.Text = "Jornada";
            // 
            // cmbJornada
            // 
            cmbJornada.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJornada.FormattingEnabled = true;
            cmbJornada.Items.AddRange(new object[] { "Vespertina", "Nocturna" });
            cmbJornada.Location = new Point(133, 208);
            cmbJornada.Name = "cmbJornada";
            cmbJornada.Size = new Size(335, 27);
            cmbJornada.TabIndex = 10;
            // 
            // btnGrabar
            // 
            btnGrabar.BackColor = SystemColors.GrayText;
            btnGrabar.Font = new Font("Segoe UI", 9.163636F, FontStyle.Bold);
            btnGrabar.ForeColor = Color.Lime;
            btnGrabar.Location = new Point(145, 252);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(86, 26);
            btnGrabar.TabIndex = 12;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = false;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.GrayText;
            btnLimpiar.Font = new Font("Segoe UI", 9.163636F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.Yellow;
            btnLimpiar.Location = new Point(237, 252);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(86, 26);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.GrayText;
            btnSalir.Font = new Font("Segoe UI", 9.163636F, FontStyle.Bold);
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(329, 252);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(86, 26);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmRegistroEstudiantes
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGrabar);
            Controls.Add(lblJornada);
            Controls.Add(cmbJornada);
            Controls.Add(lblcarrera);
            Controls.Add(cmbCarrera);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtCedula);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(lblCédula);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmRegistroEstudiantes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro Estudiantes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCédula;
        private Label lblNombres;
        private Label lblApellidos;
        private TextBox txtCedula;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblFechaNacimiento;
        private ComboBox cmbCarrera;
        private Label lblcarrera;
        private Label lblJornada;
        private ComboBox cmbJornada;
        private Button btnGrabar;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
