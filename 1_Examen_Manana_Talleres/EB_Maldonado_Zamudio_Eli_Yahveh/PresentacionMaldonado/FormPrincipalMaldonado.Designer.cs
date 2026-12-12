namespace PresentacionMaldonado
{
    partial class FormPrincipalMaldonado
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
            this.btnMantenimiento = new System.Windows.Forms.Button();
            this.btnReporteActivos = new System.Windows.Forms.Button();
            this.btnReporteCerrados = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Red de Talleres Mecánicos";
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.TabIndex = 0;
            this.btnMantenimiento.Location = new System.Drawing.Point(30, 70);
            this.btnMantenimiento.Name = "btnMantenimiento";
            this.btnMantenimiento.Size = new System.Drawing.Size(350, 32);
            this.btnMantenimiento.Text = "Mantenimiento de Talleres";
            this.btnMantenimiento.UseVisualStyleBackColor = true;
            this.btnMantenimiento.TabIndex = 1;
            this.btnMantenimiento.Click += new System.EventHandler(this.btnMantenimiento_Click);
            this.btnReporteActivos.Location = new System.Drawing.Point(30, 115);
            this.btnReporteActivos.Name = "btnReporteActivos";
            this.btnReporteActivos.Size = new System.Drawing.Size(350, 32);
            this.btnReporteActivos.Text = "Reporte de talleres activos por proveedor";
            this.btnReporteActivos.UseVisualStyleBackColor = true;
            this.btnReporteActivos.TabIndex = 2;
            this.btnReporteActivos.Click += new System.EventHandler(this.btnReporteActivos_Click);
            this.btnReporteCerrados.Location = new System.Drawing.Point(30, 160);
            this.btnReporteCerrados.Name = "btnReporteCerrados";
            this.btnReporteCerrados.Size = new System.Drawing.Size(350, 32);
            this.btnReporteCerrados.Text = "Reporte de talleres cerrados por fechas";
            this.btnReporteCerrados.UseVisualStyleBackColor = true;
            this.btnReporteCerrados.TabIndex = 3;
            this.btnReporteCerrados.Click += new System.EventHandler(this.btnReporteCerrados_Click);
            this.btnSalir.Location = new System.Drawing.Point(30, 215);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(350, 32);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 300);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnMantenimiento);
            this.Controls.Add(this.btnReporteActivos);
            this.Controls.Add(this.btnReporteCerrados);
            this.Controls.Add(this.btnSalir);
            this.Name = "FormPrincipalMaldonado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Red de Talleres Mecánicos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnMantenimiento;
        private System.Windows.Forms.Button btnReporteActivos;
        private System.Windows.Forms.Button btnReporteCerrados;
        private System.Windows.Forms.Button btnSalir;
    }
}
