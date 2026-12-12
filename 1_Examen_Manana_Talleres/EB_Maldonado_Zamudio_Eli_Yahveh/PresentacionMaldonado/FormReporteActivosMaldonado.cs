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
        private NTallerMaldonado nTallerMaldonado = new NTallerMaldonado();
        private NProveedorMaldonado nProveedorMaldonado = new NProveedorMaldonado();

        public FormReporteActivosMaldonado()
        {
            InitializeComponent();
        }

        private void FormReporteActivosMaldonado_Load(object sender, EventArgs e)
        {
            cbProveedor.DisplayMember = "RazonSocial";
            cbProveedor.ValueMember = "IdProveedor";
            cbProveedor.DataSource = nProveedorMaldonado.ListarActivos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cbProveedor.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un proveedor");
                return;
            }
            List<TallerActivoMaldonado> lista = nTallerMaldonado.ReporteActivos((int)cbProveedor.SelectedValue);
            dgReporte.DataSource = null;
            if (lista.Count == 0)
            {
                MessageBox.Show("No hay talleres para ese proveedor");
                return;
            }
            dgReporte.DataSource = lista;
        }
    }
}
