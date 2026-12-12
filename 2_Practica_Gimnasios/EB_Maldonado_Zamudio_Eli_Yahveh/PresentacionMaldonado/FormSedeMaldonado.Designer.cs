namespace PresentacionMaldonado
{
    partial class FormSedeMaldonado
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
            this.lblFranquicia = new System.Windows.Forms.Label();
            this.cbFranquicia = new System.Windows.Forms.ComboBox();
            this.lblDistribuidor = new System.Windows.Forms.Label();
            this.cbDistribuidor = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.lblFechaInauguracion = new System.Windows.Forms.Label();
            this.dtpFechaInauguracion = new System.Windows.Forms.DateTimePicker();
            this.lblFechaClausura = new System.Windows.Forms.Label();
            this.dtpFechaClausura = new System.Windows.Forms.DateTimePicker();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.dgSedes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgSedes)).BeginInit();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Mantenimiento de Sedes";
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
            this.lblFranquicia.AutoSize = true;
            this.lblFranquicia.Location = new System.Drawing.Point(20, 140);
            this.lblFranquicia.Name = "lblFranquicia";
            this.lblFranquicia.Text = "Franquicia:";
            this.lblFranquicia.TabIndex = 5;
            this.cbFranquicia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFranquicia.FormattingEnabled = true;
            this.cbFranquicia.Location = new System.Drawing.Point(150, 137);
            this.cbFranquicia.Name = "cbFranquicia";
            this.cbFranquicia.Size = new System.Drawing.Size(280, 24);
            this.cbFranquicia.TabIndex = 6;
            this.lblDistribuidor.AutoSize = true;
            this.lblDistribuidor.Location = new System.Drawing.Point(20, 180);
            this.lblDistribuidor.Name = "lblDistribuidor";
            this.lblDistribuidor.Text = "Distribuidor:";
            this.lblDistribuidor.TabIndex = 7;
            this.cbDistribuidor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDistribuidor.FormattingEnabled = true;
            this.cbDistribuidor.Location = new System.Drawing.Point(150, 177);
            this.cbDistribuidor.Name = "cbDistribuidor";
            this.cbDistribuidor.Size = new System.Drawing.Size(280, 24);
            this.cbDistribuidor.TabIndex = 8;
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
            "Operativa",
            "EnRemodelacion",
            "Clausurada"});
            this.cbEstado.TabIndex = 10;
            this.lblFechaInauguracion.AutoSize = true;
            this.lblFechaInauguracion.Location = new System.Drawing.Point(480, 100);
            this.lblFechaInauguracion.Name = "lblFechaInauguracion";
            this.lblFechaInauguracion.Text = "Fecha de inauguración:";
            this.lblFechaInauguracion.TabIndex = 11;
            this.dtpFechaInauguracion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInauguracion.Location = new System.Drawing.Point(640, 97);
            this.dtpFechaInauguracion.Name = "dtpFechaInauguracion";
            this.dtpFechaInauguracion.Size = new System.Drawing.Size(160, 22);
            this.dtpFechaInauguracion.TabIndex = 12;
            this.lblFechaClausura.AutoSize = true;
            this.lblFechaClausura.Location = new System.Drawing.Point(480, 140);
            this.lblFechaClausura.Name = "lblFechaClausura";
            this.lblFechaClausura.Text = "Fecha de clausura:";
            this.lblFechaClausura.TabIndex = 13;
            this.dtpFechaClausura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaClausura.Location = new System.Drawing.Point(640, 137);
            this.dtpFechaClausura.Name = "dtpFechaClausura";
            this.dtpFechaClausura.Size = new System.Drawing.Size(160, 22);
            this.dtpFechaClausura.ShowCheckBox = true;
            this.dtpFechaClausura.Checked = false;
            this.dtpFechaClausura.TabIndex = 14;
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
            this.dgSedes.AllowUserToAddRows = false;
            this.dgSedes.AllowUserToDeleteRows = false;
            this.dgSedes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSedes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSedes.Location = new System.Drawing.Point(20, 275);
            this.dgSedes.MultiSelect = false;
            this.dgSedes.Name = "dgSedes";
            this.dgSedes.ReadOnly = true;
            this.dgSedes.RowHeadersWidth = 51;
            this.dgSedes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgSedes.Size = new System.Drawing.Size(960, 320);
            this.dgSedes.TabIndex = 19;
            this.dgSedes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgSedes_CellClick);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.tbDireccion);
            this.Controls.Add(this.lblFranquicia);
            this.Controls.Add(this.cbFranquicia);
            this.Controls.Add(this.lblDistribuidor);
            this.Controls.Add(this.cbDistribuidor);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.cbEstado);
            this.Controls.Add(this.lblFechaInauguracion);
            this.Controls.Add(this.dtpFechaInauguracion);
            this.Controls.Add(this.lblFechaClausura);
            this.Controls.Add(this.dtpFechaClausura);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.dgSedes);
            this.Name = "FormSedeMaldonado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Sedes";
            this.Load += new System.EventHandler(this.FormSedeMaldonado_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgSedes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox tbDireccion;
        private System.Windows.Forms.Label lblFranquicia;
        private System.Windows.Forms.ComboBox cbFranquicia;
        private System.Windows.Forms.Label lblDistribuidor;
        private System.Windows.Forms.ComboBox cbDistribuidor;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.Label lblFechaInauguracion;
        private System.Windows.Forms.DateTimePicker dtpFechaInauguracion;
        private System.Windows.Forms.Label lblFechaClausura;
        private System.Windows.Forms.DateTimePicker dtpFechaClausura;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgSedes;
    }
}
