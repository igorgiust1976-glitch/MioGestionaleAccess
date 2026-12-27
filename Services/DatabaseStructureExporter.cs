using System.Data;
using System.Data.OleDb;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MioGestionaleAccess.Services;

/// <summary>
/// Classe per esportare l'intera struttura del database Access in formato JSON
/// </summary>
public class DatabaseStructureExporter
{
    private readonly string _connectionString;
    private readonly string _exportPath;

    public DatabaseStructureExporter()
    {
        _connectionString = DatabaseManager.ConnectionString;
        _exportPath = Path.Combine(
            Application.StartupPath,
            "DB_Structure_Export.json");
    }

    /// <summary>
    /// Esporta l'intera struttura del database in un file JSON
    /// </summary>
    /// <returns>True se l'esportazione riesce, False altrimenti</returns>
    public bool ExportDatabaseStructure()
    {
        try
        {
            var dbStructure = ReadDatabaseStructure();
            SaveToJsonFile(dbStructure);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore durante l'esportazione: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Legge l'intera struttura del database
    /// </summary>
    private DatabaseStructure ReadDatabaseStructure()
    {
        var structure = new DatabaseStructure
        {
            ExportDate = DateTime.Now,
            DatabasePath = DatabaseManager.DbPath,
            Tables = new List<TableStructure>()
        };

        using (var conn = new OleDbConnection(_connectionString))
        {
            conn.Open();

            // Ottieni la lista di tutte le tabelle
            var tables = conn.GetSchema("Tables");

            foreach (DataRow tableRow in tables.Rows)
            {
                string tableName = tableRow["TABLE_NAME"].ToString();

                // Salta le tabelle di sistema
                if (tableName.StartsWith("MSys"))
                    continue;

                var tableStructure = new TableStructure
                {
                    Name = tableName,
                    Columns = new List<ColumnStructure>(),
                    RowCount = GetTableRowCount(conn, tableName),
                    Indexes = new List<IndexStructure>(),
                    PrimaryKey = GetPrimaryKey(conn, tableName)
                };

                // Leggi le colonne della tabella
                var columns = conn.GetSchema("Columns", new[] { null, null, tableName, null });

                foreach (DataRow columnRow in columns.Rows)
                {
                    var columnStructure = new ColumnStructure
                    {
                        Name = columnRow["COLUMN_NAME"].ToString(),
                        DataType = columnRow["DATA_TYPE"].ToString(),
                        IsNullable = columnRow["IS_NULLABLE"].ToString() == "True",
                        ColumnSize = columnRow["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value
                            ? int.Parse(columnRow["CHARACTER_MAXIMUM_LENGTH"].ToString())
                            : 0,
                        NumericPrecision = columnRow["NUMERIC_PRECISION"] != DBNull.Value
                            ? int.Parse(columnRow["NUMERIC_PRECISION"].ToString())
                            : 0,
                        NumericScale = columnRow["NUMERIC_SCALE"] != DBNull.Value
                            ? int.Parse(columnRow["NUMERIC_SCALE"].ToString())
                            : 0,
                        DefaultValue = columnRow["COLUMN_DEFAULT"]?.ToString() ?? ""
                    };

                    tableStructure.Columns.Add(columnStructure);
                }

                // Leggi gli indici della tabella
                var indexes = conn.GetSchema("Indexes", new[] { null, null, tableName });
                foreach (DataRow indexRow in indexes.Rows)
                {
                    var indexStructure = new IndexStructure
                    {
                        Name = indexRow["INDEX_NAME"].ToString(),
                        ColumnName = indexRow["COLUMN_NAME"].ToString(),
                        IsUnique = (bool)indexRow["UNIQUE"],
                        IsPrimaryKey = (bool)indexRow["PRIMARY_KEY"]
                    };

                    // Evita duplicati
                    if (!tableStructure.Indexes.Any(i => i.Name == indexStructure.Name))
                        tableStructure.Indexes.Add(indexStructure);
                }

                structure.Tables.Add(tableStructure);
            }

            conn.Close();
        }

        return structure;
    }

    /// <summary>
    /// Ottiene il numero di righe di una tabella
    /// </summary>
    private int GetTableRowCount(OleDbConnection conn, string tableName)
    {
        try
        {
            string query = $"SELECT COUNT(*) FROM [{tableName}]";
            using (var cmd = new OleDbCommand(query, conn))
            {
                var result = cmd.ExecuteScalar();
                return result != DBNull.Value ? (int)result : 0;
            }
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Ottiene la chiave primaria di una tabella
    /// </summary>
    private string GetPrimaryKey(OleDbConnection conn, string tableName)
    {
        try
        {
            var indexes = conn.GetSchema("Indexes", new[] { null, null, tableName });

            foreach (DataRow indexRow in indexes.Rows)
            {
                if ((bool)indexRow["PRIMARY_KEY"])
                {
                    return indexRow["COLUMN_NAME"].ToString();
                }
            }

            return "N/A";
        }
        catch
        {
            return "N/A";
        }
    }

    /// <summary>
    /// Salva la struttura del database in un file JSON
    /// </summary>
    private void SaveToJsonFile(DatabaseStructure structure)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        string json = JsonSerializer.Serialize(structure, options);
        File.WriteAllText(_exportPath, json);
        Console.WriteLine($"Esportazione completata: {_exportPath}");
    }

    /// <summary>
    /// Ottiene il percorso del file di esportazione
    /// </summary>
    public string GetExportPath() => _exportPath;

    // ============ CLASSI PER STRUTTURA DATI ============

    /// <summary>
    /// Rappresenta la struttura completa del database
    /// </summary>
    public class DatabaseStructure
    {
        [JsonPropertyName("exportDate")]
        public DateTime ExportDate { get; set; }

        [JsonPropertyName("databasePath")]
        public string DatabasePath { get; set; }

        [JsonPropertyName("tables")]
        public List<TableStructure> Tables { get; set; }

        [JsonPropertyName("tableCount")]
        public int TableCount => Tables?.Count ?? 0;
    }

    /// <summary>
    /// Rappresenta la struttura di una tabella
    /// </summary>
    public class TableStructure
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("rowCount")]
        public int RowCount { get; set; }

        [JsonPropertyName("primaryKey")]
        public string PrimaryKey { get; set; }

        [JsonPropertyName("columnCount")]
        public int ColumnCount => Columns?.Count ?? 0;

        [JsonPropertyName("columns")]
        public List<ColumnStructure> Columns { get; set; }

        [JsonPropertyName("indexes")]
        public List<IndexStructure> Indexes { get; set; }
    }

    /// <summary>
    /// Rappresenta la struttura di una colonna
    /// </summary>
    public class ColumnStructure
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("dataType")]
        public string DataType { get; set; }

        [JsonPropertyName("isNullable")]
        public bool IsNullable { get; set; }

        [JsonPropertyName("columnSize")]
        public int ColumnSize { get; set; }

        [JsonPropertyName("numericPrecision")]
        public int NumericPrecision { get; set; }

        [JsonPropertyName("numericScale")]
        public int NumericScale { get; set; }

        [JsonPropertyName("defaultValue")]
        public string DefaultValue { get; set; }
    }

    /// <summary>
    /// Rappresenta la struttura di un indice
    /// </summary>
    public class IndexStructure
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("columnName")]
        public string ColumnName { get; set; }

        [JsonPropertyName("isUnique")]
        public bool IsUnique { get; set; }

        [JsonPropertyName("isPrimaryKey")]
        public bool IsPrimaryKey { get; set; }
    }
}
