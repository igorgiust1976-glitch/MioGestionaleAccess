namespace MioGestionaleAccess.Forms.Gestione
{
    public partial class Form_Gestione_Ordini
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
            this.buttonImportaFile = new System.Windows.Forms.Button();
            this.buttonStampa = new System.Windows.Forms.Button();
            this.labelEvento = new System.Windows.Forms.Label();
            this.textBoxEvento = new System.Windows.Forms.TextBox();
            this.labelCliente = new System.Windows.Forms.Label();
            this.textBoxCliente = new System.Windows.Forms.TextBox();
            this.labelDataOrdine = new System.Windows.Forms.Label();
            this.dateTimePickerOrdine = new System.Windows.Forms.DateTimePicker();
            this.labelNote = new System.Windows.Forms.Label();
            this.textBoxNote = new System.Windows.Forms.TextBox();
            this.buttonEliminaRiga = new System.Windows.Forms.Button();
            this.dataGridViewRighe = new System.Windows.Forms.DataGridView();
            this.labelTotale = new System.Windows.Forms.Label();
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
            this.buttonSalva.TabIndex = 6;
            this.buttonSalva.Text = "Salva";
            // 
            // buttonChiudi
            // 
            this.buttonChiudi.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonChiudi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonChiudi.Location = new System.Drawing.Point(118, 12);
            this.buttonChiudi.Name = "buttonChiudi";
            this.buttonChiudi.Size = new System.Drawing.Size(100, 25);
            this.buttonChiudi.TabIndex = 7;
            this.buttonChiudi.Text = "Chiudi";
            // 
            // buttonImportaFile
            // 
            this.buttonImportaFile.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.buttonImportaFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonImportaFile.Location = new System.Drawing.Point(224, 12);
            this.buttonImportaFile.Name = "buttonImportaFile";
            this.buttonImportaFile.Size = new System.Drawing.Size(160, 25);
            this.buttonImportaFile.TabIndex = 8;
            this.buttonImportaFile.Text = "Importa da file...";
            // 
            // buttonStampa
            // 
            this.buttonStampa.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.buttonStampa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStampa.Location = new System.Drawing.Point(394, 12);
            this.buttonStampa.Name = "buttonStampa";
            this.buttonStampa.Size = new System.Drawing.Size(100, 25);
            this.buttonStampa.TabIndex = 9;
            this.buttonStampa.Text = "Stampa";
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
            // labelDataOrdine
            // 
            this.labelDataOrdine.Location = new System.Drawing.Point(440, 87);
            this.labelDataOrdine.Name = "labelDataOrdine";
            this.labelDataOrdine.Size = new System.Drawing.Size(90, 23);
            this.labelDataOrdine.Text = "Data ordine:";
            // 
            // dateTimePickerOrdine
            // 
            this.dateTimePickerOrdine.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerOrdine.Location = new System.Drawing.Point(535, 84);
            this.dateTimePickerOrdine.Name = "dateTimePickerOrdine";
            this.dateTimePickerOrdine.Size = new System.Drawing.Size(130, 23);
            this.dateTimePickerOrdine.TabIndex = 0;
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
            this.textBoxNote.Size = new System.Drawing.Size(793, 23);
            this.textBoxNote.TabIndex = 1;
            // 
            // buttonEliminaRiga
            // 
            this.buttonEliminaRiga.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            // Senza convalida la griglia non lascia la riga vuota prima del clic, evitando di eliminare la precedente
            this.buttonEliminaRiga.CausesValidation = false;
            this.buttonEliminaRiga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonEliminaRiga.Location = new System.Drawing.Point(12, 155);
            this.buttonEliminaRiga.Name = "buttonEliminaRiga";
            this.buttonEliminaRiga.Size = new System.Drawing.Size(120, 25);
            this.buttonEliminaRiga.TabIndex = 3;
            this.buttonEliminaRiga.Text = "Elimina riga";
            // 
            // dataGridViewRighe
            // 
            this.dataGridViewRighe.AllowUserToAddRows = true;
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
            this.dataGridViewRighe.Location = new System.Drawing.Point(12, 188);
            this.dataGridViewRighe.MultiSelect = false;
            this.dataGridViewRighe.Name = "dataGridViewRighe";
            this.dataGridViewRighe.Size = new System.Drawing.Size(876, 372);
            this.dataGridViewRighe.TabIndex = 4;
            // 
            // labelTotale
            // 
            this.labelTotale.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.labelTotale.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTotale.Location = new System.Drawing.Point(588, 566);
            this.labelTotale.Name = "labelTotale";
            this.labelTotale.Size = new System.Drawing.Size(300, 25);
            this.labelTotale.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Form_Gestione_Ordini
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.buttonSalva);
            this.Controls.Add(this.buttonChiudi);
            this.Controls.Add(this.buttonImportaFile);
            this.Controls.Add(this.buttonStampa);
            this.Controls.Add(this.labelEvento);
            this.Controls.Add(this.textBoxEvento);
            this.Controls.Add(this.labelCliente);
            this.Controls.Add(this.textBoxCliente);
            this.Controls.Add(this.labelDataOrdine);
            this.Controls.Add(this.dateTimePickerOrdine);
            this.Controls.Add(this.labelNote);
            this.Controls.Add(this.textBoxNote);
            this.Controls.Add(this.buttonEliminaRiga);
            this.Controls.Add(this.dataGridViewRighe);
            this.Controls.Add(this.labelTotale);
            this.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Resources", "app.ico"));
            this.Name = "Form_Gestione_Ordini";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestione ordine";
            ((System.ComponentModel.ISupportInitialize)this.dataGridViewRighe).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button buttonSalva;
        private System.Windows.Forms.Button buttonChiudi;
        private System.Windows.Forms.Button buttonImportaFile;
        private System.Windows.Forms.Button buttonStampa;
        private System.Windows.Forms.Label labelEvento;
        private System.Windows.Forms.TextBox textBoxEvento;
        private System.Windows.Forms.Label labelCliente;
        private System.Windows.Forms.TextBox textBoxCliente;
        private System.Windows.Forms.Label labelDataOrdine;
        private System.Windows.Forms.DateTimePicker dateTimePickerOrdine;
        private System.Windows.Forms.Label labelNote;
        private System.Windows.Forms.TextBox textBoxNote;
        private System.Windows.Forms.Button buttonEliminaRiga;
        private System.Windows.Forms.DataGridView dataGridViewRighe;
        private System.Windows.Forms.Label labelTotale;
    }
}
