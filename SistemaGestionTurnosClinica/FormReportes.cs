using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Personas;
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
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace SistemaGestionTurnosClinica
{
    public partial class FormReportes : Form
    {
        private List<ReporteMedicoDTO> ultimoReporteMedicos = new List<ReporteMedicoDTO>();
        private List<ReporteFranjaHorariaDTO> ultimoReporteFranja = new List<ReporteFranjaHorariaDTO>();
        private List<ReporteAuditoriaDTO> ultimoReporteAuditoria = new List<ReporteAuditoriaDTO>();
        private string filtroEspecialidadFranjaAplicado = "Todas";
        private string filtroEspecialidadAplicado = "Todas";
        private string filtroMedicoAplicado = "Todos";
        private string filtroUsuarioAuditoriaAplicado = "Todos";
        private string filtroTurnoAplicado = "Todos";
        private string filtroTipoMovimientoAuditoriaAplicado = "Todos"; // Estos string son para la cabecera del PDF
        private DateOnly filtroDesdeAplicado;
        private DateOnly filtroHastaAplicado;
        private DateOnly filtroDesdeFranjaAplicado;
        private DateOnly filtroHastaFranjaAplicado;
        private DateOnly filtroDesdeAuditoriaAplicado;
        private DateOnly filtroHastaAuditoriaAplicado;
        private string columnaOrdenadaAuditoria = "";
        private int paginaActualAuditoria = 1;
        private int tamañoPaginaAuditoria = 16;
        private int totalPaginasAuditoria = 0;
        private int? idTurnoFiltrado = null;
        private bool ordenAscendenteAuditoria = true;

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

            dtpFechaDesdeFranja.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFechaHastaFranja.Value = DateTime.Today;
            RefrescarGrillaRepFranja(new List<ReporteFranjaHorariaDTO>());

            dtpFechaDesdeAuditoria.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFechaHastaAuditoria.Value = DateTime.Today;
            RefrescarGrillaRepAuditoria(new List<ReporteAuditoriaDTO>());

            MostrarPaginaAuditoria();
        }

        public void CargarCombobox()
        {
            var listaEspecialidades = ControladoraEspecialidades.Instancia.ListarEspecialidades().Select(e => new { EspecialidadId = e.EspecialidadId, Nombre = e.Nombre }).ToList();
            listaEspecialidades.Insert(0, new { EspecialidadId = 0, Nombre = "Todas" });

            cmbEspecialidadMed.DataSource = null;
            cmbEspecialidadMed.DisplayMember = "Nombre";
            cmbEspecialidadMed.ValueMember = "EspecialidadId";
            cmbEspecialidadMed.DataSource = listaEspecialidades;
            cmbEspecialidadMed.SelectedIndex = 0;

            cmbEspecialidadFranja.DataSource = null;
            cmbEspecialidadFranja.DisplayMember = "Nombre";
            cmbEspecialidadFranja.ValueMember = "EspecialidadId";
            cmbEspecialidadFranja.DataSource = listaEspecialidades.ToList(); //Debo agregarle ToList para que tenga su propio cursor y no sea igual que cmbEspecialidadMed
            cmbEspecialidadFranja.SelectedIndex = 0;

            var listaUsuariosAud = ControladoraUsuarios.Instancia.ListarUsuarios().Select(u => new { UsuarioId = u.UsuarioId, NombreUsuario = u.NombreUsuario }).ToList();
            listaUsuariosAud.Insert(0, new { UsuarioId = -1, NombreUsuario = "SISTEMA" });
            listaUsuariosAud.Insert(0, new { UsuarioId = 0, NombreUsuario = "Todos" });

            cmbUsuario.DataSource = null;
            cmbUsuario.DisplayMember = "NombreUsuario";
            cmbUsuario.ValueMember = "UsuarioId";
            cmbUsuario.DataSource = listaUsuariosAud;
            cmbUsuario.SelectedIndex = 0;

            var listaTiposMovimiento = ControladoraTiposMovimiento.Instancia.ListarTiposMovimiento().Select(t => new { TipoMovimientoId = t.TipoMovimientoId, Nombre = t.Nombre }).ToList();
            listaTiposMovimiento.Insert(0, new { TipoMovimientoId = 0, Nombre = "Todos" });

            cmbTipoMovimiento.DataSource = null;
            cmbTipoMovimiento.DisplayMember = "Nombre";
            cmbTipoMovimiento.ValueMember = "TipoMovimientoId";
            cmbTipoMovimiento.DataSource = listaTiposMovimiento;
            cmbTipoMovimiento.SelectedIndex = 0;
        }

        public void RefrescarGrillaRepMedico(List<ReporteMedicoDTO> resultados)
        {
            dgvReporteMedicos.AutoGenerateColumns = false;
            dgvReporteMedicos.Columns.Clear();

            dgvReporteMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreMedico",
                HeaderText = "Médico",
                MinimumWidth = 180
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
                HeaderText = "Ocup. %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteMedicos.DataSource = null;
            dgvReporteMedicos.DataSource = resultados;
        }

        public void RefrescarGrillaRepFranja(List<ReporteFranjaHorariaDTO> resultados)
        {
            dgvReporteFranja.AutoGenerateColumns = false;
            dgvReporteFranja.Columns.Clear();

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FranjaHoraria",
                HeaderText = "Franja Horaria",
                MinimumWidth = 180
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalTurnos",
                HeaderText = "Total"
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Atendidos",
                HeaderText = "Atendidos"
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ausentes",
                HeaderText = "Ausentes"
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cancelados",
                HeaderText = "Cancelados"
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PendientesOConfirmados",
                HeaderText = "Pend./Conf."
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeDemanda",
                HeaderText = "Demanda %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeEfectividad",
                HeaderText = "Efectiv. %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteFranja.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PorcentajeAusentismo",
                HeaderText = "Ausent. %",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
            });

            dgvReporteFranja.DataSource = null;
            dgvReporteFranja.DataSource = resultados;
        }

        public void RefrescarGrillaRepAuditoria(List<ReporteAuditoriaDTO> resultados)
        {
            dgvReporteAuditoria.AutoGenerateColumns = false;
            dgvReporteAuditoria.Columns.Clear();

            dgvReporteAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaHoraMovimiento",
                HeaderText = "Fecha y Hora",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" },
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReporteAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Modulo",
                HeaderText = "Módulo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReporteAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TipoMovimiento",
                HeaderText = "Movimiento",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReporteAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Usuario",
                HeaderText = "Usuario",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvReporteAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Detalle",
                HeaderText = "Detalle de la Operación",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReporteAuditoria.DataSource = null;
            dgvReporteAuditoria.DataSource = resultados;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                DateOnly desde = DateOnly.FromDateTime(dtpFechaDesdeMed.Value);
                DateOnly hasta = DateOnly.FromDateTime(dtpFechaHastaMed.Value);

                if (desde > hasta)
                {
                    MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? idEspecialidad = null;

                if (cmbEspecialidadMed.SelectedValue is int idEsp && idEsp > 0)
                {
                    idEspecialidad = idEsp;
                }

                int? idMedico = null;

                if (cmbMedicoMed.SelectedValue is int idMed && idMed > 0)
                {
                    idMedico = idMed;
                }

                List<ReporteMedicoDTO> resultados = ControladoraReportes.Instancia.GenerarReportePorMedico(desde, hasta, idEspecialidad, idMedico);

                ultimoReporteMedicos = resultados;
                filtroDesdeAplicado = desde;
                filtroHastaAplicado = hasta;
                filtroEspecialidadAplicado = cmbEspecialidadMed.Text;
                filtroMedicoAplicado = cmbMedicoMed.Text;

                RefrescarGrillaRepMedico(resultados);
                ActualizarKpisMedico(resultados);
                ActualizarGraficoMedico(resultados);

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

        private void ActualizarKpisMedico(List<ReporteMedicoDTO> datos)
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
            double ausentismoGlobal = noCancelados > 0 ? Math.Round((double)ausentesGeneral / noCancelados * 100, 1) : 0;

            lblKpiTotalMedicos.Text = $"Total Turnos: {totalGeneral}";
            lblKpiEfectividadMedicos.Text = $"Efectividad: {efectividadGlobal:0.0}%";
            lblKpiAusentismoMedicos.Text = $"Ausentismo: {ausentismoGlobal:0.0}%";
        }

        private void ActualizarGraficoMedico(List<ReporteMedicoDTO> datos)
        {
            foreach (var serie in chartMedicos.Series)
            {
                serie.Points.Clear();
                serie.IsXValueIndexed = true; // Separa las franjas a lo largo del eje X
            }

            chartMedicos.ChartAreas[0].AxisX.Interval = 1;
            chartMedicos.ChartAreas[0].AxisX.LabelStyle.Angle = 0;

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
            DockStyle dockOriginal = chartMedicos.Dock;
            System.Drawing.Size tamañoOriginal = chartMedicos.Size;
            Point ubicacionOriginal = chartMedicos.Location;

            try
            {
                // Expandimos temporalmente chartMedicos a formato panorámico para el PDF
                chartMedicos.Visible = false;
                chartMedicos.Dock = DockStyle.None;
                chartMedicos.Size = new System.Drawing.Size(1050, 320);

                using (var ms = new MemoryStream())
                {
                    chartMedicos.SaveImage(ms, ChartImageFormat.Png);
                    imagenGrafico = ms.ToArray();
                }
            }
            finally
            {
                // Restauramos su tamaño y posición original en el formulario
                chartMedicos.Size = tamañoOriginal;
                chartMedicos.Location = ubicacionOriginal;
                chartMedicos.Dock = dockOriginal;
                chartMedicos.Visible = true;
            }

            string usuarioGenerador = Sesion.Instancia.UsuarioLogueado != null ? Sesion.Instancia.UsuarioLogueado.NombreUsuario : "Sistema";
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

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
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"{configuracion.NombreClinica.ToUpper()} - REPORTE DE RENDIMIENTO POR MÉDICO")
                                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken3);
                                c.Item().Text($"{configuracion.DireccionClinica}  |  Tel: {configuracion.TelefonoClinica}")
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                            });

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
                                string[] titulos = { "Médico", "Total", "Atendidos", "Ausentes", "Cancelados", "Pend./Conf.", "% Efectividad", "% Ausentismo", "% Ocupación" };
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
                        x.Span($"{configuracion.NombreClinica} - Página ");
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
            if (cmbEspecialidadMed.SelectedValue is int idEspecialidad)
            {
                var listaMedicos = new List<Medico>();

                if (idEspecialidad == 0)
                {
                    listaMedicos = ControladoraMedicos.Instancia.ListarMedicosConUsuario().ToList();
                }
                else
                {
                    listaMedicos = ControladoraMedicos.Instancia.ListarMedicosPorEspecialidad(idEspecialidad).ToList();
                }

                cmbMedicoMed.DataSource = null;
                var medicos = listaMedicos.Select(m => new { MedicoId = m.MedicoId, NombreCompleto = m.Persona?.NombreCompleto }).ToList();
                medicos.Insert(0, new { MedicoId = 0, NombreCompleto = "Todos" });
                cmbMedicoMed.DisplayMember = "NombreCompleto";
                cmbMedicoMed.ValueMember = "MedicoId";
                cmbMedicoMed.DataSource = medicos;
                cmbMedicoMed.SelectedIndex = 0;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConsultarDia_Click(object sender, EventArgs e)
        {
            try
            {
                DateOnly desde = DateOnly.FromDateTime(dtpFechaDesdeFranja.Value);
                DateOnly hasta = DateOnly.FromDateTime(dtpFechaHastaFranja.Value);

                if (desde > hasta)
                {
                    MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? idEspecialidad = null;

                if (cmbEspecialidadFranja.SelectedValue is int idEsp && idEsp > 0)
                {
                    idEspecialidad = idEsp;
                }

                List<ReporteFranjaHorariaDTO> resultados = ControladoraReportes.Instancia.GenerarReportePorFranjaHoraria(desde, hasta, idEspecialidad);

                ultimoReporteFranja = resultados;
                filtroDesdeFranjaAplicado = desde;
                filtroHastaFranjaAplicado = hasta;
                filtroEspecialidadFranjaAplicado = cmbEspecialidadFranja.Text;

                RefrescarGrillaRepFranja(resultados);
                ActualizarKpisFranja(resultados);
                ActualizarGraficoFranja(resultados);

                btnExportarPDFFranja.Enabled = resultados.Any();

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

        private void ActualizarKpisFranja(List<ReporteFranjaHorariaDTO> datos)
        {
            if (!datos.Any())
            {
                lblKpiTotalFranja.Text = "Total Turnos: 0";
                lblKpiEfectividadFranja.Text = "Efectividad: 0,0%";
                lblKpiAusentismoFranja.Text = "Ausentismo: 0,0%";
                return;
            }

            int totalGeneral = datos.Sum(d => d.TotalTurnos);
            int atendidosGeneral = datos.Sum(d => d.Atendidos);
            int ausentesGeneral = datos.Sum(d => d.Ausentes);
            int noCancelados = totalGeneral - datos.Sum(d => d.Cancelados);

            double efectividadGlobal = noCancelados > 0 ? Math.Round((double)atendidosGeneral / noCancelados * 100, 1) : 0;
            double ausentismoGlobal = noCancelados > 0 ? Math.Round((double)ausentesGeneral / noCancelados * 100, 1) : 0;

            lblKpiTotalFranja.Text = $"Total Turnos: {totalGeneral}";
            lblKpiEfectividadFranja.Text = $"Efectividad: {efectividadGlobal:0.0}%";
            lblKpiAusentismoFranja.Text = $"Ausentismo: {ausentismoGlobal:0.0}%";
        }

        private void ActualizarGraficoFranja(List<ReporteFranjaHorariaDTO> datos)
        {
            foreach (var serie in chartFranja.Series)
            {
                serie.Points.Clear();
                serie.IsXValueIndexed = true; // Separa las 6 franjas a lo largo del eje X
            }

            chartFranja.ChartAreas[0].AxisX.Interval = 1;
            chartFranja.ChartAreas[0].AxisX.LabelStyle.Angle = 0;

            foreach (var item in datos)
            {
                chartFranja.Series["Atendidos"].Points.AddXY(item.FranjaHoraria, item.Atendidos);
                chartFranja.Series["Ausentes"].Points.AddXY(item.FranjaHoraria, item.Ausentes);
                chartFranja.Series["Cancelados"].Points.AddXY(item.FranjaHoraria, item.Cancelados);
                chartFranja.Series["Pendientes"].Points.AddXY(item.FranjaHoraria, item.PendientesOConfirmados);
            }
        }

        private void btnExportarPDFDia_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ultimoReporteFranja.Any())
                {
                    MessageBox.Show("Recuerde consultar un reporte antes de exportar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                    sfd.FileName = $"Reporte_FranjaHoraria_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        GenerarPDFReporteFranja(sfd.FileName);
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

        private void GenerarPDFReporteFranja(string rutaArchivo)
        {
            byte[] imagenGrafico;
            DockStyle dockOriginal = chartFranja.Dock;
            System.Drawing.Size tamañoOriginal = chartFranja.Size;
            Point ubicacionOriginal = chartFranja.Location;

            try
            {
                // Expandimos temporalmente el gráfico a formato panorámico para el PDF
                chartFranja.Visible = false;
                chartFranja.Dock = DockStyle.None;
                chartFranja.Size = new System.Drawing.Size(1050, 320);

                using (var ms = new MemoryStream())
                {
                    chartFranja.SaveImage(ms, ChartImageFormat.Png);
                    imagenGrafico = ms.ToArray();
                }
            }
            finally
            {
                // Restauramos su tamaño y posición original en el formulario
                chartFranja.Size = tamañoOriginal;
                chartFranja.Location = ubicacionOriginal;
                chartFranja.Dock = dockOriginal;
                chartFranja.Visible = true;
            }

            string usuarioGenerador = Sesion.Instancia.UsuarioLogueado != null ? Sesion.Instancia.UsuarioLogueado.NombreUsuario : "Sistema";
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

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
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"{configuracion.NombreClinica.ToUpper()} - REPORTE DE DEMANDA Y AUSENTISMO POR FRANJA HORARIA")
                                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken3);
                                c.Item().Text($"{configuracion.DireccionClinica}  |  Tel: {configuracion.TelefonoClinica}")
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                            });

                            row.ConstantItem(200).AlignRight().Text($"Emitido: {DateTime.Now:dd/MM/yyyy HH:mm}\nUsuario: {usuarioGenerador}")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        });

                        col.Item().PaddingTop(6).Background(Colors.Grey.Lighten4).Padding(8).Row(row =>
                        {
                            row.RelativeItem().Text(t =>
                            {
                                t.Span("Filtros Aplicados  |  ").SemiBold();
                                t.Span("Período: ").SemiBold();
                                t.Span($"{filtroDesdeFranjaAplicado:dd/MM/yyyy} al {filtroHastaFranjaAplicado:dd/MM/yyyy}    ");
                                t.Span("Especialidad: ").SemiBold();
                                t.Span($"{filtroEspecialidadFranjaAplicado}");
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
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiTotalFranja.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiEfectividadFranja.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiAusentismoFranja.Text).SemiBold();
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2.4f); // Franja Horaria
                                columns.RelativeColumn(1);    // Total
                                columns.RelativeColumn(1);    // Atendidos
                                columns.RelativeColumn(1);    // Ausentes
                                columns.RelativeColumn(1);    // Cancelados
                                columns.RelativeColumn(1.1f); // Pend./Conf.
                                columns.RelativeColumn(1.2f); // % Demanda
                                columns.RelativeColumn(1.3f); // % Efectividad
                                columns.RelativeColumn(1.3f); // % Ausentismo
                            });

                            table.Header(header =>
                            {
                                string[] titulos = { "Franja Horaria", "Total", "Atendidos", "Ausentes", "Cancelados", "Pend./Conf.", "% Demanda", "% Efectividad", "% Ausentismo" };
                                foreach (var titulo in titulos)
                                {
                                    header.Cell().Background(Colors.Blue.Darken3).Padding(5)
                                        .Text(titulo).FontColor(Colors.White).SemiBold().FontSize(9);
                                }
                            });

                            foreach (var item in ultimoReporteFranja)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.FranjaHoraria);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.TotalTurnos.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Atendidos.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Ausentes.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Cancelados.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.PendientesOConfirmados.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeDemanda:0.0}%");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeEfectividad:0.0}%");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text($"{item.PorcentajeAusentismo:0.0}%");
                            }
                        });

                        col.Item().PaddingTop(5).AlignCenter().Height(210).Image(imagenGrafico).FitArea();
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span($"{configuracion.NombreClinica} - Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            })
            .GeneratePdf(rutaArchivo);
        }

        private void btnConsultarAuditoria_Click(object sender, EventArgs e)
        {
            try
            {
                DateOnly desde = DateOnly.FromDateTime(dtpFechaDesdeAuditoria.Value);
                DateOnly hasta = DateOnly.FromDateTime(dtpFechaHastaAuditoria.Value);

                if (desde > hasta)
                {
                    MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? idUsuario = null;

                if (cmbUsuario.SelectedValue is int idUsu && idUsu != 0)
                {
                    idUsuario = idUsu;
                }

                int? idTipoMovimiento = null;

                if (cmbTipoMovimiento.SelectedValue is int idTipo && idTipo > 0)
                {
                    idTipoMovimiento = idTipo;
                }

                int? idTurno = null;

                if (idTurnoFiltrado != null)
                {
                    idTurno = idTurnoFiltrado;

                    var turno = ControladoraTurnos.Instancia.BuscarTurnoPorId(idTurno.Value);

                    if (turno != null)
                    {
                        filtroTurnoAplicado = $"#{turno.TurnoId} - {turno.Paciente?.Persona?.NombreCompleto} ({turno.Fecha:dd/MM/yyyy} - {turno.Hora:HH:mm})";
                        lblFiltroTurno.Text = $"Mostrando historial completo: {filtroTurnoAplicado}";
                    }
                }
                else
                {
                    filtroTurnoAplicado = "Todos";
                }

                List<ReporteAuditoriaDTO> resultados = ControladoraReportes.Instancia.GenerarReporteAuditoria(desde, hasta, idUsuario, idTipoMovimiento, idTurno);

                ultimoReporteAuditoria = resultados;
                filtroDesdeAuditoriaAplicado = desde;
                filtroHastaAuditoriaAplicado = hasta;
                filtroUsuarioAuditoriaAplicado = cmbUsuario.Text;
                filtroTipoMovimientoAuditoriaAplicado = cmbTipoMovimiento.Text;

                columnaOrdenadaAuditoria = "";
                paginaActualAuditoria = 1;
                RefrescarGrillaRepAuditoria(resultados);
                MostrarPaginaAuditoria();
                ActualizarKpisAuditoria(resultados);

                btnExportarPDFAuditoria.Enabled = resultados.Any();

                if (!resultados.Any())
                {
                    MessageBox.Show("No se encontraron registros de auditoría para los filtros seleccionados", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarKpisAuditoria(List<ReporteAuditoriaDTO> datos)
        {
            if (!datos.Any())
            {
                lblKpiTotalAuditoria.Text = "Total Eventos: 0";
                lblKpiTurnosAuditoria.Text = "Mov. Turnos: 0";
                lblKpiSesionesAuditoria.Text = "Accesos (Login/Logout): 0";
                return;
            }

            int totalEventos = datos.Count;
            int movTurnos = datos.Count(d => d.Modulo == "Turnos");
            int movSesiones = datos.Count(d => d.Modulo == "Sesiones");

            lblKpiTotalAuditoria.Text = $"Total Eventos: {totalEventos}";
            lblKpiTurnosAuditoria.Text = $"Mov. Turnos: {movTurnos}";
            lblKpiSesionesAuditoria.Text = $"Accesos (Login/Logout): {movSesiones}";
        }

        private void btnExportarPDFAuditoria_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ultimoReporteAuditoria.Any())
                {
                    MessageBox.Show("Recuerde consultar un reporte antes de exportar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                    sfd.FileName = $"Reporte_Auditoria_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        GenerarPDFReporteAuditoria(sfd.FileName);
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

        private void GenerarPDFReporteAuditoria(string rutaArchivo)
        {
            string usuarioGenerador = Sesion.Instancia.UsuarioLogueado != null ? Sesion.Instancia.UsuarioLogueado.NombreUsuario : "Sistema";
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9.5f).FontFamily(Fonts.Lato));

                    // CABECERA CON FILTROS APLICADOS
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"{configuracion.NombreClinica.ToUpper()} - REPORTE DE AUDITORÍA Y TRAZABILIDAD")
                                    .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken3);
                                c.Item().Text($"{configuracion.DireccionClinica}  |  Tel: {configuracion.TelefonoClinica}")
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                            });

                            row.ConstantItem(200).AlignRight().Text($"Emitido: {DateTime.Now:dd/MM/yyyy HH:mm}\nUsuario: {usuarioGenerador}")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        });

                        string textoPeriodo = filtroTurnoAplicado != "Todos" ? "Histórico completo" : $"{filtroDesdeAuditoriaAplicado:dd/MM/yyyy} al {filtroHastaAuditoriaAplicado:dd/MM/yyyy}";

                        col.Item().PaddingTop(6).Background(Colors.Grey.Lighten4).Padding(8).Row(row =>
                        {
                            row.RelativeItem().Text(t =>
                            {
                                t.Span("Filtros Aplicados  |  ").SemiBold();
                                t.Span("Período: ").SemiBold();
                                t.Span($"{textoPeriodo}    ");
                                t.Span("Usuario: ").SemiBold();
                                t.Span($"{filtroUsuarioAuditoriaAplicado}    ");
                                t.Span("Movimiento: ").SemiBold();
                                t.Span($"{filtroTipoMovimientoAuditoriaAplicado}    ");
                                t.Span("Turno: ").SemiBold();
                                t.Span($"{filtroTurnoAplicado}");
                            });
                        });

                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    // CUERPO: KPIs + Tabla de Auditoría
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Row(row =>
                        {
                            row.Spacing(10);
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiTotalAuditoria.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiTurnosAuditoria.Text).SemiBold();
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(lblKpiSesionesAuditoria.Text).SemiBold();
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1.4f); // Fecha y Hora
                                columns.RelativeColumn(0.9f); // Módulo
                                columns.RelativeColumn(1.2f); // Movimiento
                                columns.RelativeColumn(1.3f); // Usuario
                                columns.RelativeColumn(4.2f); // Detalle
                            });

                            table.Header(header =>
                            {
                                string[] titulos = { "Fecha y Hora", "Módulo", "Movimiento", "Usuario", "Detalle de la Operación" };
                                foreach (var titulo in titulos)
                                {
                                    header.Cell().Background(Colors.Blue.Darken3).Padding(5)
                                        .Text(titulo).FontColor(Colors.White).SemiBold().FontSize(9);
                                }
                            });

                            foreach (var item in ultimoReporteAuditoria)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.FechaHoraMovimiento.ToString("dd/MM/yyyy HH:mm:ss"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Modulo);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.TipoMovimiento).SemiBold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Usuario);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Detalle);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span($"{configuracion.NombreClinica} - Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            })
            .GeneratePdf(rutaArchivo);
        }

        private void dgvReporteAuditoria_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvReporteAuditoria.Rows[e.RowIndex].DataBoundItem is ReporteAuditoriaDTO item)
            {
                string mov = item.TipoMovimiento.ToUpper();

                if (mov.Contains("ALTA"))
                {
                    dgvReporteAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
                }
                else if (mov.Contains("MODIFICACION"))
                {
                    dgvReporteAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
                }
                else if (mov.Contains("BAJA"))
                {
                    dgvReporteAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 235, 238);
                }
                else
                {
                    dgvReporteAuditoria.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.White;
                }
            }
        }

        private void dgvReporteAuditoria_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvReporteAuditoria.DataSource is not List<ReporteAuditoriaDTO> lista || !lista.Any())
            {
                return;
            }

            string nombreColumna = dgvReporteAuditoria.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(nombreColumna))
            {
                return;
            }

            if (columnaOrdenadaAuditoria == nombreColumna)
            {
                ordenAscendenteAuditoria = !ordenAscendenteAuditoria;
            }
            else
            {
                columnaOrdenadaAuditoria = nombreColumna;
                ordenAscendenteAuditoria = true;
            }

            var propiedad = typeof(ReporteAuditoriaDTO).GetProperty(nombreColumna);
            if (propiedad == null)
            {
                return;
            }

            if (ordenAscendenteAuditoria)
            {
                ultimoReporteAuditoria = ultimoReporteAuditoria.OrderBy(x => propiedad.GetValue(x)).ToList();
            }
            else
            {
                ultimoReporteAuditoria = ultimoReporteAuditoria.OrderByDescending(x => propiedad.GetValue(x)).ToList();
            }

            paginaActualAuditoria = 1;
            MostrarPaginaAuditoria();

            // Muestra solo la flecha de la columna activa
            foreach (DataGridViewColumn col in dgvReporteAuditoria.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            if (ordenAscendenteAuditoria)
            {
                dgvReporteAuditoria.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
            }
            else
            {
                dgvReporteAuditoria.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = SortOrder.Descending;
            }
        }

        private void MostrarPaginaAuditoria()
        {
            if (ultimoReporteAuditoria == null || !ultimoReporteAuditoria.Any())
            {
                dgvReporteAuditoria.DataSource = null;
                lblPaginacionAuditoria.Text = "Página 0 de 0";
                btnAnteriorAuditoria.Enabled = false;
                btnSiguienteAuditoria.Enabled = false;
                return;
            }

            totalPaginasAuditoria = (int)Math.Ceiling((double)ultimoReporteAuditoria.Count / tamañoPaginaAuditoria);

            if (paginaActualAuditoria < 1)
            {
                paginaActualAuditoria = 1;
            }
            if (paginaActualAuditoria > totalPaginasAuditoria)
            {
                paginaActualAuditoria = totalPaginasAuditoria;
            }

            var registrosPagina = ultimoReporteAuditoria
                .Skip((paginaActualAuditoria - 1) * tamañoPaginaAuditoria)
                .Take(tamañoPaginaAuditoria)
                .ToList();

            dgvReporteAuditoria.DataSource = null;
            dgvReporteAuditoria.DataSource = registrosPagina;

            lblPaginacionAuditoria.Text = $"Página {paginaActualAuditoria} / {totalPaginasAuditoria}";
            btnAnteriorAuditoria.Enabled = paginaActualAuditoria > 1;
            btnSiguienteAuditoria.Enabled = paginaActualAuditoria < totalPaginasAuditoria;
        }

        private void btnSiguienteAuditoria_Click(object sender, EventArgs e)
        {
            if (paginaActualAuditoria < totalPaginasAuditoria)
            {
                paginaActualAuditoria++;
                MostrarPaginaAuditoria();
            }
        }

        private void btnAnteriorAuditoria_Click(object sender, EventArgs e)
        {
            if (paginaActualAuditoria > 1)
            {
                paginaActualAuditoria--;
                MostrarPaginaAuditoria();
            }
        }

        private void dgvReporteAuditoria_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvReporteAuditoria.Rows[e.RowIndex].DataBoundItem is ReporteAuditoriaDTO item && item.Modulo == "Turnos")
            {
                var match = System.Text.RegularExpressions.Regex.Match(item.Detalle, @"Turno #(\d+)");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int idTurno))
                {
                    if (idTurnoFiltrado == idTurno) return;

                    idTurnoFiltrado = idTurno;
                    lblFiltroTurno.Text = $"Mostrando historial completo: Turno #{idTurno}";
                    btnLimpiarFiltroTurno.Visible = true;

                    btnConsultarAuditoria.PerformClick();
                }
            }
        }

        private void btnLimpiarFiltroTurno_Click(object sender, EventArgs e)
        {
            idTurnoFiltrado = null;
            lblFiltroTurno.Text = "Turno: (Doble click en una fila para ver la trazabilidad de un turno)";
            btnLimpiarFiltroTurno.Visible = false;

            btnConsultarAuditoria.PerformClick();
        }
    }
}
