using System;
using System.Data.SqlClient;
using System.IO;

namespace FixSteps.Helpers
{
    public static class Errors
    {
        public static string Friendly(Exception error)
        {
            if (error is ValidationException || error is UnauthorizedAccessException) return error.Message;
            var sql = error as SqlException;
            if (sql != null)
            {
                if (sql.Number == 2601 || sql.Number == 2627) return "This record already exists. Check the phone number or IMEI.";
                if (sql.Number == 547) return "This change conflicts with linked records or a database rule. Keep records that have repair history.";
            }
            try
            {
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FixSteps");
                Directory.CreateDirectory(folder);
                // Avoid storing customer input, passwords or connection strings in logs.
                File.AppendAllText(Path.Combine(folder, "errors.log"), DateTime.UtcNow.ToString("o") + " " + error.GetType().Name + " " + (sql == null ? "" : sql.Number.ToString()) + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return "The operation could not finish. Check the SQL Server connection and try again. No success has been recorded.";
        }
    }
}
