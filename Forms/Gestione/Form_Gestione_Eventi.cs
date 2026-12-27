namespace MioGestionaleAccess.Forms.Gestione;

using System.Data;
using System.Linq;
using MioGestionaleAccess.Forms.Principale;
using MioGestionaleAccess.Forms.Dettagli;
using MioGestionaleAccess.Repositories;
using MioGestionaleAccess.Services;

public partial class Form_Gestione_Eventi : Form
{
    private readonly EventiRepository eventiRepository = new();
    private readonly OrdiniClientiTestaRepository ordiniClientiTestaRepository = new();
    private DataTable? datiEventi;

    public Form_Gestione_Eventi()
    {
        InitializeComponent();
        Load += (s, e) => Form_Load(s, e);
    }

    private void Form_Load(object? sender, EventArgs e)
    {
        Text = "Gestione Eventi";
        
        ConfiguraDataGridView();
        dataGridViewEventi.SelectionChanged += (s, ev) => CaricaOrdiniEvento();
        CaricaEventi();
        CaricaOrdiniEvento();

        // Wire degli eventi
        buttonAggiungi.Click += (s, ev) => buttonAggiungi_Click();
        buttonModifica.Click += (s, ev) => buttonModifica_Click();
        buttonElimina.Click += (s, ev) => buttonElimina_Click();
        buttonChiudi.Click += (s, ev) => buttonChiudi_Click();
        buttonAggiungiOrdine.Click += (s, ev) => buttonAggiungiOrdine_Click();
        buttonModificaOrdine.Click += (s, ev) => buttonModificaOrdine_Click();
        buttonEliminaOrdine.Click += (s, ev) => buttonEliminaOrdine_Click();
        dataGridViewEventi.ColumnHeaderMouseClick += (s, ev) => Form_Principale.EvidenziaDatePassate(dataGridViewEventi);
    }

    private void ConfiguraDataGridView()
    {
        dataGridViewEventi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewEventi.MultiSelect = false;
        dataGridViewEventi.ReadOnly = true;
        dataGridViewEventi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
    }





    /// <summary>
    /// Carica tutti gli eventi dal repository
    /// </summary>
    /// <summary>
    /// Carica tutti gli eventi dal repository
    /// </summary>
    private void CaricaEventi()
    {
        try
        {
            datiEventi = eventiRepository.GetAll();
            dataGridViewEventi.DataSource = datiEventi;

            // Nascondi colonne non necessarie
            if (dataGridViewEventi.Columns.Contains("ID")) 
                dataGridViewEventi.Columns["ID"]!.Visible = false;
            if (dataGridViewEventi.Columns.Contains("ID_Tipologia_noleggi")) 
                dataGridViewEventi.Columns["ID_Tipologia_noleggi"]!.Visible = false;
            if (dataGridViewEventi.Columns.Contains("ID_evento_riga")) 
                dataGridViewEventi.Columns["ID_evento_riga"]!.Visible = false;
            if (dataGridViewEventi.Columns.Contains("ID_Cliente")) 
                dataGridViewEventi.Columns["ID_Cliente"]!.Visible = false;

            // Configura i header
            if (dataGridViewEventi.Columns.Contains("Nome_Evento")) {
                dataGridViewEventi.Columns["Nome_Evento"]!.HeaderText = "Nome Evento";
                dataGridViewEventi.Columns["Nome_Evento"]!.DisplayIndex = 0;}
            if (dataGridViewEventi.Columns.Contains("Data_inizio")) {
                dataGridViewEventi.Columns["Data_inizio"]!.HeaderText = "Data Inizio";
                dataGridViewEventi.Columns["Data_inizio"]!.DisplayIndex = 1;}
            if (dataGridViewEventi.Columns.Contains("Data_fine")) {
                dataGridViewEventi.Columns["Data_fine"]!.HeaderText = "Data Fine";
                dataGridViewEventi.Columns["Data_fine"]!.DisplayIndex = 2;}
            if (dataGridViewEventi.Columns.Contains("Rag_Soc")) {
                dataGridViewEventi.Columns["Rag_Soc"]!.HeaderText = "Cliente";
                dataGridViewEventi.Columns["Rag_Soc"]!.DisplayIndex = 3;}
            if (dataGridViewEventi.Columns.Contains("Tipologia_noleggi.Descrizione")) {
                dataGridViewEventi.Columns["Tipologia_noleggi.Descrizione"]!.HeaderText = "Tipologia Noleggio";
                dataGridViewEventi.Columns["Tipologia_noleggi.Descrizione"]!.DisplayIndex = 4;}
            if (dataGridViewEventi.Columns.Contains("Note")) {
                dataGridViewEventi.Columns["Note"]!.HeaderText = "Note";
                dataGridViewEventi.Columns["Note"]!.DisplayIndex = 5;}

            // Configura format
            if (dataGridViewEventi.Columns.Contains("Data_inizio")) 
                dataGridViewEventi.Columns["Data_inizio"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dataGridViewEventi.Columns.Contains("Data_fine")) 
                dataGridViewEventi.Columns["Data_fine"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            dataGridViewEventi.AutoResizeColumns();
            dataGridViewEventi.AutoResizeRows();
            
            // Colora date passate solo se sono presenti le colonne
            if (dataGridViewEventi.Columns.Contains("Data_inizio") && dataGridViewEventi.Columns.Contains("Data_fine"))
            {
                Form_Principale.EvidenziaDatePassate(dataGridViewEventi);
            }
        }    
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento degli eventi: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonAggiungi_Click()
    {
        using (Form_EventoDettagli formDettagli = new Form_EventoDettagli(null))
        {
            if (formDettagli.ShowDialog(this) == DialogResult.OK)
            {
                CaricaEventi();
            }
        }
    }

    private void buttonModifica_Click()
    {
        if (dataGridViewEventi.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selezionare un evento da modificare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataGridViewRow selectedRow = dataGridViewEventi.SelectedRows[0];
        if (selectedRow.Cells["ID"].Value is int eventoId)
        {
            using (Form_EventoDettagli formDettagli = new Form_EventoDettagli(eventoId))
            {
                if (formDettagli.ShowDialog(this) == DialogResult.OK)
                {
                    CaricaEventi();
                }
            }
        }
    }

    private void buttonElimina_Click()
    {
        if (dataGridViewEventi.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selezionare un evento da eliminare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataGridViewRow selectedRow = dataGridViewEventi.SelectedRows[0];
        if (selectedRow.Cells["ID"].Value is int eventoId)
        {
            string nomeEvento = selectedRow.Cells["Nome_Evento"]?.Value?.ToString() ?? "Sconosciuto";

            DialogResult result = MessageBox.Show(
                $"Sei sicuro di voler eliminare l'evento:\n\n{nomeEvento}?\n\nVerranno eliminati anche gli ordini collegati, le relative righe e i resi.",
                "Conferma eliminazione",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                EliminaEvento(eventoId);
            }
        }
    }

    private void EliminaEvento(int eventoId)
    {
        try
        {
            eventiRepository.Delete(eventoId);
            MessageBox.Show("Evento eliminato con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CaricaEventi();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nell'eliminazione dell'evento: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }



    private void buttonChiudi_Click()
    {
        this.Close();
    }

    private void buttonAggiungiOrdine_Click()
    {
        if (dataGridViewEventi.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selezionare un evento per aggiungere un ordine.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataGridViewRow selectedRow = dataGridViewEventi.SelectedRows[0];
        if (selectedRow.Cells["ID"].Value is int eventoId)
        {
            ApriOrdine(eventoId, null);
        }
    }

    private void buttonModificaOrdine_Click()
    {
        if (EventoSelezionato() is not int eventoId || OrdineSelezionato() is not int idOrdine)
        {
            MessageBox.Show("Selezionare un ordine da modificare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ApriOrdine(eventoId, idOrdine);
    }

    private void buttonEliminaOrdine_Click()
    {
        if (OrdineSelezionato() is not int idOrdine)
        {
            MessageBox.Show("Selezionare un ordine da eliminare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Sei sicuro di voler eliminare l'ordine n. {idOrdine} con tutte le sue righe?",
            "Conferma eliminazione",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
            return;

        try
        {
            ordiniClientiTestaRepository.Delete(idOrdine);
            CaricaOrdiniEvento();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nell'eliminazione dell'ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApriOrdine(int idEvento, int? idOrdine)
    {
        using Form_Gestione_Ordini formOrdine = new(idEvento, idOrdine);
        if (formOrdine.ShowDialog(this) == DialogResult.OK)
        {
            CaricaOrdiniEvento();
        }
    }

    private int? EventoSelezionato() =>
        dataGridViewEventi.SelectedRows.Count > 0 && dataGridViewEventi.SelectedRows[0].Cells["ID"].Value is int id ? id : null;

    private int? OrdineSelezionato() =>
        dataGridViewOrdini.SelectedRows.Count > 0 && dataGridViewOrdini.SelectedRows[0].Cells["ID"].Value is int id ? id : null;

    /// <summary>
    /// Mostra gli ordini dell'evento selezionato
    /// </summary>
    private void CaricaOrdiniEvento()
    {
        try
        {
            if (EventoSelezionato() is not int eventoId)
            {
                dataGridViewOrdini.DataSource = null;
                return;
            }

            dataGridViewOrdini.DataSource = ordiniClientiTestaRepository.GetByIdEvento(eventoId);
            dataGridViewOrdini.Columns["ID"]!.HeaderText = "N. Ordine";
            dataGridViewOrdini.Columns["Data_Ordine"]!.HeaderText = "Data Ordine";
            dataGridViewOrdini.Columns["Data_Ordine"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewOrdini.Columns["Rag_Soc"]!.HeaderText = "Cliente";
            dataGridViewOrdini.Columns["Note_Ordine"]!.HeaderText = "Note";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento degli ordini: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

