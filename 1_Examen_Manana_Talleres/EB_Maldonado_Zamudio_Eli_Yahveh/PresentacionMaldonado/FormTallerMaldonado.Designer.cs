namespace PresentacionMaldonado
{
    partial class FormTallerMaldonado
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.tbDireccion = new System.Windows.Forms.TextBox();
            this.lblConcesionario = new System.Windows.Forms.Label();
            this.cbConcesionario = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cbProveedor = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.lblFechaApertura = new System.Windows.Forms.Label();
            this.dtpFechaApertura = new System.Windows.Forms.DateTimePicker();
            this.lblFechaCierre = new System.Windows.Forms.Label();
            this.dtpFechaCierre = new System.Windows.Forms.DateTimePicker();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.dgTalleres = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgTalleres)).BeginInit();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Mantenimiento de Talleres";
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.TabIndex = 0;
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 60);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.TabIndex = 1;
            this.tbNombre.Location = new System.Drawing.Point(150, 57);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(280, 22);
            this.tbNombre.TabIndex = 2;
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(20, 100);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Text = "Dirección:";
            this.lblDireccion.TabIndex = 3;
            this.tbDireccion.Location = new System.Drawing.Point(150, 97);
            this.tbDireccion.Name = "tbDireccion";
            this.tbDireccion.Size = new System.Drawing.Size(280, 22);
            this.tbDireccion.TabIndex = 4;
            this.lblConcesionario.AutoSize = true;
            this.lblConcesionario.Location = new System.Drawing.Point(20, 140);
            this.lblConcesionario.Name = "lblConcesionario";
            this.lblConcesionario.Text = "Concesionario:";
            this.lblConcesionario.TabIndex = 5;
            this.cbConcesionario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbConcesionario.FormattingEnabled = true;
            this.cbConcesionario.Location = new System.Drawing.Point(150, 137);
            this.cbConcesionario.Name = "cbConcesionario";
            this.cbConcesionario.Size = new System.Drawing.Size(280, 24);
            this.cbConcesionario.TabIndex = 6;
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(20, 180);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Text = "Proveedor:";
            this.lblProveedor.TabIndex = 7;
            this.cbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProveedor.FormattingEnabled = true;
            this.cbProveedor.Location = new System.Drawing.Point(150, 177);
            this.cbProveedor.Name = "cbProveedor";
            this.cbProveedor.Size = new System.Drawing.Size(280, 24);
            this.cbProveedor.TabIndex = 8;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(480, 60);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Estado:";
            this.lblEstado.TabIndex = 9;
            this.cbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEstado.FormattingEnabled = true;
            this.cbEstado.Location = new System.Drawing.Point(640, 57);
            this.cbEstado.Name = "cbEstado";
            this.cbEstado.Size = new System.Drawing.Size(180, 24);
            this.cbEstado.Items.AddRange(new object[] {
            "Activo",
            "EnReparacion",
            "Cerrado"});
            this.cbEstado.TabIndex = 10;
            this.lblFechaApertura.AutoSize = true;
            this.lblFechaApertura.Location = new System.Drawing.Point(480, 100);
            this.lblFechaApertura.Name = "lblFechaApertura";
            this.lblFechaApertura.Text = "Fecha de apertura:";
            this.lblFechaApertura.TabIndex = 11;
            this.dtpFechaApertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaApertura.Location = new System.Drawing.Point(640, 97);
            this.dtpFechaApertura.Name = "dtpFechaApertura";
            this.dtpFechaApertura.Size = new System.Drawing.Size(160, 22);
            this.dtpFechaApertura.TabIndex = 12;
            this.lblFechaCierre.AutoSize = true;
            this.lblFechaCierre.Location = new System.Drawing.Point(480, 140);
            this.lblFechaCierre.Name = "lblFechaCierre";
            this.lblFechaCierre.Text = "Fecha de cierre:";
            this.lblFechaCierre.TabIndex = 13;
            this.dtpFechaCierre.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaCierre.Location = new System.Drawing.Point(640, 137);
            this.dtpFechaCierre.Name = "dtpFechaCierre";
            this.dtpFechaCierre.Size = new System.Drawing.Size(160, 22);
            this.dtpFechaCierre.ShowCheckBox = true;
            this.dtpFechaCierre.Checked = false;
            this.dtpFechaCierre.TabIndex = 14;
            this.btnRegistrar.Location = new System.Drawing.Point(20, 225);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(110, 32);
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.TabIndex = 15;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            this.btnModificar.Location = new System.Drawing.Point(145, 225);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(110, 32);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.TabIndex = 16;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnEliminar.Location = new System.Drawing.Point(270, 225);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(110, 32);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.TabIndex = 17;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.btnLimpiar.Location = new System.Drawing.Point(395, 225);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 32);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.TabIndex = 18;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.dgTalleres.AllowUserToAddRows = false;
            this.dgTalleres.AllowUserToDeleteRows = false;
            this.dgTalleres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgTalleres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgTalleres.Location = new System.Drawing.Point(20, 275);
            this.dgTalleres.MultiSelect = false;
            this.dgTalleres.Name = "dgTalleres";
            this.dgTalleres.ReadOnly = true;
            this.dgTalleres.RowHeadersWidth = 51;
            this.dgTalleres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgTalleres.Size = new System.Drawing.Size(960, 320);
            this.dgTalleres.TabIndex = 19;
            this.dgTalleres.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgTalleres_CellClick);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.tbDireccion);
            this.Controls.Add(this.lblConcesionario);
            this.Controls.Add(this.cbConcesionario);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.cbProveedor);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.cbEstado);
            this.Controls.Add(this.lblFechaApertura);
            this.Controls.Add(this.dtpFechaApertura);
            this.Controls.Add(this.lblFechaCierre);
            this.Controls.Add(this.dtpFechaCierre);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.dgTalleres);
            this.Name = "FormTallerMaldonado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Talleres";
            this.Load += new System.EventHandler(this.FormTallerMaldonado_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgTalleres)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox tbDireccion;
        private System.Windows.Forms.Label lblConcesionario;
        private System.Windows.Forms.ComboBox cbConcesionario;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cbProveedor;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.Label lblFechaApertura;
        private System.Windows.Forms.DateTimePicker dtpFechaApertura;
        private System.Windows.Forms.Label lblFechaCierre;
        private System.Windows.Forms.DateTimePicker dtpFechaCierre;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgTalleres;
    }
}
