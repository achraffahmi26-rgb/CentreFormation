using CentreFormation.Models;

namespace CentreFormation.Interfaces;

public interface Icentre
{
    Task AjouterStagiaireAsync(Stagiaire stagiaire, CancellationToken cancellationToken = default);

    Task AjouterFormateurAsync(Formateur formateur, CancellationToken cancellationToken = default);

    Task AjouterFormationAsync(Formation formation, CancellationToken cancellationToken = default);

    Task InscrireStagiaireAsync(
        int stagiaireId,
        int formationId,
        CancellationToken cancellationToken = default);
}
