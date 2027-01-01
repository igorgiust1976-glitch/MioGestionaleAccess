namespace MioGestionaleAccess.Forms.Gestione
{
    public partial class Form_Gestione_DDT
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
            this.buttonSalva = new System.Windows.Forms.Button();
            this.buttonChiudi = new System.Windows.Forms.Button();
            this.labelEvento = new System.Windows.Forms.Label();
            this.textBoxEvento = new System.Windows.Forms.TextBox();
            this.labelCliente = new System.Windows.Forms.Label();
            this.textBoxCliente = new System.Windows.Forms.TextBox();
            this.labelOrdine = new System.Windows.Forms.Label();
            this.textBoxOrdine = new System.Windows.Forms.TextBox();
            this.labelDataDdt = new System.Windows.Forms.Label();
            this.dateTimePickerDdt = new System.Windows.Forms.DateTimePicker();
            this.labelNote = new System.Windows.Forms.Label();
            this.textBoxNote = new System.Windows.Forms.TextBox();
            this.dataGridViewRighe = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)this.dataGridViewRighe).BeginInit();
            this.SuspendLayout();
            //
            // buttonSalva
            //
            this.buttonSalva.BackColor = System.Drawing.Color.FromArgb(51, 151, 51);
            this.buttonSalva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSalva.Location = new System.Drawing.Point(12, 12);
            this.buttonSalva.Name = "buttonSalva";
            this.buttonSalva.Size = new System.Drawing.Size(100, 25);
            this.buttonSalva.TabIndex = 5;
            this.buttonSalva.Text = "Salva";
            //
            // buttonChiudi
            //
            this.buttonChiudi.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonChiudi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonChiudi.Location = new System.Drawing.Point(118, 12);
            this.buttonChiudi.Name = "buttonChiudi";
            this.buttonChiudi.Size = new System.Drawing.Size(100, 25);
            this.buttonChiudi.TabIndex = 6;
            this.buttonChiudi.Text = "Chiudi";
            //
            // labelEvento
            //
            this.labelEvento.Location = new System.Drawing.Point(12, 55);
            this.labelEvento.Name = "labelEvento";
            this.labelEvento.Size = new System.Drawing.Size(80, 23);
            this.labelEvento.Text = "Evento:";
            //
            // textBoxEvento
            //
            this.textBoxEvento.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.textBoxEvento.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.textBoxEvento.Location = new System.Drawing.Point(95, 52);
            this.textBoxEvento.Name = "textBoxEvento";
            this.textBoxEvento.ReadOnly = true;
            this.textBoxEvento.Size = new System.Drawing.Size(320, 23);
            this.textBoxEvento.TabStop = false;
            //
            // labelCliente
            //
            this.labelCliente.Location = new System.Drawing.Point(12, 87);
            this.labelCliente.Name = "labelCliente";
            this.labelCliente.Size = new System.Drawing.Size(80, 23);
            this.labelCliente.Text = "Cliente:";
            //
            // textBoxCliente
            //
            this.textBoxCliente.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.textBoxCliente.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.textBoxCliente.Location = new System.Drawing.Point(95, 84);
            this.textBoxCliente.Name = "textBoxCliente";
            this.textBoxCliente.ReadOnly = true;
            this.textBoxCliente.Size = new System.Drawing.Size(320, 23);
            this.textBoxCliente.TabStop = false;
            //
            // labelOrdine
            //
            this.labelOrdine.Location = new System.Drawing.Point(440, 55);
            this.labelOrdine.Name = "labelOrdine";
            this.labelOrdine.Size = new System.Drawing.Size(90, 23);
            this.labelOrdine.Text = "Ordine:";
            //
            // textBoxOrdine
            //
            this.textBoxOrdine.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.textBoxOrdine.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.textBoxOrdine.Location = new System.Drawing.Point(535, 52);
            this.textBoxOrdine.Name = "textBoxOrdine";
            this.textBoxOrdine.ReadOnly = true;
            this.textBoxOrdine.Size = new System.Drawing.Size(330, 23);
            this.textBoxOrdine.TabStop = false;
            //
            // labelDataDdt
            //
            this.labelDataDdt.Location = new System.Drawing.Point(440, 87);
            this.labelDataDdt.Name = "labelDataDdt";
            this.labelDataDdt.Size = new System.Drawing.Size(90, 23);
            this.labelDataDdt.Text = "Data DDT:";
            //
            // dateTimePickerDdt
            //
            this.dateTimePickerDdt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDdt.Location = new System.Drawing.Point(535, 84);
            this.dateTimePickerDdt.Name = "dateTimePickerDdt";
            this.dateTimePickerDdt.Size = new System.Drawing.Size(130, 23);
            this.dateTimePickerDdt.TabIndex = 0;
            //
            // labelNote
            //
            this.labelNote.Location = new System.Drawing.Point(12, 119);
            this.labelNote.Name = "labelNote";
            this.labelNote.Size = new System.Drawing.Size(80, 23);
            this.labelNote.Text = "Note:";
            //
            // textBoxNote
            //
            this.textBoxNote.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.textBoxNote.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.textBoxNote.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.textBoxNote.Location = new System.Drawing.Point(95, 116);
            this.textBoxNote.MaxLength = 255;
            this.textBoxNote.Name = "textBoxNote";
            this.textBoxNote.Size = new System.Drawing.Size(770, 23);
            this.textBoxNote.TabIndex = 1;
            //
            // dataGridViewRighe
            //
            this.dataGridViewRighe.AllowUserToAddRows = false;
            this.dataGridViewRighe.AllowUserToDeleteRows = false;
            this.dataGridViewRighe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dataGridViewRighe.BackgroundColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewRighe.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.dataGridViewRighe.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewRighe.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewRighe.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewRighe.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataGridViewRighe.EnableHeadersVisualStyles = false;
            this.dataGridViewRighe.GridColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.dataGridViewRighe.Location = new System.Drawing.Point(12, 155);
            this.dataGridViewRighe.MultiSelect = false;
            this.dataGridViewRighe.Name = "dataGridViewRighe";
            this.dataGridViewRighe.Size = new System.Drawing.Size(876, 405);
            this.dataGridViewRighe.TabIndex = 4;
            //
            // Form_Gestione_DDT
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.buttonSalva);
            this.Controls.Add(this.buttonChiudi);
            this.Controls.Add(this.labelEvento);
            this.Controls.Add(this.textBoxEvento);
            this.Controls.Add(this.labelCliente);
            this.Controls.Add(this.textBoxCliente);
            this.Controls.Add(this.labelOrdine);
            this.Controls.Add(this.textBoxOrdine);
            this.Controls.Add(this.labelDataDdt);
            this.Controls.Add(this.dateTimePickerDdt);
            this.Controls.Add(this.labelNote);
            this.Controls.Add(this.textBoxNote);
            this.Controls.Add(this.dataGridViewRighe);
            this.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Resources", "app.ico"));
            this.Name = "Form_Gestione_DDT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuovo DDT";
            ((System.ComponentModel.ISupportInitialize)this.dataGridViewRighe).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button buttonSalva;
        private System.Windows.Forms.Button buttonChiudi;
        private System.Windows.Forms.Label labelEvento;
        private System.Windows.Forms.TextBox textBoxEvento;
        private System.Windows.Forms.Label labelCliente;
        private System.Windows.Forms.TextBox textBoxCliente;
        private System.Windows.Forms.Label labelOrdine;
        private System.Windows.Forms.TextBox textBoxOrdine;
        private System.Windows.Forms.Label labelDataDdt;
        private System.Windows.Forms.DateTimePicker dateTimePickerDdt;
        private System.Windows.Forms.Label labelNote;
        private System.Windows.Forms.TextBox textBoxNote;
        private System.Windows.Forms.DataGridView dataGridViewRighe;
    }
}
