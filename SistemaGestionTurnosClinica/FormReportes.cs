using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Seguridad;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaGestionTurnosClinica
{
    public partial class FormReportes : Form
    {
        private List<ReporteMedicoDTO> ultimoReporteMedicos = new List<ReporteMedicoDTO>();
        private string filtroEspecialidadAplicado = "Todas";
        private string filtroMedicoAplicado = "Todos"; // Estos string son para la cabecera del PDF
        private DateOnly filtroDesdeAplicado;
        private DateOnly filtroHastaAplicado;

        public FormReportes()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
            QuestPDF.Settings.License = LicenseType.Community;
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            dtpFechaDesdeMed.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFechaHastaMed.Value = DateTime.Today;

            CargarCombobox();
            RefrescarGrillaRepMedico(new List<ReporteMedicoDTO>());
            //RefrescarGrillaRepDiario(new List<ReporteDiarioDTO>());
        }

        public void CargarCombobox()
        {
            cmbEspecialidadMed.DataSource = null;
            cmbEspecialidadMed.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidades();
            cmbEspecialidadMed.DisplayMember = "Nombre";
            cmbEspecialidadMed.ValueMember = "EspecialidadId";
            cmbEspecialidadMed.SelectedIndex = -1;

            var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosConUsuario();

            cmbMedicoMed.DataSource = null;
            cmbMedicoMed.DataSource = listaMedicos.Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario.NombreCompleto
            }).ToList();
            cmbMedicoMed.DisplayMember = "NombreCompleto";
            cmbMedicoMed.ValueMember = "MedicoId";
            cmbMedicoMed.SelectedIndex = -1;
        }

        public void RefrescarGrillaRepMedico(List<ReporteMedicoDTO> resultados)
        {
            dgvReporteMedicos.AutoGenerateColumns = false;
            dgvReporteMedicos.Columns.Clear();

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreMedico",
                HeaderText = "Médico"
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalTurnos",
                HeaderText = "Total"
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Atendidos",
                HeaderText = "Atendidos"
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ausentes",
                HeaderText = "Ausentes"
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cancelados",
                HeaderText = "Cancelados"
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PendientesOConfirmados",
                HeaderText = "Pend./Conf."
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeEfectividad",
                HeaderText = "Efectiv. %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeAusentismo",
                HeaderText = "Ausent. %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeOcupacion",
                HeaderText = "Ocup. Agenda",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteMedicos.DataSource = null;
            dgvReporteMedicos.DataSource = resultados;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                DateOnly desde = DateOnly.FromDateTime(dtpFechaDesdeMed.Value);
                DateOnly hasta = DateOnly.FromDateTime(dtpFechaHastaMed.Value);

                int? idEspecialidad = null;

                if (cmbEspecialidadMed.SelectedIndex >= 0)
                {
                    idEspecialidad = Convert.ToInt32(cmbEspecialidadMed.SelectedValue);
                }

                int? idMedico = null;

                if (cmbMedicoMed.SelectedIndex >= 0)
                {
                    idMedico = Convert.ToInt32(cmbMedicoMed.SelectedValue);
                }

                List<ReporteMedicoDTO> resultados = ControladoraReportes.Instancia.GenerarReportePorMedico(desde, hasta, idEspecialidad, idMedico);

                ultimoReporteMedicos = resultados;
                filtroDesdeAplicado = desde;
                filtroHastaAplicado = hasta;
                filtroEspecialidadAplicado = cmbEspecialidadMed.SelectedIndex >= 0 ? cmbEspecialidadMed.Text : "Todas";
                filtroMedicoAplicado = cmbMedicoMed.SelectedIndex >= 0 ? cmbMedicoMed.Text : "Todos";

                RefrescarGrillaRepMedico(resultados);
                ActualizarKpis(resultados);
                ActualizarGrafico(resultados);

                btnExportarPDFMed.Enabled = resultados.Any();

                if (!resultados.Any())
                {
                    MessageBox.Show("No se encontraron turnos para los filtros seleccionados", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarKpis(List<ReporteMedicoDTO> datos)
        {
            if (!datos.Any())
            {
                lblKpiTotalMedicos.Text = "Total Turnos: 0";
                lblKpiEfectividadMedicos.Text = "Efectividad: 0%";
                lblKpiAusentismoMedicos.Text = "Ausentismo: 0%";
                return;
            }

            int totalGeneral = datos.Sum(d => d.TotalTurnos);
            int atendidosGeneral = datos.Sum(d => d.Atendidos);
            int ausentesGeneral = datos.Sum(d => d.Ausentes);
            int noCancelados = totalGeneral - datos.Sum(d => d.Cancelados);

            double efectividadGlobal = noCancelados > 0 ? Math.Round((double)atendidosGeneral / noCancelados * 100, 1) : 0;
            double ausentismoGlobal = totalGeneral > 0 ? Math.Round((double)ausentesGeneral / totalGeneral * 100, 1) : 0;

            lblKpiTotalMedicos.Text = $"Total Turnos: {totalGeneral}";
            lblKpiEfectividadMedicos.Text = $"Efectividad: {efectividadGlobal:0.0}%";
            lblKpiAusentismoMedicos.Text = $"Ausentismo: {ausentismoGlobal:0.0}%";
        }

        private void ActualizarGrafico(List<ReporteMedicoDTO> datos)
        {
            chartMedicos.Series["Atendidos"].Points.Clear();
            chartMedicos.Series["Ausentes"].Points.Clear();
            chartMedicos.Series["Cancelados"].Points.Clear();
            chartMedicos.Series["Pendientes"].Points.Clear();

            foreach (var item in datos)
            {
                chartMedicos.Series["Atendidos"].Points.AddXY(item.NombreMedico, item.Atendidos);
                chartMedicos.Series["Ausentes"].Points.AddXY(item.NombreMedico, item.Ausentes);
                chartMedicos.Series["Cancelados"].Points.AddXY(item.NombreMedico, item.Cancelados);
                chartMedicos.Series["Pendientes"].Points.AddXY(item.NombreMedico, item.PendientesOConfirmados);
            }
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ultimoReporteMedicos.Any())
                {
                    MessageBox.Show("Recuerde consultar un reporte antes de exportar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                    sfd.FileName = $"Reporte_Medicos_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        GenerarPDFReporteMedicos(sfd.FileName);
                        MessageBox.Show("Reporte exportado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarPDFReporteMedicos(string rutaArchivo)
        {
            byte[] imagenGrafico;
            using (var ms = new MemoryStream())
            {
                chartMedicos.SaveImage(ms, ChartImageFormat.Png);
                imagenGrafico = ms.ToArray();
            }

            string usuarioGenerador = Sesion.Instancia.UsuarioLogueado != null
                ? Sesion.Instancia.UsuarioLogueado.NombreUsuario
                : "Sistema";

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Lato));

                    // CABECERA CON LOS FILTROS UTILIZADOS
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("CLÍNICA DOCTURNO - REPORTE DE RENDIMIENTO POR MÉDICO")
                                .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken3);

                            row.ConstantItem(200).AlignRight().Text($"Emitido: {DateTime.Now:dd/MM/yyyy HH:mm}\nUsuario: {usuarioGenerador}")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        });

                        col.Item().PaddingTop(6).Background(Colors.Grey.Lighten4).Padding(8).Row(row =>
                        {
                            row.RelativeItem().Text(t =>
                            {
                                t.Span("Filtros Aplicados  |  ").SemiBold();
                                t.Span("Período: ").SemiBold();
                                t.Span($"{filtroDesdeAplicado:dd/MM/yyyy} al {filtroHastaAplicado:dd/MM/yyyy}    ");
                                t.Span("Especialidad: ").SemiBold();
                                t.Span($"{filtroEspecialidadAplicado}    ");
                                t.Span("Médico: ").SemiBold();
                                t.Span($"{filtroMedicoAplicado}");
                            });
                        });

                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    // CUERPO: KPIs + Tabla + Gráfico
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Row(row =>
                        {
                            row.Spacing(10);
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiTotalMedicos.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiEfectividadMedicos.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiAusentismoMedicos.Text).SemiBold();
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1.1f);
                                columns.RelativeColumn(1.3f);
                                columns.RelativeColumn(1.3f);
                                columns.RelativeColumn(1.4f);
                            });

                            table.Header(header =>
                            {
                                string[] titulos = { "Médico", "Total", "Atendidos", "Ausentes", "Cancelados", "Pend./Conf.", "% Efectividad", "% Ausentismo", "% Ocup. Agenda" };
                                foreach (var titulo in titulos)
                                {
                                    header.Cell().Background(Colors.Blue.Darken3).Padding(5)
                                        .Text(titulo).FontColor(Colors.White).SemiBold().FontSize(9);
                                }
                            });

                            foreach (var item in ultimoReporteMedicos)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.NombreMedico);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.TotalTurnos.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Atendidos.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Ausentes.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Cancelados.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.PendientesOConfirmados.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeEfectividad:0.0}%");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeAusentismo:0.0}%");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeOcupacion:0.0}%");
                            }
                        });

                        col.Item().PaddingTop(5).AlignCenter().Height(210).Image(imagenGrafico).FitArea();
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Sistema de Gestión de Turnos DocTurno - Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            })
            .GeneratePdf(rutaArchivo);
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidadMed.SelectedItem is Especialidad especialidadSeleccionada)
            {
                int idEspecialidad = especialidadSeleccionada.EspecialidadId;
                var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosPorEspecialidad(idEspecialidad);

                cmbMedicoMed.DataSource = null;
                cmbMedicoMed.DataSource = listaMedicos.Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.Usuario.NombreCompleto
                }).ToList();
                cmbMedicoMed.DisplayMember = "NombreCompleto";
                cmbMedicoMed.ValueMember = "MedicoId";
                cmbMedicoMed.SelectedIndex = -1;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConsultarDia_Click(object sender, EventArgs e)
        {

        }

        private void btnExportarPDFDia_Click(object sender, EventArgs e)
        {

        }
    }
}
