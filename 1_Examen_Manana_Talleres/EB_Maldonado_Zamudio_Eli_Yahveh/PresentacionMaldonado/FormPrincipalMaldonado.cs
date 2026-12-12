using DatosMaldonado;
using NegocioMaldonado;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentacionMaldonado
{
    public partial class FormPrincipalMaldonado : Form
    {
        public FormPrincipalMaldonado()
        {
            InitializeComponent();
        }

        private void btnMantenimiento_Click(object sender, EventArgs e)
        {
            FormTallerMaldonado form = new FormTallerMaldonado();
            form.ShowDialog();
        }

        private void btnReporteActivos_Click(object sender, EventArgs e)
        {
            FormReporteActivosMaldonado form = new FormReporteActivosMaldonado();
            form.ShowDialog();
        }

        private void btnReporteCerrados_Click(object sender, EventArgs e)
        {
            FormReporteCerradosMaldonado form = new FormReporteCerradosMaldonado();
            form.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
