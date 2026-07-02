namespace SistemaGestionTurnosClinica
{
    partial class FormMiPerfil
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
            TreeNode treeNode1 = new TreeNode("Crear");
            TreeNode treeNode2 = new TreeNode("Reprogramar");
            TreeNode treeNode3 = new TreeNode("Cancelar");
            TreeNode treeNode4 = new TreeNode("Turnos", new TreeNode[] { treeNode1, treeNode2, treeNode3 });
            btnGuardar = new Button();
            lblUsuario = new Label();
            lblApellido = new Label();
            txtApellido = new TextBox();
            txtUsuario = new TextBox();
            btnVolver = new Button();
            lblEmail = new Label();
            lblNombre = new Label();
            txtEmail = new TextBox();
            txtNombre = new TextBox();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            tabPage2 = new TabPage();
            cbAdministrador = new CheckBox();
            cbRecepcionista = new CheckBox();
            cbMedico = new CheckBox();
            cbPaciente = new CheckBox();
            tabPage3 = new TabPage();
            treeViewAcciones = new TreeView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(618, 158);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 37);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(25, 43);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(15, 95);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(126, 92);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(210, 27);
            txtApellido.TabIndex = 3;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(126, 40);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.ReadOnly = true;
            txtUsuario.Size = new Size(210, 27);
            txtUsuario.TabIndex = 4;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(334, 292);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(120, 37);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(417, 99);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(399, 46);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Nombre:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(491, 95);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(237, 27);
            txtEmail.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(491, 43);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 9;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(328, 162);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(417, 159);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 11;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(32, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(777, 252);
            tabControl1.TabIndex = 12;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblTelefono);
            tabPage1.Controls.Add(txtTelefono);
            tabPage1.Controls.Add(txtNombre);
            tabPage1.Controls.Add(btnGuardar);
            tabPage1.Controls.Add(cmbEstado);
            tabPage1.Controls.Add(lblEstado);
            tabPage1.Controls.Add(lblUsuario);
            tabPage1.Controls.Add(lblApellido);
            tabPage1.Controls.Add(txtEmail);
            tabPage1.Controls.Add(txtApellido);
            tabPage1.Controls.Add(lblNombre);
            tabPage1.Controls.Add(txtUsuario);
            tabPage1.Controls.Add(lblEmail);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(769, 219);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Datos";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(25, 159);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 13;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(109, 156);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(166, 27);
            txtTelefono.TabIndex = 14;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(cbAdministrador);
            tabPage2.Controls.Add(cbRecepcionista);
            tabPage2.Controls.Add(cbMedico);
            tabPage2.Controls.Add(cbPaciente);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(769, 219);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Grupos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // cbAdministrador
            // 
            cbAdministrador.AutoSize = true;
            cbAdministrador.Location = new Point(54, 168);
            cbAdministrador.Name = "cbAdministrador";
            cbAdministrador.Size = new Size(126, 24);
            cbAdministrador.TabIndex = 7;
            cbAdministrador.Text = "Administrador";
            cbAdministrador.UseVisualStyleBackColor = true;
            // 
            // cbRecepcionista
            // 
            cbRecepcionista.AutoSize = true;
            cbRecepcionista.Location = new Point(57, 124);
            cbRecepcionista.Name = "cbRecepcionista";
            cbRecepcionista.Size = new Size(123, 24);
            cbRecepcionista.TabIndex = 6;
            cbRecepcionista.Text = "Recepcionista";
            cbRecepcionista.UseVisualStyleBackColor = true;
            // 
            // cbMedico
            // 
            cbMedico.AutoSize = true;
            cbMedico.Location = new Point(57, 83);
            cbMedico.Name = "cbMedico";
            cbMedico.Size = new Size(81, 24);
            cbMedico.TabIndex = 5;
            cbMedico.Text = "Médico";
            cbMedico.UseVisualStyleBackColor = true;
            // 
            // cbPaciente
            // 
            cbPaciente.AutoSize = true;
            cbPaciente.Location = new Point(57, 38);
            cbPaciente.Name = "cbPaciente";
            cbPaciente.Size = new Size(86, 24);
            cbPaciente.TabIndex = 4;
            cbPaciente.Text = "Paciente";
            cbPaciente.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(treeViewAcciones);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(769, 219);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Acciones";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // treeViewAcciones
            // 
            treeViewAcciones.Location = new Point(18, 16);
            treeViewAcciones.Name = "treeViewAcciones";
            treeNode1.Name = "Nodo1";
            treeNode1.Text = "Crear";
            treeNode2.Name = "Nodo2";
            treeNode2.Text = "Reprogramar";
            treeNode3.Name = "Nodo3";
            treeNode3.Text = "Cancelar";
            treeNode4.Name = "Nodo0";
            treeNode4.Text = "Turnos";
            treeViewAcciones.Nodes.AddRange(new TreeNode[] { treeNode4 });
            treeViewAcciones.Size = new Size(342, 197);
            treeViewAcciones.TabIndex = 0;
            // 
            // FormMiPerfil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(841, 357);
            Controls.Add(tabControl1);
            Controls.Add(btnVolver);
            Name = "FormMiPerfil";
            Text = "Mi Perfil";
            Load += FormMiPerfil_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuardar;
        private Label lblUsuario;
        private Label lblApellido;
        private TextBox txtApellido;
        private TextBox txtUsuario;
        private Button btnVolver;
        private Label lblEmail;
        private Label lblNombre;
        private TextBox txtEmail;
        private TextBox txtNombre;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TreeView treeViewAcciones;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private CheckBox cbAdministrador;
        private CheckBox cbRecepcionista;
        private CheckBox cbMedico;
        private CheckBox cbPaciente;
    }
}