using System;
using System.IO;
using System.Text;

namespace HotelReservation.Data.Logs
{
    public static class LogService
    {
        private static readonly object verrou = new object();

        private static readonly string dossierLogs =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "HotelReservation",
                "Logs");

        private static void Ecrire(
            string niveau, string message)
        {
            try
            {
                lock (verrou)
                {
                    Directory.CreateDirectory(dossierLogs);

                    string fichier = Path.Combine(
                        dossierLogs,
                        $"log_{DateTime.Now:yyyy-MM-dd}.txt");

                    message = message
                        .Replace("\r", " ")
                        .Replace("\n", " ");

                    string ligne =
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
                        $"[{niveau}] {message}";

                    File.AppendAllText(
                        fichier,
                        ligne + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Erreur de journalisation : " + ex.Message);
            }
        }

        public static void Info(string message)
        {
            Ecrire("INFO", message);
        }

        public static void Warning(string message)
        {
            Ecrire("WARNING", message);
        }

        public static void Error(string message)
        {
            Ecrire("ERROR", message);
        }

        public static string GetDossierLogs()
        {
            return dossierLogs;
        }
    }
}