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
    public partial class FormSedeMaldonado : Form
    {
        private NSedeMaldonado nSedeMaldonado = new NSedeMaldonado();
        private NFranquiciaMaldonado nFranquiciaMaldonado = new NFranquiciaMaldonado();
        private NDistribuidorMaldonado nDistribuidorMaldonado = new NDistribuidorMaldonado();
        private int idSeleccionado = 0;

        public FormSedeMaldonado()
        {
            InitializeComponent();
        }

        private void FormSedeMaldonado_Load(object sender, EventArgs e)
        {
            CargarCombos();
            Mostrar();
            Limpiar();
        }

        private void CargarCombos()
        {
            cbFranquicia.DisplayMember = "Nombre";
            cbFranquicia.ValueMember = "IdFranquicia";
            cbFranquicia.DataSource = nFranquiciaMaldonado.ListarActivos();

            cbDistribuidor.DisplayMember = "RazonSocial";
            cbDistribuidor.ValueMember = "IdDistribuidor";
            cbDistribuidor.DataSource = nDistribuidorMaldonado.ListarActivos();
        }

        private void Mostrar()
        {
            dgSedes.DataSource = null;
            dgSedes.DataSource = nSedeMaldonado.ListarTodo();
            if (dgSedes.Columns.Count == 0)
            {
                return;
            }
            dgSedes.Columns["IdSede"].HeaderText = "Id Sede";
            dgSedes.Columns["Nombre"].HeaderText = "Nombre de la Sede";
            dgSedes.Columns["FechaInauguracion"].HeaderText = "Fecha Inauguración";
            dgSedes.Columns["FechaClausura"].HeaderText = "Fecha Clausura";
        }

        private Sede LeerFormulario()
        {
            if (tbNombre.Text.Trim() == "" || tbDireccion.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre y la dirección");
                return null;
            }
            if (cbFranquicia.SelectedIndex == -1 || cbDistribuidor.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione franquicia y distribuidor");
                return null;
            }

            Sede sede = new Sede()
            {
                Nombre = tbNombre.Text.Trim(),
                Direccion = tbDireccion.Text.Trim(),
                Estado = cbEstado.Text,
                FechaInauguracion = dtpFechaInauguracion.Value.Date,
                IdFranquicia = (int)cbFranquicia.SelectedValue,
                IdDistribuidor = (int)cbDistribuidor.SelectedValue
            };
            if (dtpFechaClausura.Checked)
            {
                sede.FechaClausura = dtpFechaClausura.Value.Date;
            }
            else
            {
                sede.FechaClausura = null;
            }
            return sede;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (dtpFechaClausura.Checked)
            {
                MessageBox.Show("Al registrar no se coloca fecha de clausura. Quite el check.");
                return;
            }
            Sede sede = LeerFormulario();
            if (sede == null)
            {
                return;
            }
            String mensaje = nSedeMaldonado.Registrar(sede);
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
                MessageBox.Show("Seleccione una sede de la tabla");
                return;
            }
            Sede sede = LeerFormulario();
            if (sede == null)
            {
                return;
            }
            sede.IdSede = idSeleccionado;
            String mensaje = nSedeMaldonado.Modificar(sede);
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
                MessageBox.Show("Seleccione una sede de la tabla");
                return;
            }
            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar la sede " + idSeleccionado + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
            {
                return;
            }
            String mensaje = nSedeMaldonado.Eliminar(idSeleccionado);
            MessageBox.Show(mensaje);
            Mostrar();
            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgSedes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            idSeleccionado = (int)dgSedes.Rows[e.RowIndex].Cells["IdSede"].Value;
            Sede sede = nSedeMaldonado.BuscarPorId(idSeleccionado);
            if (sede == null)
            {
                return;
            }
            tbNombre.Text = sede.Nombre;
            tbDireccion.Text = sede.Direccion;
            cbFranquicia.SelectedValue = sede.IdFranquicia;
            cbDistribuidor.SelectedValue = sede.IdDistribuidor;
            cbEstado.SelectedItem = sede.Estado;
            dtpFechaInauguracion.Value = sede.FechaInauguracion;
            if (sede.FechaClausura != null)
            {
                dtpFechaClausura.Value = sede.FechaClausura.Value;
                dtpFechaClausura.Checked = true;
            }
            else
            {
                dtpFechaClausura.Checked = false;
            }
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            tbNombre.Clear();
            tbDireccion.Clear();
            cbEstado.SelectedIndex = 0;
            if (cbFranquicia.Items.Count > 0)
            {
                cbFranquicia.SelectedIndex = 0;
            }
            if (cbDistribuidor.Items.Count > 0)
            {
                cbDistribuidor.SelectedIndex = 0;
            }
            dtpFechaInauguracion.Value = DateTime.Today;
            dtpFechaClausura.Value = DateTime.Today;
            dtpFechaClausura.Checked = false;
            dgSedes.ClearSelection();
        }
    }
}
