using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Conexion_a_una_base_de_datos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvEmpleados;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtId;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtDireccion;
        private TextBox txtEmail;
        private Button btnCargar;
        private Button btnNuevo;
        private Button btnInsertar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.dgvEmpleados = new DataGridView();
            this.label1 = new Label();
            this.txtId = new TextBox();
            this.label2 = new Label();
            this.txtApellido = new TextBox();
            this.label3 = new Label();
            this.txtNombre = new TextBox();
            this.label4 = new Label();
            this.txtDireccion = new TextBox();
            this.label5 = new Label();
            this.txtEmail = new TextBox();
            this.btnCargar = new Button();
            this.btnNuevo = new Button();
            this.btnInsertar = new Button();
            this.btnActualizar = new Button();
            this.btnEliminar = new Button();
            this.btnLimpiar = new Button();

            ((ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpleados.Location = new System.Drawing.Point(12, 12);
            this.dgvEmpleados.MultiSelect = false;
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleados.Size = new System.Drawing.Size(560, 420);
            this.dgvEmpleados.TabIndex = 0;
            this.dgvEmpleados.SelectionChanged += new EventHandler(this.dgvEmpleados_SelectionChanged);

            // 
            // Labels and TextBoxes (right panel)
            // 
            // label1 - ID
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(590, 20);
            this.label1.Text = "ID:";
            // txtId
            this.txtId.Location = new System.Drawing.Point(590, 40);
            this.txtId.ReadOnly = false; // habilitado para que el usuario pueda ingresar el id
            this.txtId.Width = 180;

            // label2 - Apellido
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(590, 80);
            this.label2.Text = "Apellido:";
            // txtApellido
            this.txtApellido.Location = new System.Drawing.Point(590, 100);
            this.txtApellido.Width = 180;

            // label3 - Nombre
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(590, 140);
            this.label3.Text = "Nombre:";
            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(590, 160);
            this.txtNombre.Width = 180;

            // label4 - Direccion
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(590, 200);
            this.label4.Text = "Dirección:";
            // txtDireccion
            this.txtDireccion.Location = new System.Drawing.Point(590, 220);
            this.txtDireccion.Width = 180;

            // label5 - Email
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(590, 260);
            this.label5.Text = "Email:";
            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(590, 280);
            this.txtEmail.Width = 180;

            // Buttons
            // btnCargar
            this.btnCargar.Location = new System.Drawing.Point(590, 330);
            this.btnCargar.Size = new System.Drawing.Size(85, 30);
            this.btnCargar.Text = "Cargar";
            this.btnCargar.Click += new EventHandler(this.btnCargar_Click);

            // btnNuevo
            this.btnNuevo.Location = new System.Drawing.Point(685, 330);
            this.btnNuevo.Size = new System.Drawing.Size(85, 30);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);

            // btnInsertar
            this.btnInsertar.Location = new System.Drawing.Point(590, 370);
            this.btnInsertar.Size = new System.Drawing.Size(85, 30);
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.Click += new EventHandler(this.btnInsertar_Click);

            // btnActualizar
            this.btnActualizar.Location = new System.Drawing.Point(685, 370);
            this.btnActualizar.Size = new System.Drawing.Size(85, 30);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new EventHandler(this.btnActualizar_Click);

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(590, 410);
            this.btnEliminar.Size = new System.Drawing.Size(85, 30);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

            // btnLimpiar
            this.btnLimpiar.Location = new System.Drawing.Point(685, 410);
            this.btnLimpiar.Size = new System.Drawing.Size(85, 30);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(784, 441);
            this.Controls.Add(this.dgvEmpleados);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnInsertar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Text = "Gestión de Empleados";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(this.Form1_Load);

            ((ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
