using GaiaPressShared.Models;

namespace GaiaPressShared.Interfaces;

public interface ISondeService
{
    // Sondes
    void AddSonde(Sonde nouvelleSonde);
    Sonde? GetSondeByRef(string refSonde);
    void UpdateSonde(Sonde nouvelleSonde);
    void DeleteSonde(string refSonde);

    // Essais d'expansion
    void AddEssaiExpansion(Essai_Expansion nouvelEssai);
    Essai_Expansion? GetEssaiExpansionByRef(string refEssai);
    void UpDateEssaiExpansion(Essai_Expansion nouvelEssai);
}