using Microsoft.Reporting.WinForms;
using Caja.Core.DTOs; // Importante para reconocer FacturaDto
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

namespace Caja.App.WinForms
{
    public partial class FrmVisorReporte : Form
    {
        public ReportViewer reportViewer1;
        private object _datos; // Cambiamos a 'object' para que sea genérico
        private string _nombreDataSet;
        private string _rutaReporte;

        // Constructor para Facturas (El que ya tenías)
        public FrmVisorReporte(List<FacturaDto> datos)
        {
            InitializeComponent();
            _datos = datos;
            _nombreDataSet = "dsFactura"; // Nombre en el RDLC de facturas
            _rutaReporte = "rptFactura.rdlc";
            InicializarVisor();
        }

        // NUEVO: Constructor para Cotizaciones
        // Esto quita el error de conversión que tienes
        public FrmVisorReporte(List<CotizacionDto> datos)
        {
            InitializeComponent();
            _datos = datos;
            _nombreDataSet = "dsCotizacion"; // Nombre que pongas en el RDLC de cotizaciones
            _rutaReporte = "rptCotizacion.rdlc";
            InicializarVisor();
        }

        private void InicializarVisor()
        {
            reportViewer1 = new ReportViewer();
            reportViewer1.Dock = DockStyle.Fill;
            this.Controls.Add(reportViewer1);
        }

        private void FrmVisorReporte_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportPath = _rutaReporte;

            // Usamos las variables configuradas en el constructor
            var rds = new ReportDataSource(_nombreDataSet, _datos);

            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
    }
}
