namespace MioGestionaleAccess.Forms.Dialogs;

using System.Data;
using MioGestionaleAccess.Repositories;

public partial class DialogSelezionaCliente : Form
{
    private readonly ClientiRepository clientiRepository = new();
    public int SelectedClienteId { get; private set; } = -1;

    public DialogSelezionaCliente()
    {
        InitializeComponent();
        Load += (s, e) => Form_Load(s, e);
    }

    private void Form_Load(object? sender, EventArgs e)
    {
        Text = "Seleziona Cliente";
        CaricaClienti();
        
        buttonOK.Click += (s, ev) => buttonOK_Click();
        buttonAnnulla.Click += (s, ev) => buttonAnnulla_Click();
    }

    private void CaricaClienti()
    {
        try
        {
            DataTable clienti = clientiRepository.GetAll();
            comboBoxClienti.DataSource = clienti;
            comboBoxClienti.DisplayMember = "Rag_Soc";
            comboBoxClienti.ValueMember = "ID";
            
            if (comboBoxClienti.Items.Count > 0)
                comboBoxClienti.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento dei clienti: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonOK_Click()
    {
        if (comboBoxClienti.SelectedValue is int clienteId)
        {
            SelectedClienteId = clienteId;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        else
        {
            MessageBox.Show("Selezionare un cliente.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void buttonAnnulla_Click()
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
