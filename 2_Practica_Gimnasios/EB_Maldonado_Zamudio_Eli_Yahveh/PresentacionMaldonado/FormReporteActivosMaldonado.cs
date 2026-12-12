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
    public partial class FormReporteActivosMaldonado : Form
    {
        private NSedeMaldonado nSedeMaldonado = new NSedeMaldonado();
        private NDistribuidorMaldonado nDistribuidorMaldonado = new NDistribuidorMaldonado();

        public FormReporteActivosMaldonado()
        {
            InitializeComponent();
        }

        private void FormReporteActivosMaldonado_Load(object sender, EventArgs e)
        {
            cbDistribuidor.DisplayMember = "RazonSocial";
            cbDistribuidor.ValueMember = "IdDistribuidor";
            cbDistribuidor.DataSource = nDistribuidorMaldonado.ListarActivos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cbDistribuidor.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un distribuidor");
                return;
            }
            List<SedeActivoMaldonado> lista = nSedeMaldonado.ReporteActivos((int)cbDistribuidor.SelectedValue);
            dgReporte.DataSource = null;
            if (lista.Count == 0)
            {
                MessageBox.Show("No hay sedes para ese distribuidor");
                return;
            }
            dgReporte.DataSource = lista;
        }
    }
}
