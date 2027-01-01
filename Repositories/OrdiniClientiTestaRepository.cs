namespace MioGestionaleAccess.Repositories;

using System.Data;
using System.Data.OleDb;
using MioGestionaleAccess.Services;

/// <summary>
/// Repository per la gestione della testata degli ordini clienti (Ordini_clienti_testata)
/// Centralizza tutte le query relative alla tabella Ordini_clienti_testata
/// </summary>
public class OrdiniClientiTestaRepository
{
    /// <summary>
    /// Recupera tutte le testate ordini dal database
    /// </summary>
    public DataTable GetAll()
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Cliente.Rag_Soc, Cliente.Indirizzo, Ordini_clienti_testata.*,Evento.Nome_Evento, Evento.Data_inizio, Evento.Data_fine,Tipologia_noleggi.Descrizione
                                 FROM (( Ordini_clienti_testata
                                         INNER JOIN Cliente ON Cliente.ID = Ordini_clienti_testata.ID_Cliente)
                                         INNER JOIN Evento ON Evento.ID = Ordini_clienti_testata.ID_Evento)
                                         INNER JOIN Tipologia_noleggi ON Tipologia_noleggi.ID = Evento.ID_Tipologia_noleggi";
                OleDbDataAdapter adapter = new(query, conn);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento delle testate ordini: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera una testata ordine specifica per ID
    /// </summary>
    public DataTable GetById(int id)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Cliente.Rag_Soc, Cliente.Indirizzo, Ordini_clienti_testata.*,Evento.Nome_Evento, Evento.Data_inizio, Evento.Data_fine,Tipologia_noleggi.Descrizione
                                 FROM (( Ordini_clienti_testata
                                         INNER JOIN Cliente ON Cliente.ID = Ordini_clienti_testata.ID_Cliente)
                                         INNER JOIN Evento ON Evento.ID = Ordini_clienti_testata.ID_Evento)
                                         INNER JOIN Tipologia_noleggi ON Tipologia_noleggi.ID = Evento.ID_Tipologia_noleggi
                                         WHERE Ordini_clienti_testata.ID = ?;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", id);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento della testata ordine con ID {id}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera tutti gli ordini di un cliente specifico
    /// </summary>
    public DataTable GetByIdCliente(int idCliente)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Cliente.Rag_Soc, Cliente.Indirizzo, Ordini_clienti_testata.*,Evento.Nome_Evento, Evento.Data_inizio, Evento.Data_fine,Tipologia_noleggi.Descrizione
                                 FROM (( Ordini_clienti_testata
                                         INNER JOIN Cliente ON Cliente.ID = Ordini_clienti_testata.ID_Cliente)
                                         INNER JOIN Evento ON Evento.ID = Ordini_clienti_testata.ID_Evento)
                                         INNER JOIN Tipologia_noleggi ON Tipologia_noleggi.ID = Evento.ID_Tipologia_noleggi
                                         WHERE Ordini_clienti_testata.ID_Cliente = ?;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", idCliente);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento degli ordini del cliente {idCliente}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera l'elenco degli ordini di un evento specifico
    /// </summary>
    public DataTable GetByIdEvento(int idEvento)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                string query = @"SELECT Ordini_clienti_testata.ID, Ordini_clienti_testata.Data_Ordine, Cliente.Rag_Soc, Ordini_clienti_testata.Note_Ordine, Ordini_clienti_testata.Bloccato
                                 FROM Ordini_clienti_testata
                                 LEFT JOIN Cliente ON Cliente.ID = Ordini_clienti_testata.ID_Cliente
                                 WHERE Ordini_clienti_testata.ID_Evento = ?
                                 ORDER BY Ordini_clienti_testata.Data_Ordine, Ordini_clienti_testata.ID;";
                OleDbDataAdapter adapter = new(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("?", idEvento);
                DataTable dt = new();
                adapter.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento degli ordini dell'evento {idEvento}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Salva testata e righe di un ordine in un'unica transazione
    /// </summary>
    /// <param name="id">Ordine da aggiornare, null per inserirne uno nuovo</param>
    public void Salva(int? id, int idCliente, int idEvento, DateTime dataOrdine, string note, DataTable righe)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                using (OleDbTransaction transaction = conn.BeginTransaction())
                {
                    string query = id.HasValue
                        ? "UPDATE Ordini_clienti_testata SET Data_Ordine = ?, Note_Ordine = ? WHERE ID = ?;"
                        : "INSERT INTO Ordini_clienti_testata (Data_Ordine, Note_Ordine, ID_Cliente, ID_Evento) VALUES (?, ?, ?, ?);";

                    using (OleDbCommand cmd = new(query, conn, transaction))
                    {
                        cmd.Parameters.Add("@data", OleDbType.Date).Value = dataOrdine;
                        cmd.Parameters.Add("@note", OleDbType.VarWChar, 255).Value = string.IsNullOrEmpty(note) ? DBNull.Value : note;
                        if (id.HasValue)
                        {
                            cmd.Parameters.Add("@id", OleDbType.Integer).Value = id.Value;
                        }
                        else
                        {
                            cmd.Parameters.Add("@cliente", OleDbType.Integer).Value = idCliente;
                            cmd.Parameters.Add("@evento", OleDbType.Integer).Value = idEvento;
                        }
                        cmd.ExecuteNonQuery();
                    }

                    int idTestata;
                    if (id.HasValue)
                    {
                        idTestata = id.Value;
                    }
                    else
                    {
                        using OleDbCommand cmd = new("SELECT @@IDENTITY;", conn, transaction);
                        idTestata = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    new OrdiniClientiRigheRepository().SalvaModifiche(righe, idTestata, conn, transaction);
                    transaction.Commit();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel salvataggio dell'ordine: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Aggiunge una nuova testata ordine al database
    /// </summary>
    public void Add(DataRow testaRow)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Ordini_clienti_testata (ID_Cliente, ID_Evento, Data_Ordine, Note_Ordine) VALUES (?, ?, ?, ?);";
                using (OleDbCommand cmd = new(query, conn))
                {
                    // OleDb associa i parametri ai placeholder '?' in base alla posizione;
                    // dichiarare esplicitamente i tipi evita inferenze errate, soprattutto per DBNull.
                    cmd.Parameters.Add("@p1", OleDbType.Integer).Value = Convert.ToInt32(testaRow["ID_Cliente"]);
                    cmd.Parameters.Add("@p2", OleDbType.Integer).Value = Convert.ToInt32(testaRow["ID_Evento"]);
                    cmd.Parameters.Add("@p3", OleDbType.Date).Value = testaRow["Data_Ordine"] == DBNull.Value
                        ? DBNull.Value
                        : Convert.ToDateTime(testaRow["Data_Ordine"]);
                    cmd.Parameters.Add("@p4", OleDbType.VarWChar, 255).Value = testaRow["Note_Ordine"] ?? DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'inserimento della testata ordine: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Aggiorna una testata ordine esistente
    /// </summary>
    public void Update(DataRow testaRow)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();
                string query = @"UPDATE Ordini_clienti_testata 
                                SET ID_Cliente = ?, ID_Evento = ?, Data_Ordine = ?, Note_Ordine = ?
                                WHERE ID = ?;";
                using (OleDbCommand cmd = new(query, conn))
                {
                    cmd.Parameters.Add("@p1", OleDbType.Integer).Value = Convert.ToInt32(testaRow["ID_Cliente"]);
                    cmd.Parameters.Add("@p2", OleDbType.Integer).Value = Convert.ToInt32(testaRow["ID_Evento"]);
                    cmd.Parameters.Add("@p3", OleDbType.Date).Value = testaRow["Data_Ordine"] == DBNull.Value
                        ? DBNull.Value
                        : Convert.ToDateTime(testaRow["Data_Ordine"]);
                    cmd.Parameters.Add("@p4", OleDbType.VarWChar, 255).Value = testaRow["Note_Ordine"] ?? DBNull.Value;
                    cmd.Parameters.Add("@p5", OleDbType.Integer).Value = Convert.ToInt32(testaRow["ID"]);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'aggiornamento della testata ordine: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Elimina una testata ordine dal database. Rifiuta l'eliminazione se l'ordine è collegato
    /// a un DDT (come ordine di origine o come ordine residuo generato da un DDT)
    /// </summary>
    public void Delete(int id)
    {
        try
        {
            using (OleDbConnection conn = new(DatabaseManager.ConnectionString))
            {
                conn.Open();

                using (OleDbCommand check = new("SELECT COUNT(*) FROM DDT_Testata WHERE ID_Ordine = ? OR ID_Ordine_Residuo = ?;", conn))
                {
                    check.Parameters.AddWithValue("?", id);
                    check.Parameters.AddWithValue("?", id);
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Non è possibile eliminare questo ordine perché è collegato a un DDT. Eliminare prima il DDT.");
                }

                // Prima elimina le righe associate
                string deleteRighe = "DELETE FROM Ordini_clienti_righe WHERE ID_testata = ?;";
                using (OleDbCommand cmd = new(deleteRighe, conn))
                {
                    cmd.Parameters.AddWithValue("?", id);
                    cmd.ExecuteNonQuery();
                }

                // Poi elimina la testata
                string deleteTesta = "DELETE FROM Ordini_clienti_testata WHERE ID = ?;";
                using (OleDbCommand cmd = new(deleteTesta, conn))
                {
                    cmd.Parameters.AddWithValue("?", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'eliminazione della testata ordine con ID {id}: {ex.Message}", ex);
        }
    }
}
