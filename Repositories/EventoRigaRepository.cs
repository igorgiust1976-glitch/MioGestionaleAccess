namespace MioGestionaleAccess.Repositories;

using System.Data;
using System.Data.OleDb;
using MioGestionaleAccess.Services;

/// <summary>
/// Repository per la gestione delle righe ordini (Evento_riga)
/// Centralizza tutte le query relative alla tabella Evento_riga
/// </summary>
public class EventoRigaRepository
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
                string query = @"SELECT Evento_riga.*, Articoli.Codice_interno, Articoli.Descrizione
                                FROM Evento_riga
                                LEFT JOIN Articoli ON Evento_riga.ID_Articolo = Articoli.ID
                                ORDER BY Evento_riga.Data DESC;";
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
                string query = @"SELECT Evento_riga.*, Articoli.Codice_interno, Articoli.Descrizione
                                FROM Evento_riga
                                LEFT JOIN Articoli ON Evento_riga.ID_Articolo = Articoli.ID
                                WHERE Evento_riga.ID = ?;";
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
    /// Recupera tutte le righe ordini di un evento specifico
    /// </summary>
    public DataTable GetByIdEvento(int idEvento)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Evento_riga.*, Articoli.Codice_interno, Articoli.Descrizione
                                FROM Evento_riga
                                LEFT JOIN Articoli ON Evento_riga.ID_Articolo = Articoli.ID
                                WHERE Evento_riga.ID_Evento = ?
                                ORDER BY Evento_riga.Data DESC;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", idEvento);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento delle righe ordini dell'evento {idEvento}: {ex.Message}", ex);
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

                string query = @"INSERT INTO Evento_riga ([ID_Evento], [Data], [Qta_prevista], [Qta_inviata], [ID_Articolo])
                               VALUES (?, ?, ?, ?, ?);";

                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_Evento"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Data"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_prevista"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_inviata"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_Articolo"] ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'aggiunta della riga ordine: {ex.Message}", ex);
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

                string query = @"UPDATE Evento_riga SET 
                               [ID_Evento] = ?, [Data] = ?, [Qta_prevista] = ?, 
                               [Qta_inviata] = ?, [ID_Articolo] = ?
                               WHERE [ID] = ?;";

                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_Evento"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Data"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_prevista"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["Qta_inviata"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("?", rigaRow["ID_Articolo"] ?? DBNull.Value);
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
    /// Elimina una riga ordine dal database per ID
    /// </summary>
    public void Delete(int id)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();

                string query = "DELETE FROM Evento_riga WHERE ID = ?;";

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

    /// <summary>
    /// Elimina tutte le righe ordini di un evento
    /// </summary>
    public void DeleteByIdEvento(int idEvento)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();

                string query = "DELETE FROM Evento_riga WHERE ID_Evento = ?;";

                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", idEvento);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'eliminazione delle righe ordini dell'evento {idEvento}: {ex.Message}", ex);
        }
    }
}
