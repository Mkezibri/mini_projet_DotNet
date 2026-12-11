namespace HotelReservation.Data.Services;

public sealed class GeneratedFileService
{
    private readonly string dossier;

    public GeneratedFileService(string? dossier = null)
    {
        this.dossier = string.IsNullOrWhiteSpace(dossier)
            ? Path.Combine(AppContext.BaseDirectory, "Generated")
            : dossier;
    }

    public async Task<string> EnregistrerAsync(string nomFichier, byte[] contenu, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nomFichier))
            throw new ArgumentException("Le nom du fichier est obligatoire.", nameof(nomFichier));

        Directory.CreateDirectory(dossier);
        string chemin = Path.Combine(dossier, Path.GetFileName(nomFichier));
        await File.WriteAllBytesAsync(chemin, contenu, cancellationToken);
        return chemin;
    }
}
