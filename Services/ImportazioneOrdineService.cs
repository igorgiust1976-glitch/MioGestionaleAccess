namespace MioGestionaleAccess.Services;

using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>
/// Una riga letta da un file di importazione ordine, con la descrizione dell'articolo
/// così come scritta nel file
/// </summary>
public record RigaOrdineImportata(string DescrizioneArticolo, int Quantita);

/// <summary>
/// Dati di testata e righe letti da un file di importazione ordine
/// </summary>
public record OrdineImportato(string Cliente, DateTime DataOrdine, IReadOnlyList<RigaOrdineImportata> Righe);

/// <summary>
/// Analizza i file di testo con cui vengono importati gli ordini clienti.
/// Formato atteso:
/// CLIENTE: nome cliente  DATA: gg/mm/aaaa
/// ARTICOLO: descrizione | QUANTITA: numero |
/// </summary>
public static class ImportazioneOrdineService
{
    private static readonly Regex regexTestata = new(
        @"CLIENTE\s*:\s*(?<cliente>.+?)\s*DATA\s*:\s*(?<data>\d{1,2}/\d{1,2}/\d{4})",
        RegexOptions.IgnoreCase);

    private static readonly Regex regexRiga = new(
        @"ARTICOLO\s*:\s*(?<articolo>.+?)\s*\|\s*QUANTITA\s*:\s*(?<quantita>\d+)\s*\|",
        RegexOptions.IgnoreCase);

    /// <summary>
    /// Legge ed interpreta il file di importazione dell'ordine
    /// </summary>
    public static OrdineImportato Analizza(string percorsoFile)
    {
        string contenuto = File.ReadAllText(percorsoFile);

        Match testata = regexTestata.Match(contenuto);
        if (!testata.Success)
            throw new FormatException("Non è stata trovata la riga di testata (CLIENTE: ... DATA: gg/mm/aaaa).");

        if (!DateTime.TryParseExact(testata.Groups["data"].Value, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataOrdine))
            throw new FormatException($"Data ordine non valida: \"{testata.Groups["data"].Value}\".");

        List<RigaOrdineImportata> righe = [];
        foreach (Match riga in regexRiga.Matches(contenuto))
        {
            if (int.TryParse(riga.Groups["quantita"].Value, out int quantita) && quantita > 0)
                righe.Add(new RigaOrdineImportata(riga.Groups["articolo"].Value.Trim(), quantita));
        }

        if (righe.Count == 0)
            throw new FormatException("Non è stata trovata nessuna riga articolo valida (ARTICOLO: ... | QUANTITA: ... |).");

        return new OrdineImportato(testata.Groups["cliente"].Value.Trim(), dataOrdine, righe);
    }

    /// <summary>
    /// Cerca nella tabella degli articoli la descrizione più simile a quella indicata:
    /// corrispondenza esatta (senza distinzione di maiuscole) se presente, altrimenti la voce
    /// con la minima distanza di Levenshtein
    /// </summary>
    public static DataRow? TrovaArticoloPiuSimile(DataTable articoli, string descrizioneCercata)
    {
        if (articoli.Rows.Count == 0)
            return null;

        DataRow? corrispondenzaEsatta = articoli.AsEnumerable()
            .FirstOrDefault(riga => string.Equals(riga.Field<string>("Descrizione")?.Trim(), descrizioneCercata, StringComparison.OrdinalIgnoreCase));
        if (corrispondenzaEsatta != null)
            return corrispondenzaEsatta;

        return articoli.AsEnumerable()
            .OrderByDescending(riga => Similarita(descrizioneCercata, riga.Field<string>("Descrizione") ?? ""))
            .First();
    }

    /// <summary>
    /// Similarità normalizzata fra 0 (nessuna relazione) e 1 (uguali) basata sulla distanza di Levenshtein
    /// </summary>
    public static double Similarita(string testoA, string testoB)
    {
        testoA = testoA.Trim().ToLowerInvariant();
        testoB = testoB.Trim().ToLowerInvariant();

        int lunghezzaMax = Math.Max(testoA.Length, testoB.Length);
        return lunghezzaMax == 0 ? 1 : 1.0 - (double)DistanzaLevenshtein(testoA, testoB) / lunghezzaMax;
    }

    private static int DistanzaLevenshtein(string a, string b)
    {
        int[,] distanze = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++)
            distanze[i, 0] = i;
        for (int j = 0; j <= b.Length; j++)
            distanze[0, j] = j;

        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                int costoSostituzione = a[i - 1] == b[j - 1] ? 0 : 1;
                distanze[i, j] = Math.Min(
                    Math.Min(distanze[i - 1, j] + 1, distanze[i, j - 1] + 1),
                    distanze[i - 1, j - 1] + costoSostituzione);
            }
        }

        return distanze[a.Length, b.Length];
    }
}
