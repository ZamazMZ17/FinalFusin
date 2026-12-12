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
    public partial class FormTallerMaldonado : Form
    {
        private NTallerMaldonado nTallerMaldonado = new NTallerMaldonado();
        private NConcesionarioMaldonado nConcesionarioMaldonado = new NConcesionarioMaldonado();
        private NProveedorMaldonado nProveedorMaldonado = new NProveedorMaldonado();
        private int idSeleccionado = 0;

        public FormTallerMaldonado()
        {
            InitializeComponent();
        }

        private void FormTallerMaldonado_Load(object sender, EventArgs e)
        {
            CargarCombos();
            Mostrar();
            Limpiar();
        }

        private void CargarCombos()
        {
            cbConcesionario.DisplayMember = "Nombre";
            cbConcesionario.ValueMember = "IdConcesionario";
            cbConcesionario.DataSource = nConcesionarioMaldonado.ListarActivos();

            cbProveedor.DisplayMember = "RazonSocial";
            cbProveedor.ValueMember = "IdProveedor";
            cbProveedor.DataSource = nProveedorMaldonado.ListarActivos();
        }

        private void Mostrar()
        {
            dgTalleres.DataSource = null;
            dgTalleres.DataSource = nTallerMaldonado.ListarTodo();
            if (dgTalleres.Columns.Count == 0)
            {
                return;
            }
            dgTalleres.Columns["IdTaller"].HeaderText = "Id Taller";
            dgTalleres.Columns["Nombre"].HeaderText = "Nombre del Taller";
            dgTalleres.Columns["FechaApertura"].HeaderText = "Fecha Apertura";
            dgTalleres.Columns["FechaCierre"].HeaderText = "Fecha Cierre";
        }

        private Taller LeerFormulario()
        {
            if (tbNombre.Text.Trim() == "" || tbDireccion.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre y la dirección");
                return null;
            }
            if (cbConcesionario.SelectedIndex == -1 || cbProveedor.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione concesionario y proveedor");
                return null;
            }

            Taller taller = new Taller()
            {
                Nombre = tbNombre.Text.Trim(),
                Direccion = tbDireccion.Text.Trim(),
                Estado = cbEstado.Text,
                FechaApertura = dtpFechaApertura.Value.Date,
                IdConcesionario = (int)cbConcesionario.SelectedValue,
                IdProveedor = (int)cbProveedor.SelectedValue
            };
            if (dtpFechaCierre.Checked)
            {
                taller.FechaCierre = dtpFechaCierre.Value.Date;
            }
            else
            {
                taller.FechaCierre = null;
            }
            return taller;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (dtpFechaCierre.Checked)
            {
                MessageBox.Show("Al registrar no se coloca fecha de cierre. Quite el check.");
                return;
            }
            Taller taller = LeerFormulario();
            if (taller == null)
            {
                return;
            }
            String mensaje = nTallerMaldonado.Registrar(taller);
            MessageBox.Show(mensaje);
            if (mensaje == "Registrado correctamente")
            {
                Mostrar();
                Limpiar();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un taller de la tabla");
                return;
            }
            Taller taller = LeerFormulario();
            if (taller == null)
            {
                return;
            }
            taller.IdTaller = idSeleccionado;
            String mensaje = nTallerMaldonado.Modificar(taller);
            MessageBox.Show(mensaje);
            if (mensaje == "Modificado correctamente")
            {
                Mostrar();
                Limpiar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un taller de la tabla");
                return;
            }
            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar el taller " + idSeleccionado + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
            {
                return;
            }
            String mensaje = nTallerMaldonado.Eliminar(idSeleccionado);
            MessageBox.Show(mensaje);
            Mostrar();
            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgTalleres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            idSeleccionado = (int)dgTalleres.Rows[e.RowIndex].Cells["IdTaller"].Value;
            Taller taller = nTallerMaldonado.BuscarPorId(idSeleccionado);
            if (taller == null)
            {
                return;
            }
            tbNombre.Text = taller.Nombre;
            tbDireccion.Text = taller.Direccion;
            cbConcesionario.SelectedValue = taller.IdConcesionario;
            cbProveedor.SelectedValue = taller.IdProveedor;
            cbEstado.SelectedItem = taller.Estado;
            dtpFechaApertura.Value = taller.FechaApertura;
            if (taller.FechaCierre != null)
            {
                dtpFechaCierre.Value = taller.FechaCierre.Value;
                dtpFechaCierre.Checked = true;
            }
            else
            {
                dtpFechaCierre.Checked = false;
            }
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            tbNombre.Clear();
            tbDireccion.Clear();
            cbEstado.SelectedIndex = 0;
            if (cbConcesionario.Items.Count > 0)
            {
                cbConcesionario.SelectedIndex = 0;
            }
            if (cbProveedor.Items.Count > 0)
            {
                cbProveedor.SelectedIndex = 0;
            }
            dtpFechaApertura.Value = DateTime.Today;
            dtpFechaCierre.Value = DateTime.Today;
            dtpFechaCierre.Checked = false;
            dgTalleres.ClearSelection();
        }
    }
}
