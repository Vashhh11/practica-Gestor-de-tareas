using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_de_Tareas
{
    public partial class Form1 : Form
    {
        // 4.1) Lista en memoria
        List<Tarea> listaTareas = new List<Tarea>();

        public Form1()
        {
            InitializeComponent();
            // 4.2) Configuración inicial (opcional si ya lo hiciste en el diseñador)
            dgvTareas.AutoGenerateColumns = true;
            dgvTareas.ReadOnly = true;
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.MultiSelect = false;
            dgvTareas.AllowUserToAddRows = false;

            // Si no cargaste los Items del ComboBox en el diseñador, descomenta esto:
            // cmbEstado.Items.Clear();
            // cmbEstado.Items.AddRange(new object[] { "No realizada", "En proceso", "Terminada" });
            if (cmbEstado.Items.Count > 0 && cmbEstado.SelectedIndex < 0)
                cmbEstado.SelectedIndex = 0;
        }

        // 4.3) Refrescar el DataGridView
        private void ActualizarGrid()
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = listaTareas;
        }

        // 4.4) Limpiar entradas (útil después de agregar/editar/eliminar)
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtLugar.Clear();
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Today;
            txtCodigo.Focus();
        }

        // 4.5) Validaciones simples
        private bool CamposValidos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el código.");
                txtCodigo.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre.");
                txtNombre.Focus();
                return false;
            }
            if (cmbEstado.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un estado.");
                cmbEstado.DroppedDown = true;
                return false;
            }
            return true;
        }

        // 4.6) Verificar si ya existe un código (para evitar duplicados)
        private bool ExisteCodigo(string codigo, int? ignorarIndex = null)
        {
            for (int i = 0; i < listaTareas.Count; i++)
            {
                if (listaTareas[i].Codigo == codigo)
                {
                    if (ignorarIndex.HasValue && i == ignorarIndex.Value) continue;
                    return true;
                }
            }
            return false;
        }

        // 4.7) AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;

            string codigo = txtCodigo.Text.Trim();
            if (ExisteCodigo(codigo))
            {
                MessageBox.Show("Ya existe una tarea con ese código.");
                return;
            }

            Tarea nueva = new Tarea()
            {
                Codigo = codigo,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text.Trim(),
                Estado = cmbEstado.SelectedItem.ToString()
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            LimpiarCampos();
            MessageBox.Show("Tarea agregada correctamente.");
        }

        // 4.8) EDITAR
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para editar.");
                return;
            }
            if (!CamposValidos()) return;

            int index = dgvTareas.SelectedRows[0].Index;
            string codigoNuevo = txtCodigo.Text.Trim();

            // Evitar duplicar código al editar
            if (ExisteCodigo(codigoNuevo, index))
            {
                MessageBox.Show("Ya existe otra tarea con ese código.");
                return;
            }

            listaTareas[index].Codigo = codigoNuevo;
            listaTareas[index].Nombre = txtNombre.Text.Trim();
            listaTareas[index].Descripcion = txtDescripcion.Text.Trim();
            listaTareas[index].Fecha = dtpFecha.Value;
            listaTareas[index].Lugar = txtLugar.Text.Trim();
            listaTareas[index].Estado = cmbEstado.SelectedItem.ToString();

            ActualizarGrid();
            MessageBox.Show("Tarea editada correctamente.");
        }

        // 4.9) ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            var r = MessageBox.Show("¿Eliminar la tarea seleccionada?", "Confirmación",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                LimpiarCampos();
                MessageBox.Show("Tarea eliminada correctamente.");
            }
        }

        // 4.10) Cargar datos a los TextBox al seleccionar una fila
        private void dgvTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTareas.Rows.Count)
            {
                // Puedes tomar por celdas (índices)...
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value?.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value?.ToString();

                // Fecha
                object fechaObj = dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                if (fechaObj is DateTime dt) dtpFecha.Value = dt;

                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value?.ToString();
                string estado = dgvTareas.Rows[e.RowIndex].Cells[5].Value?.ToString();

                // Seleccionar en el ComboBox el texto que trae la fila
                if (!string.IsNullOrEmpty(estado))
                    cmbEstado.SelectedItem = estado;
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;

            string codigo = txtCodigo.Text.Trim();
            if (ExisteCodigo(codigo))
            {
                MessageBox.Show("Ya existe una tarea con ese código.");
                return;
            }

            Tarea nueva = new Tarea()
            {
                Codigo = codigo,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text.Trim(),
                Estado = cmbEstado.SelectedItem.ToString()
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            LimpiarCampos();
            MessageBox.Show("Tarea agregada correctamente.");
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {

            if (dgvTareas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para editar.");
                return;
            }
            if (!CamposValidos()) return;

            int index = dgvTareas.SelectedRows[0].Index;
            string codigoNuevo = txtCodigo.Text.Trim();

            // Evitar duplicar código al editar
            if (ExisteCodigo(codigoNuevo, index))
            {
                MessageBox.Show("Ya existe otra tarea con ese código.");
                return;
            }

            listaTareas[index].Codigo = codigoNuevo;
            listaTareas[index].Nombre = txtNombre.Text.Trim();
            listaTareas[index].Descripcion = txtDescripcion.Text.Trim();
            listaTareas[index].Fecha = dtpFecha.Value;
            listaTareas[index].Lugar = txtLugar.Text.Trim();
            listaTareas[index].Estado = cmbEstado.SelectedItem.ToString();

            ActualizarGrid();
            MessageBox.Show("Tarea editada correctamente.");
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

            if (dgvTareas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            var r = MessageBox.Show("¿Eliminar la tarea seleccionada?", "Confirmación",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                LimpiarCampos();
                MessageBox.Show("Tarea eliminada correctamente.");
            }
        }

        private void dgvTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpFecha.Value = (DateTime)dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbEstado.SelectedItem = dgvTareas.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscarCodigo.Text.Trim();
            var resultado = listaTareas.Where(t => t.Codigo == codigo).ToList();

            dgvBusqueda.DataSource = null;
            dgvBusqueda.DataSource = resultado;

            if (resultado.Count == 0)
                MessageBox.Show("No se encontró ninguna tarea con ese código.");
        }

        private void btnBuscarEstado_Click(object sender, EventArgs e)
        {
            if (cmbBuscarEstado.SelectedItem != null)
            {
                string estado = cmbBuscarEstado.SelectedItem.ToString();
                var resultado = listaTareas.Where(t => t.Estado == estado).ToList();

                dgvBusqueda.DataSource = null;
                dgvBusqueda.DataSource = resultado;

                if (resultado.Count == 0)
                    MessageBox.Show("No se encontraron tareas con ese estado.");
            }
            else
            {
                MessageBox.Show("Seleccione un estado para buscar.");
            }
        }

        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarFecha_Click_1(object sender, EventArgs e)
        {
            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            var resultado = listaTareas
                .Where(t => t.Fecha.Date >= inicio && t.Fecha.Date <= fin)
                .ToList();

            dgvBusqueda.DataSource = null;
            dgvBusqueda.DataSource = resultado;

            if (resultado.Count == 0)
                MessageBox.Show("No se encontraron tareas en ese rango de fechas.");

        }

        private void btnMostrarTodas_Click(object sender, EventArgs e)
        {
            dgvBusqueda.DataSource = null;
            dgvBusqueda.DataSource = listaTareas;
        }
    }
    
}
