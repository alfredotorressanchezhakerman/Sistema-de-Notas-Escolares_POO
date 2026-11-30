using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Sistema_de_Notas_Escolares_POO.Form2;
using static Sistema_de_Notas_Escolares_POO.Form2.Persona;

namespace Sistema_de_Notas_Escolares_POO
{
    public partial class frmCalificaciones : Form
    {
        private readonly string _rutaMaterias = Path.Combine(Application.StartupPath, "Materias.txt");
        private const string RutaArchivo = "Alumnos.txt";
        public frmCalificaciones()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            GuardarCalificaciones();

            this.Close();
            Form2 Regresar = new Form2();
            Regresar.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmCalificaciones_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            ConfigurarComboMaterias();
            CargarMateriasEnCombo();
            CargarCalificaciones();
        }

        private void ConfigurarGrid()
        {
            dgvAlumno.Columns.Clear();
            dgvAlumno.Columns.Add("Matricula", "Matrícula");
            dgvAlumno.Columns.Add("Nombre", "Nombre");
            dgvAlumno.Columns.Add("Materia", "Materia");
            dgvAlumno.Columns.Add("Calificacion", "Calificación");
        }
        private void CargarCalificaciones()
        {
            dgvAlumno.Rows.Clear();
            if (!File.Exists(RutaArchivo)) return;

            foreach (string linea in File.ReadAllLines(RutaArchivo))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] datos = linea.Split(',');
                if (datos.Length >= 4)
                {
                    dgvAlumno.Rows.Add(datos[0], datos[1], datos[2], datos[3]);
                }
            }
        }

        public void ActualizarMaterias()
        {
            CargarMateriasEnCombo();
        }
        private void ConfigurarComboMaterias()
        {
            cmbMaterias.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CargarMateriasEnCombo()
        {
            string materiaPrevia = cmbMaterias.SelectedItem?.ToString();
            cmbMaterias.Items.Clear();

            if (!File.Exists(_rutaMaterias)) return;

            foreach (string linea in File.ReadAllLines(_rutaMaterias))
            {
                string materia = linea.Trim();
                if (!string.IsNullOrWhiteSpace(materia) && !cmbMaterias.Items.Contains(materia))
                {
                    cmbMaterias.Items.Add(materia);
                }
            }

            if (!string.IsNullOrWhiteSpace(materiaPrevia) && cmbMaterias.Items.Contains(materiaPrevia))
            {
                cmbMaterias.SelectedItem = materiaPrevia;
            }
            else if (cmbMaterias.Items.Count > 0)
            {
                cmbMaterias.SelectedIndex = 0;
            }
        }

        private void GuardarCalificaciones()
        {
            List<string> lineas = new List<string>();
            foreach (DataGridViewRow row in dgvAlumno.Rows)
            {
                if (row.IsNewRow || row.Cells["Matricula"].Value == null) continue;

                string matricula = row.Cells["Matricula"].Value.ToString();
                string nombre = row.Cells["Nombre"].Value?.ToString() ?? "";
                string materia = row.Cells["Materia"].Value?.ToString() ?? "";
                string calificacion = row.Cells["Calificacion"].Value?.ToString() ?? "";

                lineas.Add($"{matricula},{nombre},{materia},{calificacion}");
            }

            File.WriteAllLines(RutaArchivo, lineas);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (dgvAlumno.CurrentRow == null || dgvAlumno.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione un alumno de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtCalificacionAlumno.Text, out double calif))
            {
                MessageBox.Show("Ingrese una calificación numérica válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string mat = dgvAlumno.CurrentRow.Cells["Matricula"].Value.ToString();
                string nom = dgvAlumno.CurrentRow.Cells["Nombre"].Value.ToString();
                Alumno alumno = new Alumno(mat, nom);
                alumno.AgregarCalificacion(cmbMaterias.Text, calif);

                dgvAlumno.CurrentRow.Cells["Materia"].Value = cmbMaterias.Text.Trim();
                dgvAlumno.CurrentRow.Cells["Calificacion"].Value = calif.ToString("F2");

                GuardarCalificaciones();
                MessageBox.Show("Calificación guardada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCalificacionAlumno.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAlumno.CurrentRow == null || dgvAlumno.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione un alumno para limpiar su calificación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvAlumno.CurrentRow.Cells["Materia"].Value = "";
            dgvAlumno.CurrentRow.Cells["Calificacion"].Value = "";
            GuardarCalificaciones();
            MessageBox.Show("Calificación eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvAlumno_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvAlumno.Rows[e.RowIndex].IsNewRow)
            {
                cmbMaterias.Text = dgvAlumno.Rows[e.RowIndex].Cells["Materia"].Value?.ToString();
                txtCalificacionAlumno.Text = dgvAlumno.Rows[e.RowIndex].Cells["Calificacion"].Value?.ToString();
            }
        }

        public void RefrescarGrid()
        {
            dgvAlumno.Rows.Clear();
            string rutaArchivo = "Alumnos.txt";
            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    if (datos.Length >= 4)
                    {
                        dgvAlumno.Rows.Add(datos[0], datos[1], datos[2], datos[3]);
                    }
                }
            }
        }

        private void cmbMaterias_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
