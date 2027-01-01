namespace MioGestionaleAccess.Repositories;

using System.Data;
using System.Data.OleDb;
using MioGestionaleAccess.Services;

/// <summary>
/// Repository per la gestione delle righe degli ordini clienti (Ordini_clienti_righe)
/// Centralizza tutte le query relative alla tabella Ordini_clienti_righe
/// </summary>
public class OrdiniClientiRigheRepository
{
    /// <summary>
    /// Recupera tutte le righe ordini dal database
    /// </summary>
    public DataTable GetAll()
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Ordini_clienti_righe.*, Articoli.Descrizione, Articoli.Prezzo_unitario
                                FROM Ordini_clienti_righe
                                LEFT JOIN Articoli ON Ordini_clienti_righe.ID_Articolo = Articoli.ID
                                ORDER BY Ordini_clienti_righe.ID_testata, Ordini_clienti_righe.Numero_riga;";
                OleDbDataAdapter adapter = new(query, conn);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento delle righe ordini: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera una riga ordine specifica per ID
    /// </summary>
    public DataTable GetById(int id)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Ordini_clienti_righe.*, Articoli.Descrizione, Articoli.Prezzo_unitario
                                FROM Ordini_clienti_righe
                                LEFT JOIN Articoli ON Ordini_clienti_righe.ID_Articolo = Articoli.ID
                                WHERE Ordini_clienti_righe.ID = ?;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", id);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento della riga ordine con ID {id}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera tutte le righe ordini di una testata specifica
    /// </summary>
    public DataTable GetByIdTestaOrdine(int idTestaOrdine)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Ordini_clienti_righe.*, Articoli.Descrizione, Articoli.Prezzo_unitario
                                FROM Ordini_clienti_righe
                                LEFT JOIN Articoli ON Ordini_clienti_righe.ID_Articolo = Articoli.ID
                                WHERE Ordini_clienti_righe.ID_testata = ?
                                ORDER BY Ordini_clienti_righe.Numero_riga;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", idTestaOrdine);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento delle righe ordini della testata {idTestaOrdine}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Aggiunge una nuova riga ordine al database
    /// </summary>
    public void Add(DataRow rigaRow)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Ordini_clienti_righe (ID_testata, Numero_riga, ID_articolo, Qta_ordine, Qta_evaso)
                                VALUES (?, ?, ?, ?, ?);";
                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_testata"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Numero_riga"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_articolo"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_ordine"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_evaso"] ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'inserimento della riga ordine: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Aggiorna una riga ordine esistente
    /// </summary>
    public void Update(DataRow rigaRow)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                string query = @"UPDATE Ordini_clienti_righe 
                                SET ID_testata = ?, Numero_riga = ?, ID_articolo = ?, Qta_ordine = ?, Qta_evaso = ?
                                WHERE ID = ?;";
                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_testata"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Numero_riga"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_articolo"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_ordine"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_evaso"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["ID"]);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'aggiornamento della riga ordine: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Applica inserimenti, modifiche ed eliminazioni delle righe di un ordine nella transazione indicata
    /// </summary>
    public void SalvaModifiche(DataTable righe, int idTestata, OleDbConnection conn, OleDbTransaction transaction)
    {
        foreach (DataRow riga in righe.Rows)
        {
            switch (riga.RowState)
            {
                case DataRowState.Added:
                    Esegui(@"INSERT INTO Ordini_clienti_righe (ID_testata, Numero_riga, ID_articolo, Qta_ordine, Qta_evaso)
                             VALUES (?, ?, ?, ?, ?);",
                        idTestata, riga["Numero_riga"], riga["ID_articolo"], riga["Qta_ordine"], riga["Qta_evaso"]);
                    break;
                case DataRowState.Modified:
                    Esegui(@"UPDATE Ordini_clienti_righe 
                             SET Numero_riga = ?, ID_articolo = ?, Qta_ordine = ?, Qta_evaso = ?
                             WHERE ID = ?;",
                        riga["Numero_riga"], riga["ID_articolo"], riga["Qta_ordine"], riga["Qta_evaso"], riga["ID"]);
                    break;
                case DataRowState.Deleted:
                    Esegui("DELETE FROM Ordini_clienti_righe WHERE ID = ?;", riga["ID", DataRowVersion.Original]);
                    break;
            }
        }

        void Esegui(string query, params object[] valori)
        {
            using OleDbCommand cmd = new(query, conn, transaction);
            foreach (object valore in valori)
                cmd.Parameters.AddWithValue("?", valore);
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Elimina una riga ordine dal database
    /// </summary>
    public void Delete(int id)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                string query = "DELETE FROM Ordini_clienti_righe WHERE ID = ?;";
                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'eliminazione della riga ordine con ID {id}: {ex.Message}", ex);
        }
    }
}
