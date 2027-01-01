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
    private readonly DdtTestataRepository ddtTestataRepository = new();
    private readonly DdtRigheRepository ddtRigheRepository = new();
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
        dataGridViewOrdini.SelectionChanged += (s, ev) => CaricaDDTOrdine();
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
        buttonCreaDDT.Click += (s, ev) => buttonCreaDDT_Click();
        buttonEliminaDDT.Click += (s, ev) => buttonEliminaDDT_Click();
        buttonStampaDDT.Click += (s, ev) => buttonStampaDDT_Click();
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
            dataGridViewOrdini.Columns["Bloccato"]!.HeaderText = "Bloccato";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento degli ordini: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int? DdtSelezionato() =>
        dataGridViewDDT.SelectedRows.Count > 0 && dataGridViewDDT.SelectedRows[0].Cells["ID"].Value is int id ? id : null;

    /// <summary>
    /// Mostra i DDT dell'ordine selezionato
    /// </summary>
    private void CaricaDDTOrdine()
    {
        try
        {
            if (OrdineSelezionato() is not int idOrdine)
            {
                dataGridViewDDT.DataSource = null;
                return;
            }

            dataGridViewDDT.DataSource = ddtTestataRepository.GetByIdOrdine(idOrdine);
            if (dataGridViewDDT.Columns.Contains("ID_Ordine"))
                dataGridViewDDT.Columns["ID_Ordine"]!.Visible = false;
            dataGridViewDDT.Columns["ID"]!.HeaderText = "N. DDT";
            dataGridViewDDT.Columns["Data_DDT"]!.HeaderText = "Data DDT";
            dataGridViewDDT.Columns["Data_DDT"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewDDT.Columns["Note"]!.HeaderText = "Note";
            dataGridViewDDT.Columns["ID_Ordine_Residuo"]!.HeaderText = "Nuovo ordine residuo n.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento dei DDT: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonCreaDDT_Click()
    {
        if (OrdineSelezionato() is not int idOrdine)
        {
            MessageBox.Show("Selezionare un ordine per cui creare il DDT.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (dataGridViewOrdini.SelectedRows[0].Cells["Bloccato"].Value is true)
        {
            MessageBox.Show("Per questo ordine è già stato emesso un DDT: non è possibile crearne un altro.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using Form_Gestione_DDT formDdt = new(idOrdine);
        if (formDdt.ShowDialog(this) == DialogResult.OK)
        {
            // La creazione del DDT blocca l'ordine originale e può generare un nuovo ordine residuo:
            // si ricarica l'intera lista ordini mantenendo selezionato l'ordine di partenza
            CaricaOrdiniEvento();
            foreach (DataGridViewRow riga in dataGridViewOrdini.Rows)
            {
                if (riga.Cells["ID"].Value is int id && id == idOrdine)
                {
                    riga.Selected = true;
                    break;
                }
            }
            CaricaDDTOrdine();
        }
    }

    private void buttonEliminaDDT_Click()
    {
        if (DdtSelezionato() is not int idDdt || OrdineSelezionato() is not int idOrdine)
        {
            MessageBox.Show("Selezionare un DDT da eliminare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Sei sicuro di voler eliminare il DDT n. {idDdt}?\n\nLa quantità evasa dell'ordine verrà ripristinata, l'ordine originale verrà sbloccato e l'eventuale ordine residuo generato verrà eliminato.",
            "Conferma eliminazione",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
            return;

        try
        {
            ddtTestataRepository.Delete(idDdt);
            CaricaOrdiniEvento();
            foreach (DataGridViewRow riga in dataGridViewOrdini.Rows)
            {
                if (riga.Cells["ID"].Value is int id && id == idOrdine)
                {
                    riga.Selected = true;
                    break;
                }
            }
            CaricaDDTOrdine();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nell'eliminazione del DDT: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Stampa il DDT selezionato con anteprima di stampa
    /// </summary>
    private void buttonStampaDDT_Click()
    {
        if (DdtSelezionato() is not int idDdt || OrdineSelezionato() is not int idOrdine)
        {
            MessageBox.Show("Selezionare un DDT da stampare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DataTable testataDdt = ddtTestataRepository.GetById(idDdt);
            DataTable testataOrdine = ordiniClientiTestaRepository.GetById(idOrdine);
            DataTable righeDdt = ddtRigheRepository.GetByIdDdt(idDdt);

            if (testataDdt.Rows.Count == 0 || testataOrdine.Rows.Count == 0)
            {
                MessageBox.Show("DDT o ordine non trovato.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow ddt = testataDdt.Rows[0];
            DataRow ordine = testataOrdine.Rows[0];

            string titolo = $"Documento di Trasporto n. {idDdt}";
            string evento = ordine["Nome_Evento"].ToString() ?? "";
            string cliente = ordine["Rag_Soc"].ToString() ?? "";
            DateTime dataDdt = ddt["Data_DDT"] is DateTime data ? data : DateTime.Today;
            string note = ddt["Note"]?.ToString() ?? "";

            List<(int NumeroRiga, string Articolo, int QuantitaInviata)> righeStampa = [];
            foreach (DataRow riga in righeDdt.Rows)
            {
                righeStampa.Add((
                    Convert.ToInt32(riga["Numero_riga"]),
                    riga["Descrizione"]?.ToString() ?? "",
                    Convert.ToInt32(riga["Quantita_inviata"])));
            }

            if (righeStampa.Count == 0)
            {
                MessageBox.Show("Non ci sono righe da stampare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int indiceRiga = 0;
            System.Drawing.Printing.PrintDocument documento = new();
            documento.BeginPrint += (s, e) => indiceRiga = 0;
            documento.PrintPage += (s, e) => StampaPaginaDdt(e, titolo, evento, cliente, $"Ordine n. {idOrdine}", dataDdt, note, righeStampa, ref indiceRiga);

            using System.Windows.Forms.PrintPreviewDialog anteprima = new()
            {
                Document = documento,
                Width = 800,
                Height = 600
            };
            anteprima.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore durante la stampa del DDT: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void StampaPaginaDdt(
        System.Drawing.Printing.PrintPageEventArgs e,
        string titolo, string evento, string cliente, string ordine, DateTime dataDdt, string note,
        List<(int NumeroRiga, string Articolo, int QuantitaInviata)> righeStampa,
        ref int indiceRiga)
    {
        System.Drawing.Graphics grafica = e.Graphics!;
        System.Drawing.Font fontTitolo = new("Century Gothic", 14, System.Drawing.FontStyle.Bold);
        System.Drawing.Font fontIntestazione = new("Century Gothic", 10, System.Drawing.FontStyle.Bold);
        System.Drawing.Font fontTesto = new("Arial Narrow", 10);
        System.Drawing.Brush pennello = System.Drawing.Brushes.Black;
        System.Drawing.Pen pennaGriglia = System.Drawing.Pens.Black;

        int margineSinistro = 40;
        int y = 40;
        int altezzaRiga = 22;

        grafica.DrawString(titolo, fontTitolo, pennello, margineSinistro, y);
        y += altezzaRiga + 10;
        grafica.DrawString($"Evento: {evento}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        grafica.DrawString($"Cliente: {cliente}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        grafica.DrawString($"Ordine collegato: {ordine}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        grafica.DrawString($"Data DDT: {dataDdt:dd/MM/yyyy}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        if (!string.IsNullOrEmpty(note))
        {
            grafica.DrawString($"Note: {note}", fontTesto, pennello, margineSinistro, y);
            y += altezzaRiga;
        }
        y += 10;

        int larghezzaDisponibile = e.MarginBounds.Right - margineSinistro;
        int largRiga = (int)(larghezzaDisponibile * 0.1);
        int largQuantita = (int)(larghezzaDisponibile * 0.25);
        int largArticolo = larghezzaDisponibile - largRiga - largQuantita;

        int[] larghezzeColonne = [largRiga, largArticolo, largQuantita];
        System.Drawing.StringAlignment[] allineamenti =
        [
            System.Drawing.StringAlignment.Center,
            System.Drawing.StringAlignment.Near,
            System.Drawing.StringAlignment.Far
        ];

        void DisegnaRigaGriglia(int yRiga, string[] valori, System.Drawing.Font font)
        {
            int x = margineSinistro;
            for (int colonna = 0; colonna < valori.Length; colonna++)
            {
                System.Drawing.Rectangle cella = new(x, yRiga, larghezzeColonne[colonna], altezzaRiga);
                grafica.DrawRectangle(pennaGriglia, cella);

                System.Drawing.Rectangle areaTesto = System.Drawing.Rectangle.Inflate(cella, -4, 0);
                System.Drawing.StringFormat formato = new()
                {
                    Alignment = allineamenti[colonna],
                    LineAlignment = System.Drawing.StringAlignment.Center
                };
                grafica.DrawString(valori[colonna], font, pennello, areaTesto, formato);
                x += larghezzeColonne[colonna];
            }
        }

        DisegnaRigaGriglia(y, ["Riga", "Articolo", "Quantità inviata"], fontIntestazione);
        y += altezzaRiga;

        while (indiceRiga < righeStampa.Count)
        {
            var riga = righeStampa[indiceRiga];
            DisegnaRigaGriglia(y,
                [riga.NumeroRiga.ToString(), riga.Articolo, riga.QuantitaInviata.ToString()],
                fontTesto);
            y += altezzaRiga;
            indiceRiga++;

            if (y + altezzaRiga > e.MarginBounds.Bottom && indiceRiga < righeStampa.Count)
            {
                e.HasMorePages = true;
                return;
            }
        }

        e.HasMorePages = false;
    }
}

