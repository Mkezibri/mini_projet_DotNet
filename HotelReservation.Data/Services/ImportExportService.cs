using ClosedXML.Excel;
using HotelReservation.Core.Models;
using System.Globalization;

namespace HotelReservation.Data.Services;

public class ImportExportService
{
    private readonly string exportDirectory;

    public ImportExportService(string exportDirectory = "Exports")
    {
        this.exportDirectory = exportDirectory;
        if (!Directory.Exists(exportDirectory))
        {
            Directory.CreateDirectory(exportDirectory);
        }
    }

    // Export Clients vers Excel
    public async Task<string> ExportClientsToExcelAsync(List<Client> clients)
    {
        string fileName = Path.Combine(exportDirectory, $"Clients_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

        await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Clients");

            worksheet.Cell(1, 1).Value = "ID Client";
            worksheet.Cell(1, 2).Value = "Nom";
            worksheet.Cell(1, 3).Value = "Prénom";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "Téléphone";
            worksheet.Cell(1, 6).Value = "Adresse";
            worksheet.Cell(1, 7).Value = "Date Inscription";

            worksheet.Range(1, 1, 1, 7).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 7).Style.Fill.BackgroundColor = XLColor.LightGray;

            for (int i = 0; i < clients.Count; i++)
            {
                var client = clients[i];
                worksheet.Cell(i + 2, 1).Value = client.IdClient;
                worksheet.Cell(i + 2, 2).Value = client.Nom;
                worksheet.Cell(i + 2, 3).Value = client.Prenom;
                worksheet.Cell(i + 2, 4).Value = client.Email;
                worksheet.Cell(i + 2, 5).Value = client.Telephone;
                worksheet.Cell(i + 2, 6).Value = client.Adresse;
                worksheet.Cell(i + 2, 7).Value = client.DateInscription.ToString("dd/MM/yyyy");
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(fileName);
        });

        return fileName;
    }

    // Export Chambres vers Excel
    public async Task<string> ExportChambresToExcelAsync(List<Chambre> chambres)
    {
        string fileName = Path.Combine(exportDirectory, $"Chambres_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

        await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Chambres");

            worksheet.Cell(1, 1).Value = "ID Chambre";
            worksheet.Cell(1, 2).Value = "Numéro";
            worksheet.Cell(1, 3).Value = "ID Type";
            worksheet.Cell(1, 4).Value = "Étage";
            worksheet.Cell(1, 5).Value = "Statut";

            worksheet.Range(1, 1, 1, 5).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

            for (int i = 0; i < chambres.Count; i++)
            {
                var chambre = chambres[i];
                worksheet.Cell(i + 2, 1).Value = chambre.IdChambre;
                worksheet.Cell(i + 2, 2).Value = chambre.Numero;
                worksheet.Cell(i + 2, 3).Value = chambre.IdType;
                worksheet.Cell(i + 2, 4).Value = chambre.Etage;
                worksheet.Cell(i + 2, 5).Value = chambre.Statut.ToString();
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(fileName);
        });

        return fileName;
    }

    // Export Réservations vers Excel
    public async Task<string> ExportReservationsToExcelAsync(List<Reservation> reservations)
    {
        string fileName = Path.Combine(exportDirectory, $"Reservations_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

        await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Réservations");

            worksheet.Cell(1, 1).Value = "ID Réservation";
            worksheet.Cell(1, 2).Value = "ID Client";
            worksheet.Cell(1, 3).Value = "ID Chambre";
            worksheet.Cell(1, 4).Value = "Date Réservation";
            worksheet.Cell(1, 5).Value = "Date Arrivée";
            worksheet.Cell(1, 6).Value = "Date Départ";
            worksheet.Cell(1, 7).Value = "Personnes";
            worksheet.Cell(1, 8).Value = "Montant Total";
            worksheet.Cell(1, 9).Value = "Statut";

            worksheet.Range(1, 1, 1, 9).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 9).Style.Fill.BackgroundColor = XLColor.LightGray;

            for (int i = 0; i < reservations.Count; i++)
            {
                var res = reservations[i];
                worksheet.Cell(i + 2, 1).Value = res.IdReservation;
                worksheet.Cell(i + 2, 2).Value = res.IdClient;
                worksheet.Cell(i + 2, 3).Value = res.IdChambre;
                worksheet.Cell(i + 2, 4).Value = res.DateReservation.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cell(i + 2, 5).Value = res.DateArrivee.ToString("dd/MM/yyyy");
                worksheet.Cell(i + 2, 6).Value = res.DateDepart.ToString("dd/MM/yyyy");
                worksheet.Cell(i + 2, 7).Value = res.NombrePersonnes;
                worksheet.Cell(i + 2, 8).Value = res.MontantTotal.ToString("0.00");
                worksheet.Cell(i + 2, 9).Value = res.Statut.ToString();
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(fileName);
        });

        return fileName;
    }

    // Export vers CSV
    public async Task<string> ExportToCsvAsync<T>(List<T> data, string fileName)
    {
        string filePath = Path.Combine(exportDirectory, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        await Task.Run(() =>
        {
            var properties = typeof(T).GetProperties();
            using var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8);

            // En-têtes
            writer.WriteLine(string.Join(",", properties.Select(p => $"\"{p.Name}\"")));

            // Données
            foreach (var item in data)
            {
                var values = properties.Select(p =>
                {
                    var value = p.GetValue(item);
                    return value?.ToString()?.Replace("\"", "\"\"") ?? "";
                });
                writer.WriteLine(string.Join(",", values.Select(v => $"\"{v}\"")));
            }
        });

        return filePath;
    }

    // Import Clients depuis CSV
    public async Task<List<Client>> ImportClientsFromCsvAsync(string filePath)
    {
        var clients = new List<Client>();

        await Task.Run(() =>
        {
            var lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++) // Skip header
            {
                var values = lines[i].Split(',').Select(v => v.Trim('"')).ToArray();
                if (values.Length >= 5)
                {
                    clients.Add(new Client
                    {
                        Nom = values[1],
                        Prenom = values[2],
                        Email = values[3],
                        Telephone = values[4],
                        Adresse = values.Length > 5 ? values[5] : ""
                    });
                }
            }
        });

        return clients;
    }

    // Ouvrir le dossier d'export
    public void OpenExportDirectory()
    {
        if (Directory.Exists(exportDirectory))
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = exportDirectory,
                UseShellExecute = true
            });
        }
    }
}
