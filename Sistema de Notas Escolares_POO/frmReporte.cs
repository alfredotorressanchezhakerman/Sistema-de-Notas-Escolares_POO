using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Sistema_de_Notas_Escolares_POO
{
    public partial class frmReporte : Form
    {
        private readonly string rutaAlumnos = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Alumnos.txt"
        );

        private readonly string rutaReportes = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Reportes.txt"
        );

        private readonly string rutaMaterias = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Materias.txt"
        );

        private List<Alumno> alumnos = new List<Alumno>();
        private List<ReporteAlumno> reportes = new List<ReporteAlumno>();

        public class Alumno
        {
            public string Matricula { get; set; }
            public string Nombre { get; set; }
        }

        public class ReporteAlumno
        {
            public string Matricula { get; set; }
            public string Nombre { get; set; }
            public string Materia { get; set; }
            public string Descripcion { get; set; }
        }

        public frmReporte()
        {
            InitializeComponent();

            dgvAlumnosCargar.AutoGenerateColumns = true;
            dgvAlumnosCargar.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnosCargar.MultiSelect = false;
            dgvAlumnosCargar.ReadOnly = true;
            dgvAlumnosCargar.AllowUserToAddRows = false;

            // Esta línea es necesaria
            this.Load += frmReporte_Load;

            txtBuscarNombre.TextChanged += txtBuscar_TextChanged;
            dgvAlumnosCargar.SelectionChanged += dgvAlumnos_SelectionChanged;
            cmbMateria.SelectedIndexChanged += cboMateria_SelectedIndexChanged;

            btnGuardar.Click += btnGuardar_Click;
            btnGuardarTXT.Click += btnTXT_Click;
            btnGuardarPDF.Click += btnPDF_Click;
            btnCancelarInicio.Click += btnCancelar_Click;
        }

        private void frmReporte_Load(object sender, EventArgs e)
        {
            CargarMaterias();
            CargarAlumnos();
            CargarReportes();
            MostrarAlumnos(alumnos);
        }

        private void CargarMaterias()
        {
            cmbMateria.Items.Clear();

            if (!File.Exists(rutaMaterias))
            {
                return;
            }

            string[] materias = File.ReadAllLines(
                rutaMaterias,
                Encoding.UTF8
            );

            foreach (string linea in materias)
            {
                string materia = linea.Trim();

                if (string.IsNullOrWhiteSpace(materia))
                {
                    continue;
                }

                if (!cmbMateria.Items.Contains(materia))
                {
                    cmbMateria.Items.Add(materia);
                }
            }

            if (cmbMateria.Items.Count > 0)
            {
                cmbMateria.SelectedIndex = 0;
            }
        }

        private void CargarAlumnos()
        {
            alumnos.Clear();

            if (!File.Exists(rutaAlumnos))
            {
                MessageBox.Show(
                    "No se encontró Alumnos.txt en:\n" + rutaAlumnos,
                    "Archivo no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string[] lineas = File.ReadAllLines(
                rutaAlumnos,
                Encoding.UTF8
            );

            foreach (string lineaOriginal in lineas)
            {
                string linea = lineaOriginal.Trim();

                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                string[] datos = linea.Split(',');

                // El archivo debe tener matrícula y nombre
                if (datos.Length < 2)
                {
                    continue;
                }

                // Ignorar encabezado
                if (datos[0].Trim().Equals(
                    "Matricula",
                    StringComparison.OrdinalIgnoreCase) ||
                    datos[0].Trim().Equals(
                    "Matrícula",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                alumnos.Add(new Alumno
                {
                    Matricula = datos[0].Trim(),
                    Nombre = datos[1].Trim()
                });
            }
        }

        private void CargarReportes()
        {
            reportes.Clear();

            if (!File.Exists(rutaReportes))
            {
                return;
            }

            string[] lineas = File.ReadAllLines(
                rutaReportes,
                Encoding.UTF8
            );

            foreach (string lineaOriginal in lineas)
            {
                string linea = lineaOriginal.Trim();

                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                string[] datos = linea.Split('|');

                if (datos.Length < 4)
                {
                    continue;
                }

                if (datos[0].Equals(
                    "Matricula",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                reportes.Add(new ReporteAlumno
                {
                    Matricula = datos[0],
                    Nombre = datos[1],
                    Materia = datos[2],
                    Descripcion = datos[3]
                });
            }
        }

        private void MostrarAlumnos(List<Alumno> lista)
        {
            dgvAlumnosCargar.DataSource = null;
            dgvAlumnosCargar.AutoGenerateColumns = true;
            dgvAlumnosCargar.DataSource = lista;

            if (dgvAlumnosCargar.Columns["Matricula"] != null)
            {
                dgvAlumnosCargar.Columns["Matricula"].HeaderText =
                    "Matrícula";
            }

            if (dgvAlumnosCargar.Columns["Nombre"] != null)
            {
                dgvAlumnosCargar.Columns["Nombre"].HeaderText =
                    "Nombre";
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBuscarNombre.Text.Trim().ToLower();

            List<Alumno> filtrados = alumnos
                .Where(a =>
                    a.Matricula.ToLower().Contains(texto) ||
                    a.Nombre.ToLower().Contains(texto))
                .ToList();

            MostrarAlumnos(filtrados);
        }

        private void dgvAlumnos_SelectionChanged(
            object sender,
            EventArgs e)
        {
            CargarReporteSeleccionado();
        }

        private void cboMateria_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            CargarReporteSeleccionado();
        }

        private void CargarReporteSeleccionado()
        {
            if (dgvAlumnosCargar.CurrentRow == null)
            {
                rtbDescripcionReporte.Clear();
                return;
            }

            Alumno alumno =
                dgvAlumnosCargar.CurrentRow.DataBoundItem as Alumno;

            if (alumno == null)
            {
                return;
            }

            string materia = cmbMateria.Text.Trim();

            ReporteAlumno reporte = reportes.FirstOrDefault(r =>
                r.Matricula == alumno.Matricula &&
                r.Materia == materia
            );

            if (reporte != null)
            {
                rtbDescripcionReporte.Text = reporte.Descripcion;
            }
            else
            {
                rtbDescripcionReporte.Clear();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (dgvAlumnosCargar.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione un alumno.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbMateria.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Seleccione una materia.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string descripcion = rtbDescripcionReporte.Text.Trim();

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show(
                    "Escriba el reporte del alumno.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Alumno alumno =
                dgvAlumnosCargar.CurrentRow.DataBoundItem as Alumno;

            if (alumno == null)
            {
                return;
            }

            string materia = cmbMateria.Text.Trim();

            ReporteAlumno reporteExistente = reportes.FirstOrDefault(r =>
                r.Matricula == alumno.Matricula &&
                r.Materia == materia
            );

            if (reporteExistente != null)
            {
                reporteExistente.Nombre = alumno.Nombre;
                reporteExistente.Descripcion = LimpiarTexto(descripcion);
            }
            else
            {
                reportes.Add(new ReporteAlumno
                {
                    Matricula = alumno.Matricula,
                    Nombre = alumno.Nombre,
                    Materia = materia,
                    Descripcion = LimpiarTexto(descripcion)
                });
            }

            GuardarReportes();

            MessageBox.Show(
                "El reporte se guardó correctamente.",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void GuardarReportes()
        {
            using (StreamWriter escritor = new StreamWriter(
                rutaReportes,
                false,
                Encoding.UTF8))
            {
                escritor.WriteLine(
                    "Matricula|Nombre|Materia|Descripcion"
                );

                foreach (ReporteAlumno reporte in reportes)
                {
                    escritor.WriteLine(
                        LimpiarTexto(reporte.Matricula) + "|" +
                        LimpiarTexto(reporte.Nombre) + "|" +
                        LimpiarTexto(reporte.Materia) + "|" +
                        LimpiarTexto(reporte.Descripcion)
                    );
                }
            }
        }

        private void btnTXT_Click(object sender, EventArgs e)
        {
            if (reportes.Count == 0)
            {
                MessageBox.Show(
                    "No hay reportes guardados.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (SaveFileDialog guardar =
                   new SaveFileDialog())
            {
                guardar.Filter =
                    "Archivo de texto (*.txt)|*.txt";
                guardar.FileName = "ReporteEscolar.txt";

                if (guardar.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                using (StreamWriter escritor = new StreamWriter(
                    guardar.FileName,
                    false,
                    Encoding.UTF8))
                {
                    escritor.WriteLine(
                        "MATRÍCULA|NOMBRE|MATERIA|REPORTE"
                    );

                    foreach (ReporteAlumno reporte in reportes)
                    {
                        escritor.WriteLine(
                            reporte.Matricula + "|" +
                            reporte.Nombre + "|" +
                            reporte.Materia + "|" +
                            reporte.Descripcion
                        );
                    }
                }

                MessageBox.Show(
                    "El archivo TXT se creó correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (reportes.Count == 0)
            {
                MessageBox.Show(
                    "No hay reportes guardados.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (SaveFileDialog guardar =
                   new SaveFileDialog())
            {
                guardar.Filter =
                    "Archivo PDF (*.pdf)|*.pdf";
                guardar.FileName = "ReporteEscolar.pdf";

                if (guardar.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    QuestPDF.Settings.License =
                        LicenseType.Community;

                    Document.Create(documento =>
                    {
                        documento.Page(pagina =>
                        {
                            pagina.Size(PageSizes.A4);
                            pagina.Margin(30);

                            pagina.Header()
                                .Text("Reporte escolar de alumnos")
                                .FontSize(20)
                                .Bold()
                                .AlignCenter();

                            pagina.Content()
                                .PaddingTop(20)
                                .Table(tabla =>
                                {
                                    tabla.ColumnsDefinition(columnas =>
                                    {
                                        columnas.RelativeColumn(1);
                                        columnas.RelativeColumn(2);
                                        columnas.RelativeColumn(2);
                                        columnas.RelativeColumn(4);
                                    });

                                    tabla.Header(encabezado =>
                                    {
                                        encabezado.Cell()
                                            .Element(EstiloCelda)
                                            .Text("Matrícula")
                                            .Bold();

                                        encabezado.Cell()
                                            .Element(EstiloCelda)
                                            .Text("Nombre")
                                            .Bold();

                                        encabezado.Cell()
                                            .Element(EstiloCelda)
                                            .Text("Materia")
                                            .Bold();

                                        encabezado.Cell()
                                            .Element(EstiloCelda)
                                            .Text("Reporte")
                                            .Bold();
                                    });

                                    foreach (ReporteAlumno reporte
                                             in reportes)
                                    {
                                        tabla.Cell()
                                            .Element(EstiloCelda)
                                            .Text(reporte.Matricula);

                                        tabla.Cell()
                                            .Element(EstiloCelda)
                                            .Text(reporte.Nombre);

                                        tabla.Cell()
                                            .Element(EstiloCelda)
                                            .Text(reporte.Materia);

                                        tabla.Cell()
                                            .Element(EstiloCelda)
                                            .Text(reporte.Descripcion);
                                    }
                                });

                            pagina.Footer()
                                .AlignCenter()
                                .Text(texto =>
                                {
                                    texto.Span("Página ");
                                    texto.CurrentPageNumber();
                                });
                        });
                    })
                    .GeneratePdf(guardar.FileName);

                    MessageBox.Show(
                        "El PDF se creó correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al crear el PDF:\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private static string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            return texto
                .Replace("|", " ")
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static IContainer EstiloCelda(
            IContainer contenedor)
        {
            return contenedor
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(5);
        }

        private void btnCancelarInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 regresar = new Form2();
            regresar.Show();
        }
    }
}
