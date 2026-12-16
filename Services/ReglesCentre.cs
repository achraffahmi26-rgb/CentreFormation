using CentreFormation.Data;
using CentreFormation.Models;
using Microsoft.EntityFrameworkCore;

namespace CentreFormation.Services;

/// <summary>
/// Règles métier partagées par les pages d'ajout et de modification,
/// pour appliquer exactement les mêmes contrôles des deux côtés.
/// Chaque erreur est rendue avec la clé du champ concerné (ou une clé vide
/// pour une erreur générale) afin que la page l'affiche au bon endroit.
/// </summary>
public static class ReglesCentre
{
    public static async Task<IReadOnlyList<(string Cle, string Message)>> ValiderFormationAsync(
        ApplicationDbContext context,
        Formation formation,
        int? formationExistanteId = null,
        CancellationToken cancellationToken = default)
    {
        var erreurs = new List<(string, string)>();

        var salle = await context.Salles.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == formation.SalleId, cancellationToken);
        if (salle is null)
        {
            erreurs.Add(("Formation.SalleId", "Sélectionnez une salle existante."));
        }
        else
        {
            // Garder la salle actuelle d'une formation reste permis même si elle
            // est devenue indisponible ; en choisir une nouvelle indisponible ne l'est pas.
            var salleActuelleId = formationExistanteId is int id
                ? await context.Formations.AsNoTracking()
                    .Where(item => item.Id == id)
                    .Select(item => (int?)item.SalleId)
                    .FirstOrDefaultAsync(cancellationToken)
                : null;
            if (!salle.Disponibilite && salleActuelleId != salle.Id)
                erreurs.Add(("Formation.SalleId", "Cette salle est indisponible, choisissez-en une autre."));
        }

        if (formation.FormateurId is null)
        {
            erreurs.Add(("Formation.FormateurId", "Sélectionnez le formateur de cette formation."));
        }
        else if (!await context.Formateurs.AnyAsync(
                     formateur => formateur.Id == formation.FormateurId, cancellationToken))
        {
            erreurs.Add(("Formation.FormateurId", "Sélectionnez un formateur existant."));
        }

        if (salle is not null && formation.DateFin >= formation.DateDebut)
        {
            var conflit = await context.Formations.AsNoTracking()
                .Where(item => item.SalleId == formation.SalleId
                               && (formationExistanteId == null || item.Id != formationExistanteId)
                               && item.DateDebut <= formation.DateFin
                               && formation.DateDebut <= item.DateFin)
                .OrderBy(item => item.DateDebut)
                .Select(item => new { item.Intitule, item.DateDebut, item.DateFin })
                .FirstOrDefaultAsync(cancellationToken);
            if (conflit is not null)
            {
                erreurs.Add(("Formation.SalleId",
                    $"La salle est déjà occupée par « {conflit.Intitule} » " +
                    $"du {conflit.DateDebut:dd/MM/yyyy} au {conflit.DateFin:dd/MM/yyyy}."));
            }

            if (formationExistanteId is int existanteId)
            {
                var confirmees = await context.Inscriptions.CountAsync(
                    inscription => inscription.FormationId == existanteId
                                   && inscription.Statut == StatutsInscription.Confirmee,
                    cancellationToken);
                if (confirmees > salle.Capacite)
                {
                    erreurs.Add(("Formation.SalleId",
                        $"Cette salle compte {salle.Capacite} places alors que {confirmees} " +
                        "inscriptions sont déjà confirmées pour cette formation."));
                }
            }
        }

        return erreurs;
    }

    public static async Task<IReadOnlyList<(string Cle, string Message)>> ValiderInscriptionAsync(
        ApplicationDbContext context,
        int stagiaireId,
        int formationId,
        string statut,
        int? inscriptionExistanteId = null,
        CancellationToken cancellationToken = default)
    {
        var erreurs = new List<(string, string)>();

        if (!StatutsInscription.Tous.Contains(statut, StringComparer.Ordinal))
            erreurs.Add(("Inscription.Statut", "Sélectionnez un statut valide."));

        // Une inscription annulée ne bloque pas une réinscription.
        if (statut != StatutsInscription.Annulee
            && await context.Inscriptions.AnyAsync(inscription =>
                inscription.StagiaireId == stagiaireId
                && inscription.FormationId == formationId
                && inscription.Statut != StatutsInscription.Annulee
                && (inscriptionExistanteId == null || inscription.Id != inscriptionExistanteId),
                cancellationToken))
        {
            erreurs.Add((string.Empty, "Ce stagiaire a déjà une inscription active à cette formation."));
        }

        if (statut == StatutsInscription.Confirmee)
        {
            var capacite = await context.Formations.AsNoTracking()
                .Where(formation => formation.Id == formationId)
                .Select(formation => (int?)formation.Salle.Capacite)
                .FirstOrDefaultAsync(cancellationToken);
            if (capacite is int places)
            {
                var confirmees = await context.Inscriptions.CountAsync(inscription =>
                    inscription.FormationId == formationId
                    && inscription.Statut == StatutsInscription.Confirmee
                    && (inscriptionExistanteId == null || inscription.Id != inscriptionExistanteId),
                    cancellationToken);
                if (confirmees >= places)
                {
                    erreurs.Add((string.Empty,
                        $"La formation est complète : {places} place(s) confirmée(s) sur {places}. " +
                        "Laissez l'inscription en attente ou choisissez une autre formation."));
                }
            }
        }

        return erreurs;
    }
}
