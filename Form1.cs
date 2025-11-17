using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Conexion_a_una_base_de_datos.Entidades;

namespace Conexion_a_una_base_de_datos
{
    public partial class Form1 : Form
    {
        private readonly EmpleadosRepositorio _repo;
        private List<Empleados> _listaEmpleados = new();

        public Form1()
        {
            InitializeComponent();
            _repo = new EmpleadosRepositorio();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            try
            {
                _listaEmpleados = _repo.ObtenerTodos();
                dgvEmpleados.DataSource = null;
                dgvEmpleados.DataSource = _listaEmpleados;
                // Ocultar propiedades si fuera necesario
                if (dgvEmpleados.Columns["idempleado"] != null)
                {
                    dgvEmpleados.Columns["idempleado"].HeaderText = "ID";
                }
                if (dgvEmpleados.Columns["apellido"] != null)
                    dgvEmpleados.Columns["apellido"].HeaderText = "Apellido";
                if (dgvEmpleados.Columns["nombre"] != null)
                    dgvEmpleados.Columns["nombre"].HeaderText = "Nombre";
                if (dgvEmpleados.Columns["direccion"] != null)
                    dgvEmpleados.Columns["direccion"].HeaderText = "Dirección";
                if (dgvEmpleados.Columns["email"] != null)
                    dgvEmpleados.Columns["email"].HeaderText = "Email";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEmpleados_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            if (dgvEmpleados.CurrentRow.DataBoundItem is Empleados emp)
            {
                txtId.Text = emp.idempleado.ToString();
                txtApellido.Text = emp.apellido ?? string.Empty;
                txtNombre.Text = emp.nombre ?? string.Empty;
                txtDireccion.Text = emp.direccion ?? string.Empty;
                txtEmail.Text = emp.email ?? string.Empty;
            }
        }

        private void btnCargar_Click(object? sender, EventArgs e)
        {
            CargarEmpleados();
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            txtApellido.Focus();
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtEmail.Text = string.Empty;
            dgvEmpleados.ClearSelection();
        }

        private Empleados ObtenerEmpleadoDesdeCampos()
        {
            var emp = new Empleados();
            if (int.TryParse(txtId.Text, out var id))
                emp.idempleado = id;
            emp.apellido = txtApellido.Text.Trim();
            emp.nombre = txtNombre.Text.Trim();
            emp.direccion = txtDireccion.Text.Trim();
            emp.email = txtEmail.Text.Trim();
            return emp;
        }

        private void btnInsertar_Click(object? sender, EventArgs e)
        {
            try
            {
                var nuevo = ObtenerEmpleadoDesdeCampos();
                if (string.IsNullOrWhiteSpace(nuevo.apellido) && string.IsNullOrWhiteSpace(nuevo.nombre))
                {
                    MessageBox.Show("Apellido o Nombre deben tener valor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var id = _repo.Insertar(nuevo);
                if (id > 0)
                {
                    MessageBox.Show("Empleado insertado. ID: " + id, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEmpleados();
                    SeleccionarPorId(id);
                }
                else
                {
                    MessageBox.Show("No se pudo insertar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarPorId(int id)
        {
            for (int i = 0; i < dgvEmpleados.Rows.Count; i++)
            {
                if (dgvEmpleados.Rows[i].DataBoundItem is Empleados e && e.idempleado == id)
                {
                    dgvEmpleados.ClearSelection();
                    dgvEmpleados.Rows[i].Selected = true;
                    dgvEmpleados.FirstDisplayedScrollingRowIndex = i;
                    return;
                }
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                var emp = ObtenerEmpleadoDesdeCampos();
                if (emp.idempleado <= 0)
                {
                    MessageBox.Show("Seleccione un empleado válido para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var ok = _repo.Actualizar(emp);
                if (ok)
                {
                    MessageBox.Show("Empleado actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEmpleados();
                    SeleccionarPorId(emp.idempleado);
                }
                else
                {
                    MessageBox.Show("No se actualizó ningún registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text, out var id) || id <= 0)
                {
                    MessageBox.Show("Seleccione un empleado válido para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var resp = MessageBox.Show("¿Eliminar empleado seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp != DialogResult.Yes) return;
                var ok = _repo.Eliminar(id);
                if (ok)
                {
                    MessageBox.Show("Empleado eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEmpleados();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("No se eliminó el empleado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
