using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using GaiaPressBlazorWebAPP.Models;
using GaiaPressBlazorWebAPP.Services;
using GaiaPressBlazorWebAPP.Interfaces;
using GaiaPressCoreV17.Data;
using GaiaPressCoreV17.Models;

namespace GaiaPressBlazorWebAPP.Components.Pages;

public partial class ProbePage
{
    [Parameter] public string RefForage { get; set; } = "";
    [Parameter] public string RefEssai { get; set; } = "";

    private string NomEssai = "";
    private string ClassePrecision = "C";
    private double PrecisionPression;
    private double PrecisionVolume;
    private Essai_Forage? essaiBD;
    private string? MessageErreur, MessageSucces;
    private bool ModeModif = false;

    private List<GaiaPressCoreV17.Models.Sonde> Sondes = new();
    private List<Essai_Resistance> EssaisResistance = new();
    private List<Essai_Expansion> EssaisExpansion = new();
    private string? RefSondeChoisie, RefResistanceChoisie, RefExpansionChoisie;
    private Essai_Resistance? Resistance;
    private Essai_Expansion? Expansion;
    private float PrecisVolSonde;

    private GaiaPressCoreV17.Models.Sonde? SondeCourante
        => Sondes.FirstOrDefault(s => s.RefSonde == RefSondeChoisie);

    // The Probe.TypeSonde column is an integer; keep the four dropdown choices explicit.
    private const int ValeurSoupleTypeE = 0;
    private const int ValeurSoupleTypeG = 1;
    private const int ValeurTubeFenduCourte = 2;
    private const int ValeurTubeFenduLongue = 3;

    private int TypeSondeChoisi
    {
        get => SondeCourante?.TypeSonde ?? ValeurSoupleTypeE;
        set
        {
            if (SondeCourante is not null)
                SondeCourante.TypeSonde = value;
        }
    }

    private bool EstFrancais => Loc.CurrentLanguage == "fr-FR" || Loc.CurrentLanguage == "fr";
    private string T(string fr, string en) => EstFrancais ? fr : en;
    private static string Fmt(double? v) => v?.ToString("G7") ?? "";
    private static string Fmt(float? v) => v?.ToString("G7") ?? "";
    private void OnLanguageChanged() => _ = InvokeAsync(StateHasChanged);
    public void Dispose() => Loc.LanguageChanged -= OnLanguageChanged;
    protected override void OnInitialized() => Loc.LanguageChanged += OnLanguageChanged;

    protected override async Task OnParametersSetAsync()
    {
        MessageErreur = null;
        essaiBD = await TestService.GetEssaiByRefAsync(RefEssai);
        if (essaiBD is null)
        {
            MessageErreur = $"Essai {RefEssai} introuvable.";
            return;
        }

        NomEssai = essaiBD.nomEssai ?? "";
        ClassePrecision = essaiBD.ClassPrecis switch { 1 => "A", 2 => "B", _ => "C" };
        PrecisionPression = essaiBD.PrecisPression ?? 0;
        PrecisionVolume = essaiBD.PrecisVolume ?? 0;
        PrecisVolSonde = essaiBD.PrecisVolSonde;

        await using var db = await DbFactory.CreateDbContextAsync();
        Sondes = await db.Set<GaiaPressCoreV17.Models.Sonde>().AsNoTracking().ToListAsync();

        // Initialiser RefSondeChoisie avec la sonde liée à l'essai
        RefSondeChoisie = essaiBD.refSonde;
        if (!string.IsNullOrWhiteSpace(RefSondeChoisie))
        {
            // Vérifier si la sonde est déjà dans la liste Sondes
            if (!Sondes.Any(s => s.RefSonde == RefSondeChoisie))
            {
                // Si non, la charger explicitement
                var sondeLiee = await db.Set<GaiaPressCoreV17.Models.Sonde>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.RefSonde == RefSondeChoisie);
                if (sondeLiee is not null)
                {
                    Sondes.Add(sondeLiee);
                }
                else
                {
                    MessageErreur = $"Sonde {RefSondeChoisie} liée à l'essai introuvable.";
                }
            }
        }

        RefResistanceChoisie = essaiBD.refEssaiResistancePropre;
        RefExpansionChoisie = essaiBD.refEssaiExpansionPropre;

        await ChargerCalibrations();

        // Forcer l'affichage des données de la sonde après le chargement
        StateHasChanged();
    }

    private async Task ChargerCalibrations()
    {
        await using var db = await DbFactory.CreateDbContextAsync();
        EssaisResistance = string.IsNullOrEmpty(RefSondeChoisie) ? new()
            : await db.Set<Essai_Resistance>().AsNoTracking().Where(r => r.RefSonde == RefSondeChoisie).ToListAsync();
        EssaisExpansion = string.IsNullOrEmpty(RefSondeChoisie) ? new()
            : await db.Set<Essai_Expansion>().AsNoTracking().Where(x => x.RefSonde == RefSondeChoisie).ToListAsync();
        Resistance = EssaisResistance.FirstOrDefault(r => r.RefEssai == RefResistanceChoisie);
        Expansion = EssaisExpansion.FirstOrDefault(x => x.RefEssai == RefExpansionChoisie);
    }

    private async Task OnSondeChanged()
    {
        RefResistanceChoisie = RefExpansionChoisie = null;
        await ChargerCalibrations();
        StateHasChanged();
    }

    private async Task AjouterNouvelleSonde()
    {
        MessageErreur = MessageSucces = null;
        try
        {
            await using var db = await DbFactory.CreateDbContextAsync();
            var numero = 1;
            string reference;
            do
            {
                reference = $"RefSonde {numero++}";
            }
            while (Sondes.Any(s => s.RefSonde == reference) ||
                   await db.Set<GaiaPressCoreV17.Models.Sonde>()
                       .AnyAsync(s => s.RefSonde == reference));

            var nouvelleSonde = new GaiaPressCoreV17.Models.Sonde
            {
                RefSonde = reference,
                TypeSonde = ValeurSoupleTypeE,
                ClassPrecis = 3
            };

            db.Set<GaiaPressCoreV17.Models.Sonde>().Add(nouvelleSonde);
            await db.SaveChangesAsync();

            Sondes.Add(nouvelleSonde);
            RefSondeChoisie = reference;
            RefResistanceChoisie = RefExpansionChoisie = null;
            ModeModif = true;
            await ChargerCalibrations();
            MessageSucces = $"{T("Sonde créée", "Probe created")}: {reference}.";
            StateHasChanged();
        }
        catch (Exception ex)
        {
            MessageErreur = $"{T("Échec de la création de la sonde", "Could not create the probe")}: {ex.Message}";
        }
    }

    private async Task EnregistrerSonde()
    {
        MessageErreur = MessageSucces = null;
        if (SondeCourante is null)
        {
            ModeModif = false;
            return;
        }

        try
        {
            await using var db = await DbFactory.CreateDbContextAsync();
            var sondeEnBase = await db.Set<GaiaPressCoreV17.Models.Sonde>()
                .FirstOrDefaultAsync(s => s.RefSonde == SondeCourante.RefSonde);
            if (sondeEnBase is null)
            {
                MessageErreur = $"{T("Sonde introuvable en base", "Probe not found in database")}: {SondeCourante.RefSonde}.";
                return;
            }

            sondeEnBase.TypeSonde = SondeCourante.TypeSonde;
            sondeEnBase.Ds = SondeCourante.Ds;
            sondeEnBase.Lg = SondeCourante.Lg;
            sondeEnBase.Ls = SondeCourante.Ls;
            sondeEnBase.lt = SondeCourante.lt;
            sondeEnBase.Vs = SondeCourante.Vs;
            sondeEnBase.EpMembraneMesure = SondeCourante.EpMembraneMesure;
            sondeEnBase.EpMembraneGarde = SondeCourante.EpMembraneGarde;
            sondeEnBase.Pm = SondeCourante.Pm;
            await db.SaveChangesAsync();

            // Persiste l'association de la sonde à l'essai
            if (essaiBD is not null)
            {
                essaiBD.refSonde = RefSondeChoisie;
                essaiBD.refEssaiResistancePropre = RefResistanceChoisie;
                essaiBD.refEssaiExpansionPropre = RefExpansionChoisie;
                essaiBD.PrecisPression = (float)PrecisionPression;
                essaiBD.PrecisVolume = (float)PrecisionVolume;
                essaiBD.PrecisVolSonde = (float)PrecisVolSonde;
                essaiBD.ClassPrecis = ClassePrecision switch { "A" => 1, "B" => 2, _ => 3 };
                await TestService.UpdateEssaiAsync(essaiBD);
            }
            ModeModif = false;
            MessageSucces = T("Sonde enregistrée.", "Probe saved.");
            StateHasChanged();
        }
        catch (Exception ex)
        {
            MessageErreur = $"{T("Échec de l'enregistrement de la sonde", "Could not save the probe")}: {ex.Message}";
        }
    }

    private void OnResistanceChanged() => Resistance = EssaisResistance.FirstOrDefault(r => r.RefEssai == RefResistanceChoisie);
    private void OnExpansionChanged() => Expansion = EssaisExpansion.FirstOrDefault(x => x.RefEssai == RefExpansionChoisie);

    private void ModifierSonde() => ModeModif = true;
    private async Task AnnulerModif()
    {
        ModeModif = false;
        await OnParametersSetAsync();
    }

    private void AccederSonde()
    {
        if (!string.IsNullOrWhiteSpace(RefSondeChoisie))
            Navigation.NavigateTo($"/Sonde/{Uri.EscapeDataString(RefSondeChoisie)}");
    }

    private void Fermer() => Navigation.NavigateTo($"/TestList/{RefForage}");

    private async Task EnregistrerEssai()
    {
        MessageErreur = MessageSucces = null;
        if (essaiBD is null) return;
        try
        {
            essaiBD.refSonde = RefSondeChoisie;
            essaiBD.refEssaiResistancePropre = RefResistanceChoisie;
            essaiBD.refEssaiExpansionPropre = RefExpansionChoisie;
            essaiBD.PrecisPression = (float)PrecisionPression;
            essaiBD.PrecisVolume = (float)PrecisionVolume;
            essaiBD.PrecisVolSonde = (float)PrecisVolSonde;
            essaiBD.ClassPrecis = ClassePrecision switch { "A" => 1, "B" => 2, _ => 3 };
            await TestService.UpdateEssaiAsync(essaiBD);
            MessageSucces = $"Essai {essaiBD.RefEssai} enregistré.";
            ModeModif = false;
            StateHasChanged();
        }
        catch (Exception ex)
        {
            MessageErreur = $"Échec de l'enregistrement : {ex.Message}";
        }
    }
}