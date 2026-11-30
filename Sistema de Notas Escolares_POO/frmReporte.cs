using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Notas_Escolares_POO
{
    public partial class frmReporte : Form
    {
        private List<ReporteAlumno> alumnos = new List<ReporteAlumno>();
        private string _rutaArchivo = "Alumnos.txt";

        public class ReporteAlumno
        {
            public string Matricula { get; set; }
            public string Nombre { get; set; }
            public string Materia { get; set; }
            public string Calificacion { get; set; }
        }
        public frmReporte()
        {
            InitializeComponent();
        }
 
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 Form2 = new Form2();
            Form2.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0)
            {
                return;
            }

            //Obtener la fila seleccionada
            DataGridViewRow filaSeleccionada = dgvAlumnos.Rows[e.RowIndex];
        }

        private void frmReporte_Load(object sender, EventArgs e)
        {
            LeerArchivo();
            dgvAlumnos.DataSource = null;
            dgvAlumnos.DataSource = alumnos;
        }

        private void LeerArchivo()
        {
          alumnos.Clear();
            //Verificar si el archivo existe
            if (!File.Exists(_rutaArchivo))
            {
               MessageBox.Show("El archivo no existe.");
                return;
            }

            //leer todas las líneas del archivo
            string[] lineas = File.ReadAllLines(_rutaArchivo);
            foreach (string linea in lineas)
            {
                //No procesar líneas vacías
                if (string.IsNullOrWhiteSpace(linea)) continue;

                //Separar los datos por "|"
                string[] datos = linea.Split('|');

                if (datos.Length >= 4)
                {
              ReporteAlumno registro = new ReporteAlumno
                    {
                        Matricula = datos[0],
                        Nombre = datos[1],
                        Materia = datos[2],
                        Calificacion = datos[3]
                    };
                    alumnos.Add(registro);
                }
            }
        }
    }
}
