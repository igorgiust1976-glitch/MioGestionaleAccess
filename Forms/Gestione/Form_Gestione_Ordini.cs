namespace MioGestionaleAccess.Forms.Gestione;

using System.Data;
using MioGestionaleAccess.Repositories;
using MioGestionaleAccess.Services;

/// <summary>
/// Inserimento e modifica di un ordine cliente (testata e righe) di un evento
/// </summary>
public partial class Form_Gestione_Ordini : Form
{
    private readonly OrdiniClientiTestaRepository ordiniClientiTestaRepository = new();
    private readonly OrdiniClientiRigheRepository ordiniClientiRigheRepository = new();
    private readonly EventiRepository eventiRepository = new();
    private readonly ArticoliRepository articoliRepository = new();
    private readonly ClientiRepository clientiRepository = new();

    private readonly int idEvento;
    private readonly int? idOrdine;
    private int idCliente;
    private DataTable articoli = new();
    private DataTable righe = new();
    private bool modificato;
    private bool bloccato;

    /// <param name="idEvento">Evento a cui appartiene l'ordine</param>
    /// <param name="idOrdine">Ordine da modificare, null per un nuovo ordine</param>
    public Form_Gestione_Ordini(int idEvento, int? idOrdine = null)
    {
        this.idEvento = idEvento;
        this.idOrdine = idOrdine;
        InitializeComponent();
        Load += (s, e) => Form_Load();
    }

    private void Form_Load()
    {
        try
        {
            CaricaTestata();
            CaricaRighe();

            // In un nuovo ordine si parte direttamente dalla scelta dell'articolo
            if (!idOrdine.HasValue)
                dataGridViewRighe.CurrentCell = dataGridViewRighe.Rows[0].Cells["ID_articolo"];
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento dell'ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        if (bloccato)
        {
            // L'ordine è bloccato perché è già stato generato un DDT: resta consultabile e stampabile, ma non modificabile
            dateTimePickerOrdine.Enabled = false;
            textBoxNote.ReadOnly = true;
            dataGridViewRighe.ReadOnly = true;
            buttonSalva.Enabled = false;
            buttonEliminaRiga.Enabled = false;
            buttonImportaFile.Enabled = false;
        }

        buttonSalva.Click += (s, ev) => buttonSalva_Click();
        buttonChiudi.Click += (s, ev) => Close();
        buttonEliminaRiga.Click += (s, ev) => buttonEliminaRiga_Click();
        buttonImportaFile.Click += (s, ev) => buttonImportaFile_Click();
        buttonStampa.Click += (s, ev) => buttonStampa_Click();
        FormClosing += Form_Gestione_Ordini_FormClosing;

        dataGridViewRighe.EditingControlShowing += (s, ev) =>
        {
            // Su una cella vuota il menu mostrerebbe il primo articolo senza registrarlo
            if (ev.Control is ComboBox combo && dataGridViewRighe.CurrentCell?.Value is null or DBNull)
                combo.SelectedIndex = -1;
        };
        dataGridViewRighe.CurrentCellDirtyStateChanged += (s, ev) =>
        {
            // La scelta dal menu a tendina va applicata subito, senza aspettare l'uscita dalla cella
            if (dataGridViewRighe.CurrentCell is DataGridViewComboBoxCell && dataGridViewRighe.IsCurrentCellDirty)
                dataGridViewRighe.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        dataGridViewRighe.CellValueChanged += dataGridViewRighe_CellValueChanged;
        dataGridViewRighe.CellFormatting += dataGridViewRighe_CellFormatting;
        dataGridViewRighe.DataError += (s, ev) =>
        {
            MessageBox.Show("Valore non valido: la quantità deve essere un numero intero.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ev.ThrowException = false;
        };

        dateTimePickerOrdine.ValueChanged += (s, ev) => modificato = true;
        textBoxNote.TextChanged += (s, ev) => modificato = true;
        righe.RowChanged += (s, ev) => modificato = true;
        righe.RowDeleted += (s, ev) => modificato = true;
    }

    private void CaricaTestata()
    {
        DataTable dt = idOrdine.HasValue
            ? ordiniClientiTestaRepository.GetById(idOrdine.Value)
            : eventiRepository.GetById(idEvento);

        if (dt.Rows.Count == 0)
            throw new InvalidOperationException("Ordine o evento non trovato.");

        DataRow testata = dt.Rows[0];
        if (testata["ID_Cliente"] is not int cliente)
            throw new InvalidOperationException("Non c'è un cliente associato.");

        idCliente = cliente;
        textBoxEvento.Text = testata["Nome_Evento"].ToString();
        textBoxCliente.Text = testata["Rag_Soc"].ToString();

        if (idOrdine.HasValue)
        {
            bloccato = testata["Bloccato"] is true;
            Text = bloccato ? $"Ordine n. {idOrdine} (bloccato da un DDT, non modificabile)" : $"Modifica Ordine n. {idOrdine}";
            if (testata["Data_Ordine"] is DateTime dataOrdine)
                dateTimePickerOrdine.Value = dataOrdine;
            textBoxNote.Text = testata["Note_Ordine"].ToString();
        }
        else
        {
            Text = "Nuovo Ordine";
            dateTimePickerOrdine.Value = DateTime.Now;
        }
    }

    private void CaricaRighe()
    {
        articoli = articoliRepository.GetPerOrdine();

        // Per un nuovo ordine l'ID 0 non esiste: si ottiene la tabella vuota con le colonne corrette
        righe = ordiniClientiRigheRepository.GetByIdTestaOrdine(idOrdine ?? 0);
        righe.Columns.Add("Totale", typeof(decimal), "ISNULL(Prezzo_unitario, 0) * ISNULL(Qta_ordine, 0)");
        // Numera le righe create dalla riga di inserimento in fondo alla griglia
        righe.TableNewRow += (s, ev) => ev.Row["Numero_riga"] = ProssimoNumeroRiga();

        ConfiguraDataGridView();
        dataGridViewRighe.DataSource = righe;
        AggiornaTotale();
    }

    private void ConfiguraDataGridView()
    {
        dataGridViewRighe.AutoGenerateColumns = false;
        dataGridViewRighe.Columns.Clear();

        var allaDestra = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };

        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Numero_riga",
            DataPropertyName = "Numero_riga",
            HeaderText = "Riga",
            Width = 60,
            ReadOnly = true
        });
        dataGridViewRighe.Columns.Add(new DataGridViewComboBoxColumn
        {
            Name = "ID_articolo",
            DataPropertyName = "ID_articolo",
            HeaderText = "Articolo",
            DataSource = articoli,
            DisplayMember = "Descrizione",
            ValueMember = "ID",
            FlatStyle = FlatStyle.Flat,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Qta_ordine",
            DataPropertyName = "Qta_ordine",
            HeaderText = "Quantità",
            Width = 100,
            DefaultCellStyle = allaDestra
        });
        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Qta_evaso",
            DataPropertyName = "Qta_evaso",
            HeaderText = "Qtà evasa",
            Width = 100,
            DefaultCellStyle = allaDestra
        });
        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Totale",
            DataPropertyName = "Totale",
            HeaderText = "Totale",
            Width = 130,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle(allaDestra) { Format = "C2" }
        });
    }

    private void dataGridViewRighe_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dataGridViewRighe.Rows[e.RowIndex].DataBoundItem is not DataRowView riga)
            return;

        if (dataGridViewRighe.Columns[e.ColumnIndex].Name == "ID_articolo")
        {
            DataRow? articolo = riga["ID_articolo"] is int id ? articoli.Select($"ID = {id}").FirstOrDefault() : null;
            riga["Prezzo_unitario"] = articolo?["Prezzo_unitario"] ?? DBNull.Value;
        }

        riga.EndEdit();
        dataGridViewRighe.InvalidateRow(e.RowIndex);
        AggiornaTotale();
    }

    private void dataGridViewRighe_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dataGridViewRighe.Rows[e.RowIndex].DataBoundItem is not DataRowView riga)
            return;

        // Rosso tenue sulle righe non completamente evase; la quantità evasa vuota vale zero
        if (riga["Qta_ordine"] is int ordinata && (riga["Qta_evaso"] as int? ?? 0) < ordinata)
            e.CellStyle!.BackColor = Color.FromArgb(110, 55, 55);
    }

    private void AggiornaTotale()
    {
        object somma = righe.Compute("SUM(Totale)", "");
        decimal totale = somma == DBNull.Value ? 0 : Convert.ToDecimal(somma);
        labelTotale.Text = $"Totale ordine: {totale:C2}";
    }

    private int ProssimoNumeroRiga()
    {
        object massimo = righe.Compute("MAX(Numero_riga)", "");
        return massimo == DBNull.Value ? 1 : Convert.ToInt32(massimo) + 1;
    }

    // Inserimento da tastiera: Invio passa da Articolo a Quantità e poi all'articolo della riga successiva
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter
            && dataGridViewRighe.ContainsFocus
            && dataGridViewRighe.CurrentCell is { } cella
            && dataGridViewRighe.EditingControl is not ComboBox { DroppedDown: true })
        {
            string colonna = dataGridViewRighe.Columns[cella.ColumnIndex].Name;
            if (colonna is "ID_articolo" or "Qta_ordine")
            {
                if (!dataGridViewRighe.EndEdit())
                    return true;

                int riga = cella.RowIndex;
                if (colonna == "ID_articolo")
                    dataGridViewRighe.CurrentCell = dataGridViewRighe.Rows[riga].Cells["Qta_ordine"];
                else if (riga + 1 < dataGridViewRighe.Rows.Count)
                    dataGridViewRighe.CurrentCell = dataGridViewRighe.Rows[riga + 1].Cells["ID_articolo"];
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void buttonEliminaRiga_Click()
    {
        if (dataGridViewRighe.CurrentRow is not { IsNewRow: false, DataBoundItem: DataRowView riga })
        {
            MessageBox.Show("Selezionare una riga da eliminare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // La cancellazione diventa definitiva solo con Salva
        dataGridViewRighe.CancelEdit();
        riga.Delete();
        AggiornaTotale();
    }

    /// <summary>
    /// Importa testata e righe di un ordine da un file di testo formattato, aggiungendo
    /// le righe importate a quelle eventualmente già presenti in griglia
    /// </summary>
    private void buttonImportaFile_Click()
    {
        using OpenFileDialog dialog = new()
        {
            Filter = "File di testo (*.txt)|*.txt|Tutti i file (*.*)|*.*",
            Title = "Seleziona il file ordine da importare"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        OrdineImportato ordineImportato;
        try
        {
            ordineImportato = ImportazioneOrdineService.Analizza(dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nella lettura del file: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        DataRow? clienteTrovato = clientiRepository.GetAll().AsEnumerable()
            .FirstOrDefault(riga => string.Equals(riga.Field<string>("Rag_Soc")?.Trim(), ordineImportato.Cliente, StringComparison.OrdinalIgnoreCase));

        if (clienteTrovato == null)
        {
            MessageBox.Show($"Il cliente \"{ordineImportato.Cliente}\" indicato nel file non è stato trovato in anagrafica. Importazione annullata.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (Convert.ToInt32(clienteTrovato["ID"]) != idCliente)
        {
            MessageBox.Show($"Il cliente \"{ordineImportato.Cliente}\" indicato nel file non corrisponde al cliente dell'evento ({textBoxCliente.Text}). Importazione annullata.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Le righe già in corso di modifica vanno confermate prima di aggiungerne altre
        dataGridViewRighe.EndEdit();

        List<string> avvisi = [];
        int righeImportate = 0;
        foreach (RigaOrdineImportata rigaFile in ordineImportato.Righe)
        {
            DataRow? articolo = ImportazioneOrdineService.TrovaArticoloPiuSimile(articoli, rigaFile.DescrizioneArticolo);
            if (articolo == null)
            {
                avvisi.Add($"\"{rigaFile.DescrizioneArticolo}\": nessun articolo disponibile in anagrafica, riga saltata.");
                continue;
            }

            string descrizioneTrovata = articolo.Field<string>("Descrizione") ?? "";
            if (!string.Equals(descrizioneTrovata.Trim(), rigaFile.DescrizioneArticolo, StringComparison.OrdinalIgnoreCase))
                avvisi.Add($"\"{rigaFile.DescrizioneArticolo}\" importato come \"{descrizioneTrovata}\" (corrispondenza approssimata).");

            DataRow nuovaRiga = righe.NewRow();
            nuovaRiga["ID_articolo"] = articolo["ID"];
            nuovaRiga["Qta_ordine"] = rigaFile.Quantita;
            nuovaRiga["Prezzo_unitario"] = articolo["Prezzo_unitario"];
            righe.Rows.Add(nuovaRiga);
            righeImportate++;
        }

        dateTimePickerOrdine.Value = ordineImportato.DataOrdine;
        modificato = true;
        AggiornaTotale();

        string messaggio = $"Importate {righeImportate} righe su {ordineImportato.Righe.Count}.";
        if (avvisi.Count > 0)
            messaggio += "\n\nAvvisi:\n" + string.Join("\n", avvisi);

        MessageBox.Show(messaggio, "Importazione completata", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Stampa l'ordine corrente (testata e righe) per la gestione cartacea, con anteprima di stampa
    /// </summary>
    private void buttonStampa_Click()
    {
        dataGridViewRighe.EndEdit();

        List<(int NumeroRiga, string Articolo, int? QtaOrdine, int? QtaEvaso)> righeStampa = [];
        foreach (DataGridViewRow rigaGriglia in dataGridViewRighe.Rows)
        {
            if (rigaGriglia.IsNewRow || rigaGriglia.DataBoundItem is not DataRowView rigaVista)
                continue;

            DataRow riga = rigaVista.Row;
            if (riga["ID_articolo"] is not int idArticolo)
                continue;

            string descrizione = articoli.Select($"ID = {idArticolo}").FirstOrDefault()?["Descrizione"]?.ToString() ?? "";
            righeStampa.Add((
                Convert.ToInt32(riga["Numero_riga"]),
                descrizione,
                riga["Qta_ordine"] as int?,
                riga["Qta_evaso"] as int?));
        }

        if (righeStampa.Count == 0)
        {
            MessageBox.Show("Non ci sono righe da stampare.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string titolo = idOrdine.HasValue ? $"Ordine Cliente n. {idOrdine}" : "Ordine Cliente (nuovo)";
        string evento = textBoxEvento.Text;
        string cliente = textBoxCliente.Text;
        DateTime dataOrdine = dateTimePickerOrdine.Value;
        string note = textBoxNote.Text.Trim();

        // Indice della prossima riga da stampare: catturato dalla chiusura per riprendere la stampa sulla pagina successiva.
        // L'anteprima di stampa esegue un proprio Print() per generare le pagine e un secondo Print() separato
        // quando si avvia la stampa vera e propria: senza reset in BeginPrint il secondo giro ripartirebbe
        // dall'indice già esaurito dal primo, stampando solo pagine vuote.
        int indiceRiga = 0;
        System.Drawing.Printing.PrintDocument documento = new();
        documento.BeginPrint += (s, e) => indiceRiga = 0;
        documento.PrintPage += (s, e) => StampaPaginaOrdine(e, titolo, evento, cliente, dataOrdine, note, righeStampa, ref indiceRiga);

        using System.Windows.Forms.PrintPreviewDialog anteprima = new()
        {
            Document = documento,
            Width = 800,
            Height = 600
        };
        anteprima.ShowDialog(this);
    }

    private static void StampaPaginaOrdine(
        System.Drawing.Printing.PrintPageEventArgs e,
        string titolo, string evento, string cliente, DateTime dataOrdine, string note,
        List<(int NumeroRiga, string Articolo, int? QtaOrdine, int? QtaEvaso)> righeStampa,
        ref int indiceRiga)
    {
        System.Drawing.Graphics grafica = e.Graphics!;
        System.Drawing.Font fontTitolo = new("Century Gothic", 14, System.Drawing.FontStyle.Bold);
        System.Drawing.Font fontIntestazione = new("Century Gothic", 10, System.Drawing.FontStyle.Bold);
        System.Drawing.Font fontTesto = new("Arial Narrow", 10);
        System.Drawing.Brush pennello = System.Drawing.Brushes.Black;
        System.Drawing.Pen pennaGriglia = System.Drawing.Pens.Black;
        System.Drawing.Brush pennelloEvidenziazione = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 210, 210));

        int margineSinistro = 40;
        int y = 40;
        int altezzaRiga = 22;

        grafica.DrawString(titolo, fontTitolo, pennello, margineSinistro, y);
        y += altezzaRiga + 10;
        grafica.DrawString($"Evento: {evento}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        grafica.DrawString($"Cliente: {cliente}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        grafica.DrawString($"Data ordine: {dataOrdine:dd/MM/yyyy}", fontTesto, pennello, margineSinistro, y);
        y += altezzaRiga;
        if (!string.IsNullOrEmpty(note))
        {
            grafica.DrawString($"Note: {note}", fontTesto, pennello, margineSinistro, y);
            y += altezzaRiga;
        }
        y += 10;

        // Larghezze delle colonne calcolate in proporzione allo spazio stampabile della pagina
        int larghezzaDisponibile = e.MarginBounds.Right - margineSinistro;
        int largRiga = (int)(larghezzaDisponibile * 0.1);
        int largQtaEvaso = (int)(larghezzaDisponibile * 0.25);
        int largArticolo = larghezzaDisponibile - largRiga - largQtaEvaso;

        int[] larghezzeColonne = [largRiga, largArticolo, largQtaEvaso];
        System.Drawing.StringAlignment[] allineamenti =
        [
            System.Drawing.StringAlignment.Center,
            System.Drawing.StringAlignment.Near,
            System.Drawing.StringAlignment.Far
        ];

        // Disegna una riga della griglia: un rettangolo per ogni cella, con il testo allineato al suo interno.
        // Se "evidenzia" è vero, le celle vengono riempite con uno sfondo rosso tenue (riga non evasa completamente)
        void DisegnaRigaGriglia(int yRiga, string[] valori, System.Drawing.Font font, bool evidenzia = false)
        {
            int x = margineSinistro;
            for (int colonna = 0; colonna < valori.Length; colonna++)
            {
                System.Drawing.Rectangle cella = new(x, yRiga, larghezzeColonne[colonna], altezzaRiga);
                if (evidenzia)
                    grafica.FillRectangle(pennelloEvidenziazione, cella);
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

        // L'intestazione "Quantità evasa" viene mostrata in stampa come "Quantità Inviata",
        // senza modificare il nome del campo a livello di dati/interfaccia a video
        DisegnaRigaGriglia(y, ["Riga", "Articolo", "Quantità Inviata"], fontIntestazione);
        y += altezzaRiga;

        while (indiceRiga < righeStampa.Count)
        {
            var riga = righeStampa[indiceRiga];
            // Rosso tenue sulle righe non completamente evase; la quantità evasa vuota vale zero
            bool nonEvasa = riga.QtaOrdine is int ordinata && (riga.QtaEvaso ?? 0) < ordinata;
            DisegnaRigaGriglia(y,
                [
                    riga.NumeroRiga.ToString(),
                    riga.Articolo,
                    riga.QtaEvaso?.ToString() ?? ""
                ],
                fontTesto, nonEvasa);
            y += altezzaRiga;
            indiceRiga++;

            // Pagina piena e ci sono ancora righe: si continua su quella successiva
            if (y + altezzaRiga > e.MarginBounds.Bottom && indiceRiga < righeStampa.Count)
            {
                e.HasMorePages = true;
                return;
            }
        }

        e.HasMorePages = false;
    }

    private void buttonSalva_Click()
    {
        if (!dataGridViewRighe.EndEdit())
            return;
        // La riga di inserimento lasciata vuota non va registrata
        if (dataGridViewRighe.CurrentRow?.IsNewRow == true)
            BindingContext![righe].CancelCurrentEdit();
        else
            BindingContext![righe].EndCurrentEdit();

        foreach (DataGridViewRow rigaGriglia in dataGridViewRighe.Rows)
        {
            if (rigaGriglia.IsNewRow)
                continue;

            DataRow riga = ((DataRowView)rigaGriglia.DataBoundItem!).Row;
            if (riga["ID_articolo"] == DBNull.Value || riga["Qta_ordine"] is not int quantita || quantita <= 0)
            {
                MessageBox.Show("Ogni riga deve avere un articolo e una quantità maggiore di zero.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridViewRighe.CurrentCell = rigaGriglia.Cells[riga["ID_articolo"] == DBNull.Value ? "ID_articolo" : "Qta_ordine"];
                return;
            }

            // La quantità evasa è facoltativa
            if (riga["Qta_evaso"] is int evasa && evasa < 0)
            {
                MessageBox.Show("La quantità evasa non può essere negativa.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridViewRighe.CurrentCell = rigaGriglia.Cells["Qta_evaso"];
                return;
            }
        }

        try
        {
            ordiniClientiTestaRepository.Salva(idOrdine, idCliente, idEvento, dateTimePickerOrdine.Value, textBoxNote.Text.Trim(), righe);
            modificato = false;
            MessageBox.Show("Ordine salvato con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel salvataggio dell'ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Form_Gestione_Ordini_FormClosing(object? sender, FormClosingEventArgs e)
    {
        dataGridViewRighe.EndEdit();

        if (modificato && MessageBox.Show(
                "Ci sono modifiche non salvate. Chiudere senza salvare?",
                "Conferma chiusura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
