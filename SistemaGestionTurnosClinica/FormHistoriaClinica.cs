using Controladora;
using Entidades.Core;
using Modelo;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaGestionTurnosClinica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Vista
{
    public partial class FormHistoriaClinica : Form
    {
        private int _idTurnoSeleccionado;
        private string _nombrePacienteArchivo;
        private Evolucion evolucionSeleccionada;
        private List<Receta> recetasTemporales = new List<Receta>();
        private List<Certificado> certificadosTemporales = new List<Certificado>();
        private Receta recetaSeleccionada;
        private Certificado certificadoSeleccionado;

        public FormHistoriaClinica(int idTurnoSeleccionado)
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);

            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;

            _idTurnoSeleccionado = idTurnoSeleccionado;
        }

        private void FormHistoriaClinica_Load(object sender, EventArgs e)
        {
            var turnoActual = ControladoraTurnos.Instancia.BuscarTurnoPorId(_idTurnoSeleccionado);

            string apellido = turnoActual.Paciente.Persona.Apellido.ToUpper();
            string nombre = turnoActual.Paciente.Persona.Nombre;
            string dni = turnoActual.Paciente.Persona.Dni != 0 ? turnoActual.Paciente.Persona.Dni.ToString() : "Sin DNI";

            lblDatosPaciente.Text = $"PACIENTE: {apellido}, {nombre} | DNI: {dni}";

            string fecha = turnoActual.Fecha.ToString("dd/MM/yyyy");
            string hora = turnoActual.Hora.ToString("HH:mm");
            string especialidad = turnoActual.Especialidad != null ? turnoActual.Especialidad.Nombre : "Sin asignar";

            lblDatosTurno.Text = $"TURNO: {fecha} a las {hora} hs | Especialidad: {especialidad}";

            CargarHistorialPaciente(turnoActual.PacienteId);

            _nombrePacienteArchivo = $"{turnoActual.Paciente.Persona.Apellido}_{turnoActual.Paciente.Persona.Nombre}";
        }

        private void GenerarPDFReceta(Receta receta, string rutaArchivo)
        {
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Tamaño A5 vertical con márgenes limpios
                    page.Size(PageSizes.A5);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.TimesNewRoman));

                    // Cabecera
                    page.Header().AlignCenter().Column(c =>
                    {
                        c.Item().AlignCenter().Text($"{configuracion.NombreClinica.ToUpper()} - RECETARIO MÉDICO")
                            .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken3);
                        c.Item().AlignCenter().Text($"{configuracion.DireccionClinica} | Tel: {configuracion.TelefonoClinica}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    });

                    // Cuerpo
                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                    {
                        col.Spacing(5);

                        // Datos del paciente tomados de tu Label
                        col.Item().Text(lblDatosPaciente.Text).SemiBold();
                        col.Item().Text($"Fecha de Emisión: {receta.FechaEmision:dd/MM/yyyy}");

                        // Línea separadora estética
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Prescripción
                        col.Item().PaddingTop(10).Text("Rp/").Bold().FontSize(13);
                        col.Item().Text(receta.Prescripcion);
                    });

                    // Pie
                    page.Footer().AlignRight().Column(col =>
                    {
                        col.Item().Text(".................................................").AlignRight();
                        col.Item().Text("Firma y Sello del Médico         ").AlignRight();
                        col.Item().PaddingTop(10).Text(x =>
                        {
                            x.Span($"Generado por {configuracion.NombreClinica} el ");
                            x.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").SemiBold();
                        });
                    });
                });
            })
            .GeneratePdf(rutaArchivo); // Genera y guarda el archivo
        }

        private void GenerarPDFCertificado(Certificado certificado, string rutaArchivo)
        {
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Tamaño A4 para certificados
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.TimesNewRoman));

                    page.Header().AlignCenter().Column(c =>
                    {
                        c.Item().AlignCenter().Text($"{configuracion.NombreClinica.ToUpper()} - CERTIFICADO MÉDICO")
                            .SemiBold().FontSize(16).FontColor(Colors.Blue.Darken3);
                        c.Item().AlignCenter().Text($"{configuracion.DireccionClinica} | Tel: {configuracion.TelefonoClinica}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    });

                    string cuerpoCertificado = $"Dejo constancia que el paciente detallado a continuación requiere {certificado.DiasReposo} días de reposo físico/laboral a partir de la fecha de emisión de este documento, debido al siguiente cuadro clínico: {certificado.Diagnostico}.";

                    page.Content().PaddingVertical(1.5f, Unit.Centimetre).Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text(lblDatosPaciente.Text).SemiBold();
                        col.Item().Text($"Fecha de Emisión: {certificado.FechaEmision:dd/MM/yyyy}");

                        col.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        col.Item().PaddingTop(15).Text(cuerpoCertificado).LineHeight(1.5f);

                        col.Item().PaddingTop(10).Text("Detalle Adicional:").SemiBold();
                        col.Item().Text(certificado.Descripcion);
                    });

                    page.Footer().AlignCenter().Column(col =>
                    {
                        col.Item().Text(".................................................").AlignCenter();
                        col.Item().Text("Firma y Sello del Profesional").AlignCenter();
                        col.Item().PaddingTop(10).Text(x =>
                        {
                            x.Span($"Generado por {configuracion.NombreClinica} el ");
                            x.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").SemiBold();
                        });
                    });
                });
            })
            .GeneratePdf(rutaArchivo);
        }

        private void CargarHistorialPaciente(int idPaciente)
        {
            dgvEvoluciones.AutoGenerateColumns = false;
            dgvEvoluciones.Columns.Clear();

            dgvEvoluciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "FechaRegistro"
            });

            dgvEvoluciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Diagnostico",
                HeaderText = "Diagnóstico",
                DataPropertyName = "Diagnostico"
            });

            dgvEvoluciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Sintomas",
                HeaderText = "Síntomas",
                DataPropertyName = "Sintomas"
            });

            dgvEvoluciones.DataSource = null;
            dgvEvoluciones.DataSource = ControladoraEvoluciones.Instancia.ObtenerEvolucionesPorIdPaciente(idPaciente);
            evolucionSeleccionada = null;

            dgvDocumentosHistoricos.AutoGenerateColumns = false;
            dgvDocumentosHistoricos.Columns.Clear();

            dgvDocumentosHistoricos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo"
            });

            dgvDocumentosHistoricos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Detalle",
                HeaderText = "Detalle"
            });
        }

        private void dgvEvoluciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEvoluciones.Rows[e.RowIndex].DataBoundItem is Evolucion evolucion)
            {
                evolucionSeleccionada = evolucion;


                rtbDiagnosticoHistorial.Clear();
                rtbDiagnosticoHistorial.Text = evolucionSeleccionada != null ? evolucionSeleccionada.Diagnostico : string.Empty;

                rtbSintomasHistorial.Clear();
                rtbSintomasHistorial.Text = evolucionSeleccionada != null ? evolucionSeleccionada.Sintomas : string.Empty;

                rtbObservacionesHistorial.Clear();
                rtbObservacionesHistorial.Text = evolucionSeleccionada != null ? evolucionSeleccionada.Observaciones : string.Empty;

                List<object> documentosUnificados = new List<object>();

                if (evolucionSeleccionada != null)
                {
                    if (evolucionSeleccionada.Recetas != null)
                    {
                        documentosUnificados.AddRange(evolucionSeleccionada.Recetas);
                    }

                    if (evolucionSeleccionada.Certificados != null)
                    {
                        documentosUnificados.AddRange(evolucionSeleccionada.Certificados);
                    }
                }

                dgvDocumentosHistoricos.DataSource = null;
                dgvDocumentosHistoricos.DataSource = documentosUnificados;
            }
        }

        private void dgvDocumentosHistoricos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var documento = dgvDocumentosHistoricos.Rows[e.RowIndex].DataBoundItem;
            string nombreColumna = dgvDocumentosHistoricos.Columns[e.ColumnIndex].Name;

            if (documento is Receta receta)
            {
                if (nombreColumna == "Tipo")
                {
                    e.Value = "Receta";
                    e.FormattingApplied = true;
                }
                else if (nombreColumna == "Detalle")
                {
                    e.Value = receta.Prescripcion;
                    e.FormattingApplied = true;
                }
            }
            else if (documento is Certificado certificado)
            {
                if (nombreColumna == "Tipo")
                {
                    e.Value = "Certificado";
                    e.FormattingApplied = true;
                }
                else if (nombreColumna == "Detalle")
                {
                    e.Value = $"Reposo: {certificado.DiasReposo} días. {certificado.Diagnostico}";
                    e.FormattingApplied = true;
                }
            }
        }

        private void btnDescargarDocumento_Click(object sender, EventArgs e)
        {
            if (dgvDocumentosHistoricos.CurrentRow?.DataBoundItem == null)
            {
                MessageBox.Show("Recuerde seleccionar un documento de la lista para exportar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var documento = dgvDocumentosHistoricos.CurrentRow.DataBoundItem;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                sfd.Title = "Exportar documento clínico";

                int numeroDocumento = dgvDocumentosHistoricos.CurrentRow.Index + 1;

                if (documento is Receta)
                {
                    sfd.FileName = $"Receta_{DateTime.Now:yyyyMMdd-HHmm}_{_nombrePacienteArchivo}_{numeroDocumento}.pdf";
                }
                else if (documento is Certificado)
                {
                    sfd.FileName = $"Certificado_{DateTime.Now:yyyyMMdd-HHmm}_{_nombrePacienteArchivo}_{numeroDocumento}.pdf";
                }

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (documento is Receta receta)
                        {
                            GenerarPDFReceta(receta, sfd.FileName);
                        }
                        else if (documento is Certificado certificado)
                        {
                            GenerarPDFCertificado(certificado, sfd.FileName);
                        }

                        MessageBox.Show("Documento exportado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                        {
                            FileName = sfd.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ocurrió un error al generar el PDF: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAgregarReceta_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbPrescripcion.Text))
            {
                MessageBox.Show("Debe escribir la prescripción médica", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Receta nuevaReceta = new Receta();
            nuevaReceta.FechaEmision = dtpFechaReceta.Value.Date;
            nuevaReceta.Prescripcion = rtbPrescripcion.Text.Trim();

            recetasTemporales.Add(nuevaReceta);

            ActualizarGrillaRecetas();
            rtbPrescripcion.Clear();
        }

        private void ActualizarGrillaRecetas()
        {
            dgvRecetas.AutoGenerateColumns = false;
            dgvRecetas.Columns.Clear();

            dgvRecetas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaEmision",
                HeaderText = "Fecha",
                DataPropertyName = "FechaEmision",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvRecetas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Prescripcion",
                HeaderText = "Prescripción",
                DataPropertyName = "Prescripcion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvRecetas.DataSource = null;
            dgvRecetas.DataSource = recetasTemporales;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (recetaSeleccionada != null)
            {
                recetasTemporales.Remove(recetaSeleccionada);
                recetaSeleccionada = null;
                ActualizarGrillaRecetas();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una receta de la lista para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvRecetas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRecetas.Rows[e.RowIndex].DataBoundItem is Receta receta)
            {
                recetaSeleccionada = receta;
            }
        }

        private void btnAgregarCertificado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbCertificado.Text))
            {
                MessageBox.Show("Debe escribir el detalle del certificado", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numDiasReposo.Value <= 0)
            {
                MessageBox.Show("Debe indicar una cantidad de días de reposo válida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string diagnosticoParaCertificado;

            if (chbIncluirDiagnostico.Checked)
            {
                if (string.IsNullOrWhiteSpace(rtbDiagnosticoEvolucion.Text))
                {
                    MessageBox.Show("Seleccionó incluir el diagnóstico pero el campo Diagnóstico está vacío", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                diagnosticoParaCertificado = rtbDiagnosticoEvolucion.Text.Trim();
            }
            else
            {
                diagnosticoParaCertificado = "No especificado";
            }

            Certificado nuevoCertificado = new Certificado();
            nuevoCertificado.DiasReposo = (int)numDiasReposo.Value;
            nuevoCertificado.Diagnostico = diagnosticoParaCertificado;
            nuevoCertificado.Descripcion = rtbCertificado.Text.Trim();
            nuevoCertificado.FechaEmision = DateTime.Now;

            certificadosTemporales.Add(nuevoCertificado);
            ActualizarGrillaCertificados();

            rtbCertificado.Clear();
            numDiasReposo.Value = 1;
            chbIncluirDiagnostico.Checked = false;
        }

        private void ActualizarGrillaCertificados()
        {
            dgvCertificados.AutoGenerateColumns = false;
            dgvCertificados.Columns.Clear();

            dgvCertificados.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiasReposo",
                HeaderText = "Días Reposo",
                DataPropertyName = "DiasReposo"
            });

            dgvCertificados.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Diagnostico",
                HeaderText = "Diagnóstico",
                DataPropertyName = "Diagnostico"
            });

            dgvCertificados.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Detalle",
                DataPropertyName = "Descripcion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCertificados.DataSource = null;
            dgvCertificados.DataSource = certificadosTemporales;
        }

        private void btnEliminarCertificado_Click(object sender, EventArgs e)
        {
            if (certificadoSeleccionado != null)
            {
                certificadosTemporales.Remove(certificadoSeleccionado);
                certificadoSeleccionado = null;
                ActualizarGrillaCertificados();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un certificado de la lista para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvCertificados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCertificados.Rows[e.RowIndex].DataBoundItem is Certificado certificado)
            {
                certificadoSeleccionado = certificado;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rtbSintomasEvolucion.Text) || string.IsNullOrWhiteSpace(rtbDiagnosticoEvolucion.Text))
                {
                    MessageBox.Show("Los campos Síntomas y Diagnóstico son obligatorios", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Evolucion nuevaEvolucion = new Evolucion();
                nuevaEvolucion.TurnoId = _idTurnoSeleccionado;
                nuevaEvolucion.Sintomas = rtbSintomasEvolucion.Text.Trim();
                nuevaEvolucion.Diagnostico = rtbDiagnosticoEvolucion.Text.Trim();
                nuevaEvolucion.Observaciones = rtbObservacionesEvolucion.Text.Trim();
                nuevaEvolucion.FechaRegistro = DateTime.Now;
                nuevaEvolucion.Recetas = recetasTemporales;
                nuevaEvolucion.Certificados = certificadosTemporales;

                ControladoraEvoluciones.Instancia.AgregarEvolucion(nuevaEvolucion);
                ControladoraTurnos.Instancia.MarcarAsistencia(_idTurnoSeleccionado, true);

                MessageBox.Show("Atención clínica registrada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (recetasTemporales.Any() || certificadosTemporales.Any())
                {
                    var respuesta = MessageBox.Show("¿Desea exportar e imprimir los documentos generados ahora?", "Exportar PDFs", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (respuesta == DialogResult.Yes)
                    {
                        ExportarDocumentosLote(nuevaEvolucion);
                    }
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en la base de datos: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarDocumentosLote(Evolucion evolucionGuardada)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Seleccione la carpeta donde desea guardar las recetas y certificados:";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int contadorRecetas = 1;
                        foreach (var receta in evolucionGuardada.Recetas)
                        {
                            string nombreArchivo = $"Receta_{DateTime.Now:yyyyMMdd-HHmm}_{_nombrePacienteArchivo}_{contadorRecetas}.pdf";
                            string rutaCompleta = Path.Combine(fbd.SelectedPath, nombreArchivo);

                            GenerarPDFReceta(receta, rutaCompleta);
                            contadorRecetas++;
                        }

                        int contadorCertificados = 1;
                        foreach (var certificado in evolucionGuardada.Certificados)
                        {
                            string nombreArchivo = $"Certificado_{DateTime.Now:yyyyMMdd-HHmm}_{_nombrePacienteArchivo}_{contadorCertificados}.pdf";
                            string rutaCompleta = Path.Combine(fbd.SelectedPath, nombreArchivo);

                            GenerarPDFCertificado(certificado, rutaCompleta);
                            contadorCertificados++;
                        }

                        MessageBox.Show("Todos los documentos fueron exportados exitosamente", "Exportación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        System.Diagnostics.Process.Start("explorer.exe", fbd.SelectedPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ocurrió un error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bool hayDatosModificados = !string.IsNullOrWhiteSpace(rtbSintomasEvolucion.Text) 
                || !string.IsNullOrWhiteSpace(rtbDiagnosticoEvolucion.Text) || recetasTemporales.Any() || certificadosTemporales.Any();

            if (hayDatosModificados)
            {
                var respuesta = MessageBox.Show(
                    "Hay datos sin guardar. ¿Está seguro que desea cancelar la atención? Se perderán todos los registros y documentos cargados",
                    "Confirmar cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No)
                {
                    return;
                }
            }

            ControladoraTurnos.Instancia.CancelarAtencion(_idTurnoSeleccionado);
            this.Close();
        }
    }
}
