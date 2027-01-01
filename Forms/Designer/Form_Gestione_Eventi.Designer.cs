namespace MioGestionaleAccess.Forms.Gestione
{
    partial class Form_Gestione_Eventi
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form_Gestione_Eventi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 900);
            this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Resources", "app.ico"));
            this.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Name = "Form_Gestione_Eventi";
            
            // 
            // buttonAggiungi
            // 
            this.buttonAggiungi = new System.Windows.Forms.Button();
            this.buttonAggiungi.Location = new System.Drawing.Point(12, 12);
            this.buttonAggiungi.Name = "buttonAggiungi";
            this.buttonAggiungi.Size = new System.Drawing.Size(100, 25);
            this.buttonAggiungi.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonAggiungi.TabIndex = 0;
            this.buttonAggiungi.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonAggiungi.BackColor = System.Drawing.Color.FromArgb(51, 151, 51);
            this.buttonAggiungi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAggiungi.Text = "Aggiungi";
            this.Controls.Add(this.buttonAggiungi);
            
            // 
            // buttonModifica
            // 
            this.buttonModifica = new System.Windows.Forms.Button();
            this.buttonModifica.Location = new System.Drawing.Point(118, 12);
            this.buttonModifica.Name = "buttonModifica";
            this.buttonModifica.Size = new System.Drawing.Size(100, 25);
            this.buttonModifica.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonModifica.TabIndex = 1;
            this.buttonModifica.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonModifica.BackColor = System.Drawing.Color.FromArgb(200, 150, 51);
            this.buttonModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonModifica.Text = "Modifica";
            this.Controls.Add(this.buttonModifica);
            
            // 
            // buttonElimina
            // 
            this.buttonElimina = new System.Windows.Forms.Button();
            this.buttonElimina.Location = new System.Drawing.Point(224, 12);
            this.buttonElimina.Name = "buttonElimina";
            this.buttonElimina.Size = new System.Drawing.Size(100, 25);
            this.buttonElimina.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonElimina.TabIndex = 2;
            this.buttonElimina.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonElimina.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonElimina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonElimina.Text = "Elimina";
            this.Controls.Add(this.buttonElimina);
            
            // 
            // buttonChiudi
            // 
            this.buttonChiudi = new System.Windows.Forms.Button();
            this.buttonChiudi.Location = new System.Drawing.Point(330, 12);
            this.buttonChiudi.Name = "buttonChiudi";
            this.buttonChiudi.Size = new System.Drawing.Size(100, 25);
            this.buttonChiudi.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonChiudi.TabIndex = 3;
            this.buttonChiudi.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonChiudi.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonChiudi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonChiudi.Text = "Chiudi";
            this.Controls.Add(this.buttonChiudi);
            
            // 
            // dataGridViewEventi
            // 
            this.dataGridViewEventi = new System.Windows.Forms.DataGridView();
            this.dataGridViewEventi.Location = new System.Drawing.Point(10, 50);
            this.dataGridViewEventi.Name = "dataGridViewEventi";
            this.dataGridViewEventi.Size = new System.Drawing.Size(980, 270);
            this.dataGridViewEventi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewEventi.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewEventi.TabIndex = 4;
            this.dataGridViewEventi.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dataGridViewEventi.BackgroundColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewEventi.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewEventi.GridColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.dataGridViewEventi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.dataGridViewEventi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewEventi.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewEventi.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Controls.Add(this.dataGridViewEventi);
            
            // 
            // buttonAggiungiOrdine
            // 
            this.buttonAggiungiOrdine = new System.Windows.Forms.Button();
            this.buttonAggiungiOrdine.Location = new System.Drawing.Point(10, 330);
            this.buttonAggiungiOrdine.Name = "buttonAggiungiOrdine";
            this.buttonAggiungiOrdine.Size = new System.Drawing.Size(150, 25);
            this.buttonAggiungiOrdine.Text = "Aggiungi Ordine";
            this.buttonAggiungiOrdine.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonAggiungiOrdine.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonAggiungiOrdine.BackColor = System.Drawing.Color.FromArgb(51, 151, 51);
            this.buttonAggiungiOrdine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAggiungiOrdine.TabIndex = 5;
            this.Controls.Add(this.buttonAggiungiOrdine);

            // 
            // buttonModificaOrdine
            // 
            this.buttonModificaOrdine = new System.Windows.Forms.Button();
            this.buttonModificaOrdine.Location = new System.Drawing.Point(170, 330);
            this.buttonModificaOrdine.Name = "buttonModificaOrdine";
            this.buttonModificaOrdine.Size = new System.Drawing.Size(150, 25);
            this.buttonModificaOrdine.Text = "Modifica Ordine";
            this.buttonModificaOrdine.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonModificaOrdine.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonModificaOrdine.BackColor = System.Drawing.Color.FromArgb(200, 150, 51);
            this.buttonModificaOrdine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonModificaOrdine.TabIndex = 6;
            this.Controls.Add(this.buttonModificaOrdine);

            // 
            // buttonEliminaOrdine
            // 
            this.buttonEliminaOrdine = new System.Windows.Forms.Button();
            this.buttonEliminaOrdine.Location = new System.Drawing.Point(330, 330);
            this.buttonEliminaOrdine.Name = "buttonEliminaOrdine";
            this.buttonEliminaOrdine.Size = new System.Drawing.Size(150, 25);
            this.buttonEliminaOrdine.Text = "Elimina Ordine";
            this.buttonEliminaOrdine.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonEliminaOrdine.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonEliminaOrdine.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonEliminaOrdine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonEliminaOrdine.TabIndex = 7;
            this.Controls.Add(this.buttonEliminaOrdine);
            // 
            // labelOrdini
            // 
            this.labelOrdini = new System.Windows.Forms.Label();
            this.labelOrdini.Location = new System.Drawing.Point(10, 368);
            this.labelOrdini.Name = "labelOrdini";
            this.labelOrdini.Size = new System.Drawing.Size(300, 20);
            this.labelOrdini.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelOrdini.Text = "Ordini dell'evento selezionato";

            // 
            // dataGridViewOrdini
            // 
            this.dataGridViewOrdini = new System.Windows.Forms.DataGridView();
            this.dataGridViewOrdini.Location = new System.Drawing.Point(10, 392);
            this.dataGridViewOrdini.Name = "dataGridViewOrdini";
            this.dataGridViewOrdini.Size = new System.Drawing.Size(980, 160);
            this.dataGridViewOrdini.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewOrdini.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrdini.MultiSelect = false;
            this.dataGridViewOrdini.ReadOnly = true;
            this.dataGridViewOrdini.AllowUserToAddRows = false;
            this.dataGridViewOrdini.TabIndex = 8;
            this.dataGridViewOrdini.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dataGridViewOrdini.BackgroundColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewOrdini.GridColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.dataGridViewOrdini.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.dataGridViewOrdini.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewOrdini.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewOrdini.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            
            // 
            // buttonCreaDDT
            // 
            this.buttonCreaDDT = new System.Windows.Forms.Button();
            this.buttonCreaDDT.Location = new System.Drawing.Point(10, 562);
            this.buttonCreaDDT.Name = "buttonCreaDDT";
            this.buttonCreaDDT.Size = new System.Drawing.Size(150, 25);
            this.buttonCreaDDT.Text = "Crea DDT";
            this.buttonCreaDDT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonCreaDDT.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonCreaDDT.BackColor = System.Drawing.Color.FromArgb(51, 151, 51);
            this.buttonCreaDDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCreaDDT.TabIndex = 9;
            this.Controls.Add(this.buttonCreaDDT);

            // 
            // buttonEliminaDDT
            // 
            this.buttonEliminaDDT = new System.Windows.Forms.Button();
            this.buttonEliminaDDT.Location = new System.Drawing.Point(170, 562);
            this.buttonEliminaDDT.Name = "buttonEliminaDDT";
            this.buttonEliminaDDT.Size = new System.Drawing.Size(150, 25);
            this.buttonEliminaDDT.Text = "Elimina DDT";
            this.buttonEliminaDDT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonEliminaDDT.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonEliminaDDT.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonEliminaDDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonEliminaDDT.TabIndex = 10;
            this.Controls.Add(this.buttonEliminaDDT);

            // 
            // buttonStampaDDT
            // 
            this.buttonStampaDDT = new System.Windows.Forms.Button();
            this.buttonStampaDDT.Location = new System.Drawing.Point(330, 562);
            this.buttonStampaDDT.Name = "buttonStampaDDT";
            this.buttonStampaDDT.Size = new System.Drawing.Size(150, 25);
            this.buttonStampaDDT.Text = "Stampa DDT";
            this.buttonStampaDDT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonStampaDDT.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonStampaDDT.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.buttonStampaDDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStampaDDT.TabIndex = 11;
            this.Controls.Add(this.buttonStampaDDT);

            // 
            // labelDDT
            // 
            this.labelDDT = new System.Windows.Forms.Label();
            this.labelDDT.Location = new System.Drawing.Point(10, 600);
            this.labelDDT.Name = "labelDDT";
            this.labelDDT.Size = new System.Drawing.Size(300, 20);
            this.labelDDT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelDDT.Text = "DDT dell'ordine selezionato";

            // 
            // dataGridViewDDT
            // 
            this.dataGridViewDDT = new System.Windows.Forms.DataGridView();
            this.dataGridViewDDT.Location = new System.Drawing.Point(10, 624);
            this.dataGridViewDDT.Name = "dataGridViewDDT";
            this.dataGridViewDDT.Size = new System.Drawing.Size(980, 260);
            this.dataGridViewDDT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewDDT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDDT.MultiSelect = false;
            this.dataGridViewDDT.ReadOnly = true;
            this.dataGridViewDDT.AllowUserToAddRows = false;
            this.dataGridViewDDT.TabIndex = 12;
            this.dataGridViewDDT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dataGridViewDDT.BackgroundColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewDDT.GridColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.dataGridViewDDT.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.dataGridViewDDT.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.dataGridViewDDT.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.dataGridViewDDT.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);

            // 
            // Form controls collection
            // 
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.buttonAggiungi,
                this.buttonModifica,
                this.buttonElimina,
                this.buttonChiudi,
                this.dataGridViewEventi,
                this.buttonAggiungiOrdine,
                this.buttonModificaOrdine,
                this.buttonEliminaOrdine,
                this.labelOrdini,
                this.dataGridViewOrdini,
                this.labelDDT,
                this.dataGridViewDDT
            });
            this.ResumeLayout(false);
        }

        #endregion

        // Control declarations
        private System.Windows.Forms.Button buttonAggiungi;
        private System.Windows.Forms.Button buttonModifica;
        private System.Windows.Forms.Button buttonElimina;
        private System.Windows.Forms.Button buttonChiudi;
        private System.Windows.Forms.DataGridView dataGridViewEventi;
        private System.Windows.Forms.Button buttonAggiungiOrdine;
        private System.Windows.Forms.Button buttonModificaOrdine;
        private System.Windows.Forms.Button buttonEliminaOrdine;
        private System.Windows.Forms.Label labelOrdini;
        private System.Windows.Forms.DataGridView dataGridViewOrdini;
        private System.Windows.Forms.Button buttonCreaDDT;
        private System.Windows.Forms.Button buttonEliminaDDT;
        private System.Windows.Forms.Button buttonStampaDDT;
        private System.Windows.Forms.Label labelDDT;
        private System.Windows.Forms.DataGridView dataGridViewDDT;
    }
}




