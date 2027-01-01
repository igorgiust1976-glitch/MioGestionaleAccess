namespace MioGestionaleAccess.Repositories;

using System.Data;
using System.Data.OleDb;
using MioGestionaleAccess.Services;

/// <summary>
/// Repository per la gestione delle righe dei documenti di trasporto (DDT_Righe)
/// </summary>
public class DdtRigheRepository
{
    /// <summary>
    /// Recupera le righe di un DDT, con la descrizione dell'articolo
    /// </summary>
    public DataTable GetByIdDdt(int idDdt)
    {
        try
        {
            using OleDbConnection conn = new(DatabaseManager.ConnectionString);
            string query = @"SELECT DDT_Righe.*, Articoli.Descrizione
                            FROM DDT_Righe
                            LEFT JOIN Articoli ON DDT_Righe.ID_articolo = Articoli.ID
                            WHERE DDT_Righe.ID_DDT = ?
                            ORDER BY DDT_Righe.Numero_riga;";
            OleDbDataAdapter adapter = new(query, conn);
            adapter.SelectCommand.Parameters.AddWithValue("?", idDdt);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception($"Errore nel caricamento delle righe del DDT {idDdt}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Inserisce le righe del DDT nella transazione indicata, numerandole progressivamente
    /// </summary>
    public void Inserisci(int idDdt, IEnumerable<(int IdOrdineRiga, int IdArticolo, int QuantitaInviata)> righe, OleDbConnection conn, OleDbTransaction transaction)
    {
        int numeroRiga = 1;
        foreach (var riga in righe)
        {
            using OleDbCommand cmd = new(
                "INSERT INTO DDT_Righe (ID_DDT, ID_Ordine_riga, Numero_riga, ID_articolo, Quantita_inviata) VALUES (?, ?, ?, ?, ?);",
                conn, transaction);
            cmd.Parameters.AddWithValue("?", idDdt);
            cmd.Parameters.AddWithValue("?", riga.IdOrdineRiga);
            cmd.Parameters.AddWithValue("?", numeroRiga++);
            cmd.Parameters.AddWithValue("?", riga.IdArticolo);
            cmd.Parameters.AddWithValue("?", riga.QuantitaInviata);
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Elimina tutte le righe di un DDT nella transazione indicata
    /// </summary>
    public void DeleteByIdDdt(int idDdt, OleDbConnection conn, OleDbTransaction transaction)
    {
        using OleDbCommand cmd = new("DELETE FROM DDT_Righe WHERE ID_DDT = ?;", conn, transaction);
        cmd.Parameters.AddWithValue("?", idDdt);
        cmd.ExecuteNonQuery();
    }
}
