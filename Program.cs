namespace MioGestionaleAccess;

using MioGestionaleAccess.Forms.Principale;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        
        try
        {
            Application.Run(new Form_Principale());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Errore critico all'avvio:\n\n{ex.Message}\n\n{ex.StackTrace}", 
                "ERRORE APPLICAZIONE", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Error);
            throw;
        }
    }    
}
