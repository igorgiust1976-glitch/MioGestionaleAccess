namespace MioGestionaleAccess.Forms.Dialogs
{
    public partial class DialogSelezionaCliente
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
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 150);
            this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Resources", "app.ico"));
            this.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            this.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Name = "DialogSelezionaCliente";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            // labelCliente
            this.labelCliente = new System.Windows.Forms.Label();
            this.labelCliente.Location = new System.Drawing.Point(20, 20);
            this.labelCliente.Name = "labelCliente";
            this.labelCliente.Text = "Seleziona Cliente:";
            this.labelCliente.Size = new System.Drawing.Size(150, 25);
            this.labelCliente.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelCliente.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.Controls.Add(this.labelCliente);

            // comboBoxClienti
            this.comboBoxClienti = new System.Windows.Forms.ComboBox();
            this.comboBoxClienti.Location = new System.Drawing.Point(20, 50);
            this.comboBoxClienti.Name = "comboBoxClienti";
            this.comboBoxClienti.Size = new System.Drawing.Size(360, 25);
            this.comboBoxClienti.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.comboBoxClienti.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.comboBoxClienti.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.comboBoxClienti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Controls.Add(this.comboBoxClienti);

            // buttonOK
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonOK.Location = new System.Drawing.Point(210, 110);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(80, 25);
            this.buttonOK.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonOK.TabIndex = 0;
            this.buttonOK.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonOK.BackColor = System.Drawing.Color.FromArgb(51, 151, 51);
            this.buttonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOK.Text = "OK";
            this.Controls.Add(this.buttonOK);

            // buttonAnnulla
            this.buttonAnnulla = new System.Windows.Forms.Button();
            this.buttonAnnulla.Location = new System.Drawing.Point(300, 110);
            this.buttonAnnulla.Name = "buttonAnnulla";
            this.buttonAnnulla.Size = new System.Drawing.Size(80, 25);
            this.buttonAnnulla.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonAnnulla.TabIndex = 1;
            this.buttonAnnulla.ForeColor = System.Drawing.Color.FromArgb(204, 204, 204);
            this.buttonAnnulla.BackColor = System.Drawing.Color.FromArgb(151, 51, 51);
            this.buttonAnnulla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAnnulla.Text = "Annulla";
            this.Controls.Add(this.buttonAnnulla);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label labelCliente;
        private System.Windows.Forms.ComboBox comboBoxClienti;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonAnnulla;
    }
}
