using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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

namespace FiskalniEPSON
{
    public partial class frmPreview : Form
    {
        public frmPreview()
        {
            InitializeComponent();
        }

        private void frmPreview_Load(object sender, EventArgs e)
        {

        }

        private void frmPreview_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmPreview_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        public void ShowReport(string reportPath, ParameterFields parameters, string path)
        {
            try
            {
                // Kreiranje izvještaja
                ReportDocument cryRpt = new ReportDocument();
                cryRpt.Load(reportPath);

                // Dodajte parametre direktno na ReportDocument
                foreach (ParameterField parameterField in parameters)
                {
                    if (parameterField.CurrentValues.Count > 0)
                    {
                        // Uzimamo prvu vrednost parametra
                        ParameterDiscreteValue parameterValue = (ParameterDiscreteValue)parameterField.CurrentValues[0];
                        cryRpt.SetParameterValue(parameterField.Name, parameterValue.Value);
                    }
                }
                // Povezivanje sa CrystalReportViewer
                crystalReportViewer1.ParameterFieldInfo = parameters;
                crystalReportViewer1.ReportSource = cryRpt;
                crystalReportViewer1.Refresh();

                // Export u PDF
                cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, path);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom učitavanja izveštaja: " + ex.Message);
            }
        }
    }
}
