namespace MioGestionaleAccess.Repositories;

using System.Data;
using System.Data.OleDb;
using MioGestionaleAccess.Services;

/// <summary>
/// Repository per la gestione della testata dei documenti di trasporto (DDT_Testata).
/// Un DDT nasce sempre da un ordine cliente esistente, raccogliendo le righe già marcate come
/// evase (Qta evasa impostata manualmente nell'ordine): alla creazione blocca l'ordine originale
/// (non più modificabile e non più utilizzabile per un altro DDT) e, se restano righe con Qta evasa
/// inferiore alla quantità ordinata, genera un nuovo ordine con il solo residuo. All'eliminazione
/// del DDT l'ordine originale viene sbloccato e l'eventuale ordine residuo eliminato.
/// </summary>
public class DdtTestataRepository
{
    /// <summary>
    /// Recupera l'elenco dei DDT emessi per un ordine
    /// </summary>
    public DataTable GetByIdOrdine(int idOrdine)
    {
        try
        {
            using OleDbConnection conn = new(DatabaseManager.ConnectionString);
            string query = "SELECT * FROM DDT_Testata WHERE ID_Ordine = ? ORDER BY Data_DDT, ID;";
            OleDbDataAdapter adapter = new(query, conn);
            adapter.SelectCommand.Parameters.AddWithValue("?", idOrdine);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento dei DDT dell'ordine {idOrdine}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Recupera la testata di un DDT specifico
    /// </summary>
    public DataTable GetById(int id)
    {
        try
        {
            using OleDbConnection conn = new(DatabaseManager.ConnectionString);
            string query = "SELECT * FROM DDT_Testata WHERE ID = ?;";
            OleDbDataAdapter adapter = new(query, conn);
            adapter.SelectCommand.Parameters.AddWithValue("?", id);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento del DDT con ID {id}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Crea un nuovo DDT per l'ordine indicato con le relative righe (già marcate come evase
    /// nell'ordine). In transazione: blocca l'ordine originale e, se restano righe con quantità
    /// evasa inferiore a quella ordinata, genera un nuovo ordine con il solo residuo
    /// </summary>
    /// <returns>ID del DDT creato</returns>
    public int Crea(int idOrdine, DateTime dataDdt, string note, List<(int IdOrdineRiga, int IdArticolo, int QuantitaInviata)> righe)
    {
        if (righe.Count == 0)
            throw new InvalidOperationException("Il DDT deve contenere almeno una riga con quantità da inviare.");

        try
        {
            using OleDbConnection conn = new(DatabaseManager.ConnectionString);
            conn.Open();
            using OleDbTransaction transaction = conn.BeginTransaction();

            int idCliente, idEvento;
            using (OleDbCommand cmd = new("SELECT ID_Cliente, ID_Evento, Bloccato FROM Ordini_clienti_testata WHERE ID = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", idOrdine);
                using OleDbDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new InvalidOperationException("Ordine non trovato.");
                if (reader["Bloccato"] is true)
                    throw new InvalidOperationException("Per questo ordine è già stato emesso un DDT: non è possibile crearne un altro.");

                idCliente = reader.GetInt32(0);
                idEvento = reader.GetInt32(1);
            }

            int idDdt;
            using (OleDbCommand cmd = new("INSERT INTO DDT_Testata (ID_Ordine, Data_DDT, [Note]) VALUES (?, ?, ?);", conn, transaction))
            {
                cmd.Parameters.Add("@ordine", OleDbType.Integer).Value = idOrdine;
                cmd.Parameters.Add("@data", OleDbType.Date).Value = dataDdt;
                cmd.Parameters.Add("@note", OleDbType.VarWChar, 255).Value = string.IsNullOrEmpty(note) ? DBNull.Value : note;
                cmd.ExecuteNonQuery();
            }
            using (OleDbCommand cmd = new("SELECT @@IDENTITY;", conn, transaction))
                idDdt = Convert.ToInt32(cmd.ExecuteScalar());

            new DdtRigheRepository().Inserisci(idDdt, righe, conn, transaction);

            // La quantità evasa era già stata impostata manualmente nell'ordine prima di creare il DDT:
            // il DDT si limita a formalizzarla su carta, senza modificarla

            // Righe dell'ordine con quantità evasa inferiore a quella ordinata: il residuo va in un nuovo ordine
            List<(int IdArticolo, int Residuo)> righeResiduo = [];
            using (OleDbCommand cmd = new("SELECT ID_articolo, Qta_ordine, Qta_evaso FROM Ordini_clienti_righe WHERE ID_testata = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", idOrdine);
                using OleDbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (reader.IsDBNull(0))
                        continue;
                    int qtaOrdine = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                    int qtaEvaso = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    if (qtaEvaso < qtaOrdine)
                        righeResiduo.Add((reader.GetInt32(0), qtaOrdine - qtaEvaso));
                }
            }

            int? idOrdineResiduo = null;
            if (righeResiduo.Count > 0)
            {
                using (OleDbCommand cmd = new(
                    "INSERT INTO Ordini_clienti_testata (ID_Cliente, ID_Evento, Data_Ordine, Note_Ordine) VALUES (?, ?, ?, ?);",
                    conn, transaction))
                {
                    cmd.Parameters.Add("@cliente", OleDbType.Integer).Value = idCliente;
                    cmd.Parameters.Add("@evento", OleDbType.Integer).Value = idEvento;
                    cmd.Parameters.Add("@data", OleDbType.Date).Value = dataDdt;
                    cmd.Parameters.Add("@note", OleDbType.VarWChar, 255).Value = $"Residuo ordine n. {idOrdine}";
                    cmd.ExecuteNonQuery();
                }
                using (OleDbCommand cmd = new("SELECT @@IDENTITY;", conn, transaction))
                    idOrdineResiduo = Convert.ToInt32(cmd.ExecuteScalar());

                int numeroRiga = 1;
                foreach (var riga in righeResiduo)
                {
                    using OleDbCommand cmd = new(
                        "INSERT INTO Ordini_clienti_righe (ID_testata, Numero_riga, ID_articolo, Qta_ordine) VALUES (?, ?, ?, ?);",
                        conn, transaction);
                    cmd.Parameters.AddWithValue("?", idOrdineResiduo.Value);
                    cmd.Parameters.AddWithValue("?", numeroRiga++);
                    cmd.Parameters.AddWithValue("?", riga.IdArticolo);
                    cmd.Parameters.AddWithValue("?", riga.Residuo);
                    cmd.ExecuteNonQuery();
                }

                using (OleDbCommand cmd = new("UPDATE DDT_Testata SET ID_Ordine_Residuo = ? WHERE ID = ?;", conn, transaction))
                {
                    cmd.Parameters.AddWithValue("?", idOrdineResiduo.Value);
                    cmd.Parameters.AddWithValue("?", idDdt);
                    cmd.ExecuteNonQuery();
                }
            }

            // L'ordine originale resta come storico di quanto evaso, ma non è più modificabile
            // né utilizzabile per un ulteriore DDT
            using (OleDbCommand cmd = new("UPDATE Ordini_clienti_testata SET Bloccato = True WHERE ID = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", idOrdine);
                cmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return idDdt;
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nella creazione del DDT: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Elimina un DDT e le sue righe: sblocca l'ordine originale (la quantità evasa resta quella
    /// impostata manualmente, non viene toccata) e, se era stato generato un ordine residuo, lo
    /// elimina a sua volta (a meno che quest'ultimo non abbia già un proprio DDT, nel qual caso
    /// l'eliminazione viene rifiutata)
    /// </summary>
    public void Delete(int id)
    {
        try
        {
            using OleDbConnection conn = new(DatabaseManager.ConnectionString);
            conn.Open();
            using OleDbTransaction transaction = conn.BeginTransaction();

            int idOrdine;
            int? idOrdineResiduo;
            using (OleDbCommand cmd = new("SELECT ID_Ordine, ID_Ordine_Residuo FROM DDT_Testata WHERE ID = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", id);
                using OleDbDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new InvalidOperationException("DDT non trovato.");
                idOrdine = reader.GetInt32(0);
                idOrdineResiduo = reader.IsDBNull(1) ? null : reader.GetInt32(1);
            }

            if (idOrdineResiduo.HasValue)
            {
                using OleDbCommand cmd = new("SELECT COUNT(*) FROM DDT_Testata WHERE ID_Ordine = ?;", conn, transaction);
                cmd.Parameters.AddWithValue("?", idOrdineResiduo.Value);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        $"Non è possibile eliminare questo DDT perché l'ordine residuo generato (n. {idOrdineResiduo}) ha già un proprio DDT. Eliminare prima quello.");
            }

            new DdtRigheRepository().DeleteByIdDdt(id, conn, transaction);

            using (OleDbCommand cmd = new("DELETE FROM DDT_Testata WHERE ID = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", id);
                cmd.ExecuteNonQuery();
            }

            if (idOrdineResiduo.HasValue)
            {
                using (OleDbCommand cmd = new("DELETE FROM Ordini_clienti_righe WHERE ID_testata = ?;", conn, transaction))
                {
                    cmd.Parameters.AddWithValue("?", idOrdineResiduo.Value);
                    cmd.ExecuteNonQuery();
                }
                using (OleDbCommand cmd = new("DELETE FROM Ordini_clienti_testata WHERE ID = ?;", conn, transaction))
                {
                    cmd.Parameters.AddWithValue("?", idOrdineResiduo.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            using (OleDbCommand cmd = new("UPDATE Ordini_clienti_testata SET Bloccato = False WHERE ID = ?;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("?", idOrdine);
                cmd.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nell'eliminazione del DDT con ID {id}: {ex.Message}", ex);
        }
    }
}

