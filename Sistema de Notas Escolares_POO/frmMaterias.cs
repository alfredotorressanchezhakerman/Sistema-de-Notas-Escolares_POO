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

namespace Sistema_de_Notas_Escolares_POO
{
    public partial class frmMaterias : Form
    {
        private readonly string rutaMaterias = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Materias.txt"
        );
        private const string RutaMaterias = "Materias.txt";
        public frmMaterias()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 frm = new Form2();
            frm.Show();
        }

        private void listMaterias_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmMaterias_Load(object sender, EventArgs e)
        {
            CargarMaterias();
        }

        private void CargarMaterias()
        {
            listMaterias.Items.Clear();
            if (!File.Exists(RutaMaterias)) return;

            foreach (string linea in File.ReadAllLines(RutaMaterias))
            {
                string materia = linea.Trim();
                if (!string.IsNullOrWhiteSpace(materia))
                {
                    listMaterias.Items.Add(new ListViewItem(materia));
                }
            }
        }

        private void GuardarMaterias()
        {
            List<string> materias = new List<string>();
            foreach (ListViewItem item in listMaterias.Items)
            {
                materias.Add(item.Text.Trim());
            }
            File.WriteAllLines(RutaMaterias, materias);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nuevaMateria = txtNuevaMateria.Text.Trim();
            if(string.IsNullOrWhiteSpace(nuevaMateria))
            {
                MessageBox.Show("Por favor, ingrese una materia válida.", "Esa no tiene nada o Esta mal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool materiaExistente = listMaterias.Items.Cast<ListViewItem>().Any(item => item.Text.Equals(nuevaMateria, StringComparison.OrdinalIgnoreCase));

            if (materiaExistente)
            {
                MessageBox.Show("La materia ya existe en la lista.", "No pomgas la misma", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Materia agregada correctamente.", "Ey", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listMaterias.Items.Add(new ListViewItem(nuevaMateria));
            GuardarMaterias();
            txtNuevaMateria.Clear();
            txtNuevaMateria.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            ListViewItem itemSeleccionado = (ListViewItem)listMaterias.SelectedItems[0];
            string editada = txtNuevaMateria.Text.Trim();
            itemSeleccionado.Text = editada;

            bool duplicada = listMaterias.Items.Cast<ListViewItem>().Any(item => item != itemSeleccionado && item.Text.Equals(editada, StringComparison.OrdinalIgnoreCase));

            if (duplicada)
            {
                MessageBox.Show("Ya existe otra materia con ese nombre.", "Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (listMaterias.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione una materia para editar.", "OJO :)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(editada))
            {
                MessageBox.Show("Ingrese el nombre de la nueva materia.", "OJO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GuardarMaterias();
            txtNuevaMateria.Clear();

            MessageBox.Show("Materia editada correctamente.", "Buenas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarMaterias();
        }

        private void listMaterias_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listMaterias.SelectedItems.Count > 0)
            {
                txtNuevaMateria.Text = ((ListViewItem)listMaterias.SelectedItems[0]).Text;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (listMaterias.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona una materia para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if(MessageBox.Show("¿Estás seguro de que deseas eliminar la materia seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            listMaterias.Items.Remove(listMaterias.SelectedItems[0]);
            GuardarMaterias();
            txtNuevaMateria.Clear();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            GuardarMaterias();
            this.Close();
            Form2 form = new Form2();
            form.Show();
        }
    }
}
