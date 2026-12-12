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
    public partial class FormReporteCerradosMaldonado : Form
    {
        private NTallerMaldonado nTallerMaldonado = new NTallerMaldonado();

        public FormReporteCerradosMaldonado()
        {
            InitializeComponent();
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha Desde no puede ser mayor que Hasta");
                return;
            }
            List<TallerCerradoMaldonado> lista = nTallerMaldonado.ReporteCerrados(dtpDesde.Value, dtpHasta.Value);
            dgReporte.DataSource = null;
            lblTotal.Text = "Total de talleres cerrados: 0";
            if (lista.Count == 0)
            {
                MessageBox.Show("No hay talleres cerrados en ese rango");
                return;
            }
            dgReporte.DataSource = lista;
            lblTotal.Text = "Total de talleres cerrados: " + lista.Count;
        }
    }
}
