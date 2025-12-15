using CrystalDecisions.CrystalReports.Engine;
using Examen.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            GenerarReporte reporte = new GenerarReporte();
            ReportDocument imprime;
            imprime = reporte.CrearReporte();

            crystalReportViewer1.ReportSource = imprime;
            crystalReportViewer1.RefreshReport();
        
    }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
