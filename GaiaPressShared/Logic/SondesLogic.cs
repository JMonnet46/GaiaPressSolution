using GaiaPressShared.Models;
using GaiaPressShared.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace GaiaPressShared.Logic
{
    /// <summary>
    /// Logique métier pour la gestion des sondes (Probes).
    /// </summary>
    public class SondesLogic : ControllerBase
    {
        private readonly SondeService _sondeService;

        /// <summary>
        /// Initialise une nouvelle instance de SondeLogic.
        /// </summary>
        /// <param name="sondeService">Service pour les sondes.</param>
        public SondesLogic(SondeService sondeService)
        {
            _sondeService = sondeService;
        }

        /// <summary>
        /// Récupère toutes les sondes.
        /// </summary>
        /// <returns>Liste de toutes les sondes.</returns>
        public IActionResult GetAllProbes()
        {
            try
            {
                var probes = _sondeService.GetAllSondes();
                return Ok(probes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération des sondes : {ex.Message}" });
            }
        }

        /// <summary>
        /// Récupère une sonde par sa référence.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde.</param>
        /// <returns>Sonde correspondante ou NotFound.</returns>
        public IActionResult GetProbeByRef(string refProbe)
        {
            try
            {
                var probe = _sondeService.GetSondeByRef(refProbe);
                if (probe == null)
                {
                    return NotFound(new { Message = $"Sonde avec la référence {refProbe} introuvable." });
                }
                return Ok(probe);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la récupération de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Ajoute une nouvelle sonde.
        /// </summary>
        /// <param name="probe">Sonde à ajouter.</param>
        /// <returns>Sonde ajoutée ou BadRequest en cas d'erreur.</returns>
        public IActionResult AddProbe(Sonde probe)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(probe.RefSonde))
                {
                    return BadRequest(new { Message = "La référence de la sonde ne peut pas être vide." });
                }

                if (_sondeService.GetSondeByRef(probe.RefSonde) != null)
                {
                    return BadRequest(new { Message = $"Une sonde avec la référence {probe.RefSonde} existe déjà." });
                }

                _sondeService.AddSonde(probe);
                return CreatedAtAction(nameof(GetProbeByRef), new { refProbe = probe.RefSonde }, probe);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de l'ajout de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Met à jour une sonde.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde à mettre à jour.</param>
        /// <param name="probe">Sonde avec les nouvelles valeurs.</param>
        /// <returns>Ok si la mise à jour a réussi, NotFound ou BadRequest sinon.</returns>
        public IActionResult UpdateProbe(string refProbe, Sonde probe)
        {
            try
            {
                if (_sondeService.GetSondeByRef(refProbe) == null)
                {
                    return NotFound(new { Message = $"Sonde avec la référence {refProbe} introuvable." });
                }

                probe.RefSonde = refProbe; // empêche le changement de clé
                _sondeService.UpdateSonde(probe);
                return Ok(new { Message = "Sonde mise à jour avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la mise à jour de la sonde : {ex.Message}" });
            }
        }

        /// <summary>
        /// Supprime une sonde par sa référence.
        /// </summary>
        /// <param name="refProbe">Référence de la sonde à supprimer.</param>
        /// <returns>Ok si la suppression a réussi, NotFound sinon.</returns>
        public IActionResult DeleteProbe(string refProbe)
        {
            try
            {
                if (_sondeService.GetSondeByRef(refProbe) == null)
                {
                    return NotFound(new { Message = $"Sonde avec la référence {refProbe} introuvable." });
                }

                _sondeService.DeleteSonde(refProbe);
                return Ok(new { Message = $"Sonde {refProbe} supprimée avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = $"Erreur lors de la suppression de la sonde : {ex.Message}" });
            }
        }
    }
}