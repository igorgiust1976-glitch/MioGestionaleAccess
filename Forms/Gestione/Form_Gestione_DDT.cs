namespace MioGestionaleAccess.Forms.Gestione;

using System.Data;
using MioGestionaleAccess.Repositories;

/// <summary>
/// Creazione di un documento di trasporto (DDT) a partire da un ordine cliente esistente:
/// propone per ogni riga già marcata come evasa (Qta evasa > 0, impostata manualmente
/// nell'ordine) la relativa quantità da inviare, modificabile dall'utente
/// </summary>
public partial class Form_Gestione_DDT : Form
{
    private readonly OrdiniClientiTestaRepository ordiniClientiTestaRepository = new();
    private readonly OrdiniClientiRigheRepository ordiniClientiRigheRepository = new();
    private readonly DdtTestataRepository ddtTestataRepository = new();

    private readonly int idOrdine;
    private DataTable righeDdt = new();

    public Form_Gestione_DDT(int idOrdine)
    {
        this.idOrdine = idOrdine;
        InitializeComponent();
        Load += (s, e) => Form_Load();
    }

    private void Form_Load()
    {
        try
        {
            CaricaTestata();
            if (!CaricaRighe())
            {
                MessageBox.Show(
                    "Nessuna riga dell'ordine è stata marcata come evasa (Qta evasa > 0): non c'è nulla da includere in un DDT.",
                    "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nel caricamento dell'ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        buttonSalva.Click += (s, ev) => buttonSalva_Click();
        buttonChiudi.Click += (s, ev) => Close();
        dataGridViewRighe.CellFormatting += dataGridViewRighe_CellFormatting;
        dataGridViewRighe.DataError += (s, ev) =>
        {
            MessageBox.Show("Valore non valido: la quantità inviata deve essere un numero intero.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ev.ThrowException = false;
        };
    }

    private void CaricaTestata()
    {
        DataTable dt = ordiniClientiTestaRepository.GetById(idOrdine);
        if (dt.Rows.Count == 0)
            throw new InvalidOperationException("Ordine non trovato.");

        DataRow testata = dt.Rows[0];
        textBoxEvento.Text = testata["Nome_Evento"].ToString();
        textBoxCliente.Text = testata["Rag_Soc"].ToString();
        textBoxOrdine.Text = testata["Data_Ordine"] is DateTime dataOrdine
            ? $"Ordine n. {idOrdine} del {dataOrdine:dd/MM/yyyy}"
            : $"Ordine n. {idOrdine}";

        Text = $"Nuovo DDT per l'ordine n. {idOrdine}";
        dateTimePickerDdt.Value = DateTime.Now;
    }

    /// <summary>
    /// Carica le righe dell'ordine già marcate come evase (Qta evasa > 0). Restituisce false se non ce n'è nessuna
    /// </summary>
    private bool CaricaRighe()
    {
        DataTable righeOrdine = ordiniClientiRigheRepository.GetByIdTestaOrdine(idOrdine);

        righeDdt.Columns.Add("ID_Ordine_riga", typeof(int));
        righeDdt.Columns.Add("Numero_riga", typeof(int));
        righeDdt.Columns.Add("ID_articolo", typeof(int));
        righeDdt.Columns.Add("Articolo", typeof(string));
        righeDdt.Columns.Add("Qta_Ordine", typeof(int));
        righeDdt.Columns.Add("Qta_Evasa_Precedente", typeof(int));
        righeDdt.Columns.Add("Quantita_Inviata", typeof(int));

        foreach (DataRow rigaOrdine in righeOrdine.Rows)
        {
            if (rigaOrdine["ID_articolo"] is not int idArticolo)
                continue;

            int qtaOrdine = rigaOrdine["Qta_ordine"] as int? ?? 0;
            int qtaEvasaPrecedente = rigaOrdine["Qta_evaso"] as int? ?? 0;

            // Solo le righe marcate manualmente come evase nell'ordine vanno incluse nel DDT
            if (qtaEvasaPrecedente == 0)
                continue;

            DataRow riga = righeDdt.NewRow();
            riga["ID_Ordine_riga"] = rigaOrdine["ID"];
            riga["Numero_riga"] = rigaOrdine["Numero_riga"];
            riga["ID_articolo"] = idArticolo;
            riga["Articolo"] = rigaOrdine["Descrizione"]?.ToString() ?? "";
            riga["Qta_Ordine"] = qtaOrdine;
            riga["Qta_Evasa_Precedente"] = qtaEvasaPrecedente;
            riga["Quantita_Inviata"] = qtaEvasaPrecedente;
            righeDdt.Rows.Add(riga);
        }

        if (righeDdt.Rows.Count == 0)
            return false;

        ConfiguraDataGridView();
        dataGridViewRighe.DataSource = righeDdt;
        return true;
    }

    private void ConfiguraDataGridView()
    {
        dataGridViewRighe.AutoGenerateColumns = false;
        dataGridViewRighe.Columns.Clear();
        dataGridViewRighe.AllowUserToAddRows = false;
        dataGridViewRighe.AllowUserToDeleteRows = false;

        var allaDestra = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };

        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Numero_riga",
            DataPropertyName = "Numero_riga",
            HeaderText = "Riga",
            Width = 50,
            ReadOnly = true
        });
        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Articolo",
            DataPropertyName = "Articolo",
            HeaderText = "Articolo",
            ReadOnly = true,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        dataGridViewRighe.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Quantita_Inviata",
            DataPropertyName = "Quantita_Inviata",
            HeaderText = "Quantità inviata",
            Width = 120,
            DefaultCellStyle = allaDestra
        });
    }

    private void dataGridViewRighe_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dataGridViewRighe.Rows[e.RowIndex].DataBoundItem is not DataRowView riga)
            return;

        // Evidenzia in rosso tenue le righe per cui si invia più di quanto marcato come evaso nell'ordine
        int qtaEvasaPrecedente = riga["Qta_Evasa_Precedente"] as int? ?? 0;
        if (riga["Quantita_Inviata"] is int inviata && inviata > qtaEvasaPrecedente)
            e.CellStyle!.BackColor = Color.FromArgb(110, 55, 55);
    }

    private void buttonSalva_Click()
    {
        if (!dataGridViewRighe.EndEdit())
            return;

        List<(int IdOrdineRiga, int IdArticolo, int QuantitaInviata)> righeSalvataggio = [];
        foreach (DataRow riga in righeDdt.Rows)
        {
            if (riga["Quantita_Inviata"] is not int quantita || quantita < 0)
            {
                MessageBox.Show("La quantità inviata non può essere negativa.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantita > 0)
                righeSalvataggio.Add(((int)riga["ID_Ordine_riga"], (int)riga["ID_articolo"], quantita));
        }

        if (righeSalvataggio.Count == 0)
        {
            MessageBox.Show("Inserire almeno una quantità da inviare maggiore di zero.", "Validazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool eccedeQuantita = righeDdt.AsEnumerable().Any(riga =>
            riga["Quantita_Inviata"] is int inviata &&
            inviata > (riga["Qta_Evasa_Precedente"] as int? ?? 0));

        if (eccedeQuantita && MessageBox.Show(
                "Alcune righe inviano una quantità maggiore di quella marcata come evasa nell'ordine. Procedere comunque?",
                "Conferma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            int idDdt = ddtTestataRepository.Crea(idOrdine, dateTimePickerDdt.Value, textBoxNote.Text.Trim(), righeSalvataggio);
            MessageBox.Show($"DDT n. {idDdt} creato con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore nella creazione del DDT: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
