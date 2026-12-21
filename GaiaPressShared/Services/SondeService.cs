using GaiaPressShared.Interfaces;
using GaiaPressShared.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Service pour la gestion des sondes et des essais associés.
    /// </summary>
    public class SondeService : ISondeService
    {
        // ✅ Variable statique pour gérer les événements suspendus
        public static bool EventsSuspendus { get; set; } = false;
        public static DataTable ObjetDataListeSonde { get; } = new DataTable();
        public static DataTable ObjetDataLesEssaisExpansionPropre { get; } = new DataTable();

        //**************************************************************************
        // Gestion des Sondes
        //**************************************************************************

        /// <summary>
        /// Récupère toutes les sondes depuis ObjetDataListeSonde.
        /// </summary>
        /// <returns>Liste de toutes les sondes.</returns>
        public List<Sonde> GetAllSondes()
        {
            var sondes = new List<Sonde>();
            foreach (DataRow row in ObjetDataListeSonde.Rows)
            {
                sondes.Add(new Sonde
                {
                    RefSonde = row["refSonde"] == DBNull.Value ? string.Empty : row["refSonde"].ToString(),
                    TypeSonde = row["typeSonde"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeSonde"]),
                    TypeDeformee = row["typeDeformee"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeDeformee"]),
                    TypeContrainte = row["typeContrainte"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeContrainte"]),
                    Ls = row["ls"] == DBNull.Value ? 0f : Convert.ToSingle(row["ls"]),
                    Lg = row["lg"] == DBNull.Value ? 0f : Convert.ToSingle(row["lg"]),
                    Lt = row["lt"] == DBNull.Value ? 0f : Convert.ToSingle(row["lt"]),
                    LongInjectePompage = row["longInjectPompage"] == DBNull.Value ? 0f : Convert.ToSingle(row["longInjectPompage"]),
                    Vs = row["Vs"] == DBNull.Value ? 0f : Convert.ToSingle(row["Vs"]),
                    Ds = row["ds"] == DBNull.Value ? 0f : Convert.ToSingle(row["ds"]),
                    ClassPrecis = row["ClassPrecis"] == DBNull.Value ? 0 : (int)Convert.ToSingle(row["ClassPrecis"]),
                    EpMembraneGarde = row["epMembraneGarde"] == DBNull.Value ? 0f : Convert.ToSingle(row["epMembraneGarde"]),
                    PrEpMembraneGarde = row["PrEpMembraneGarde"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpMembraneGarde"]),
                    EpMembraneMesure = row["epMembraneMesure"] == DBNull.Value ? 0f : Convert.ToSingle(row["epMembraneMesure"]),
                    PrEpMembraneMesure = row["PrEpMembraneMesure"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpMembraneMesure"]),
                    EpTubeFendu = row["epTubeFendu"] == DBNull.Value ? 0f : Convert.ToSingle(row["epTubeFendu"]),
                    PrEpTubeFendu = row["PrEpTubeFendu"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpTubeFendu"]),
                    EpInitMembrane = row["epaisInitMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["epaisInitMembrane"]),
                    PrEpInitMembrane = row["PrEpaisInitMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpaisInitMembrane"]),
                    PrLong = row["PrLong"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrLong"]),
                    PrDiam = row["PrDiam"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrDiam"]),
                    PrP = row["PrP"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrP"]),
                    PrV = row["PrV"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrV"]),
                    PrPV = row["PrPV"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrPV"]),
                    PrZ = row["PrZ"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrZ"]),
                    Prt = row["PrT"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrT"]),
                    Pm = row["Pm"] == DBNull.Value ? 0f : Convert.ToSingle(row["Pm"])
                });
            }
            return sondes;
        }

        /// <summary>
        /// Ajoute une nouvelle sonde à la DataTable ObjetDataListeSonde.
        /// </summary>
        /// <param name="nouvelleSonde">Sonde à ajouter.</param>
        public void AddSonde(Sonde nouvelleSonde)
        {
            DataRow row = ObjetDataListeSonde.NewRow();
            row["refSonde"] = nouvelleSonde.RefSonde;
            row["typeSonde"] = nouvelleSonde.TypeSonde;
            row["typeDeformee"] = nouvelleSonde.TypeDeformee;
            row["typeContrainte"] = nouvelleSonde.TypeContrainte;
            row["ls"] = nouvelleSonde.Ls;
            row["lg"] = nouvelleSonde.Lg;
            row["lt"] = nouvelleSonde.Lt;
            row["longInjectPompage"] = nouvelleSonde.LongInjectePompage;
            row["Vs"] = nouvelleSonde.Vs;
            row["ds"] = nouvelleSonde.Ds;
            row["ClassPrecis"] = nouvelleSonde.ClassPrecis;
            row["epMembraneGarde"] = nouvelleSonde.EpMembraneGarde;
            row["PrEpMembraneGarde"] = nouvelleSonde.PrEpMembraneGarde;
            row["epMembraneMesure"] = nouvelleSonde.EpMembraneMesure;
            row["PrEpMembraneMesure"] = nouvelleSonde.PrEpMembraneMesure;
            row["epTubeFendu"] = nouvelleSonde.EpTubeFendu;
            row["PrEpTubeFendu"] = nouvelleSonde.PrEpTubeFendu;
            row["epaisInitMembrane"] = nouvelleSonde.EpInitMembrane;
            row["PrEpaisInitMembrane"] = nouvelleSonde.PrEpInitMembrane;
            row["PrLong"] = nouvelleSonde.PrLong;
            row["PrDiam"] = nouvelleSonde.PrDiam;
            row["PrP"] = nouvelleSonde.PrP;
            row["PrV"] = nouvelleSonde.PrV;
            row["PrPV"] = nouvelleSonde.PrPV;
            row["PrZ"] = nouvelleSonde.PrZ;
            row["PrT"] = nouvelleSonde.Prt;
            row["Pm"] = nouvelleSonde.Pm;
            ObjetDataListeSonde.Rows.Add(row);
        }

        /// <summary>
        /// Récupère une sonde par sa référence depuis ObjetDataListeSonde.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde.</param>
        /// <returns>Sonde correspondante ou null.</returns>
        public Sonde GetSondeByRef(string refSonde)
        {
            DataRow[] rows = ObjetDataListeSonde.Select($"refSonde = '{refSonde}'");

            if (rows.Length == 0)
            {
                return null;
            }

            DataRow row = rows[0];
            return new Sonde
            {
                RefSonde = row["refSonde"] == DBNull.Value ? string.Empty : row["refSonde"].ToString(),
                TypeSonde = row["typeSonde"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeSonde"]),
                TypeDeformee = row["typeDeformee"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeDeformee"]),
                TypeContrainte = row["typeContrainte"] == DBNull.Value ? 0 : Convert.ToInt32(row["typeContrainte"]),
                Ls = row["ls"] == DBNull.Value ? 0f : Convert.ToSingle(row["ls"]),
                Lg = row["lg"] == DBNull.Value ? 0f : Convert.ToSingle(row["lg"]),
                Lt = row["lt"] == DBNull.Value ? 0f : Convert.ToSingle(row["lt"]),
                LongInjectePompage = row["longInjectPompage"] == DBNull.Value ? 0f : Convert.ToSingle(row["longInjectPompage"]),
                Vs = row["Vs"] == DBNull.Value ? 0f : Convert.ToSingle(row["Vs"]),
                Ds = row["ds"] == DBNull.Value ? 0f : Convert.ToSingle(row["ds"]),
                ClassPrecis = row["ClassPrecis"] == DBNull.Value ? 0 : (int)Convert.ToSingle(row["ClassPrecis"]),
                EpMembraneGarde = row["epMembraneGarde"] == DBNull.Value ? 0f : Convert.ToSingle(row["epMembraneGarde"]),
                PrEpMembraneGarde = row["PrEpMembraneGarde"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpMembraneGarde"]),
                EpMembraneMesure = row["epMembraneMesure"] == DBNull.Value ? 0f : Convert.ToSingle(row["epMembraneMesure"]),
                PrEpMembraneMesure = row["PrEpMembraneMesure"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpMembraneMesure"]),
                EpTubeFendu = row["epTubeFendu"] == DBNull.Value ? 0f : Convert.ToSingle(row["epTubeFendu"]),
                PrEpTubeFendu = row["PrEpTubeFendu"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpTubeFendu"]),
                EpInitMembrane = row["epaisInitMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["epaisInitMembrane"]),
                PrEpInitMembrane = row["PrEpaisInitMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpaisInitMembrane"]),
                PrLong = row["PrLong"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrLong"]),
                PrDiam = row["PrDiam"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrDiam"]),
                PrP = row["PrP"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrP"]),
                PrV = row["PrV"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrV"]),
                PrPV = row["PrPV"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrPV"]),
                PrZ = row["PrZ"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrZ"]),
                Prt = row["PrT"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrT"]),
                Pm = row["Pm"] == DBNull.Value ? 0f : Convert.ToSingle(row["Pm"])
            };
        }

        /// <summary>
        /// Met à jour une sonde existante dans la DataTable ObjetDataListeSonde.
        /// </summary>
        /// <param name="nouvelleSonde">Sonde avec les nouvelles valeurs.</param>
        public void UpdateSonde(Sonde nouvelleSonde)
        {
            foreach (DataRow row in ObjetDataListeSonde.Rows)
            {
                if (row["refSonde"].ToString() == nouvelleSonde.RefSonde)
                {
                    row["refSonde"] = nouvelleSonde.RefSonde;
                    row["typeSonde"] = nouvelleSonde.TypeSonde;
                    row["typeDeformee"] = nouvelleSonde.TypeDeformee;
                    row["typeContrainte"] = nouvelleSonde.TypeContrainte;
                    row["ls"] = nouvelleSonde.Ls;
                    row["lg"] = nouvelleSonde.Lg;
                    row["lt"] = nouvelleSonde.Lt;
                    row["longInjectPompage"] = nouvelleSonde.LongInjectePompage;
                    row["Vs"] = nouvelleSonde.Vs;
                    row["ds"] = nouvelleSonde.Ds;
                    row["ClassPrecis"] = nouvelleSonde.ClassPrecis;
                    row["epMembraneGarde"] = nouvelleSonde.EpMembraneGarde;
                    row["PrEpMembraneGarde"] = nouvelleSonde.PrEpMembraneGarde;
                    row["epMembraneMesure"] = nouvelleSonde.EpMembraneMesure;
                    row["PrEpMembraneMesure"] = nouvelleSonde.PrEpMembraneMesure;
                    row["epTubeFendu"] = nouvelleSonde.EpTubeFendu;
                    row["PrEpTubeFendu"] = nouvelleSonde.PrEpTubeFendu;
                    row["epaisInitMembrane"] = nouvelleSonde.EpInitMembrane;
                    row["PrEpaisInitMembrane"] = nouvelleSonde.PrEpInitMembrane;
                    row["PrLong"] = nouvelleSonde.PrLong;
                    row["PrDiam"] = nouvelleSonde.PrDiam;
                    row["PrP"] = nouvelleSonde.PrP;
                    row["PrV"] = nouvelleSonde.PrV;
                    row["PrPV"] = nouvelleSonde.PrPV;
                    row["PrZ"] = nouvelleSonde.PrZ;
                    row["PrT"] = nouvelleSonde.Prt;
                    row["Pm"] = nouvelleSonde.Pm;
                    break;
                }
            }
        }

        /// <summary>
        /// Supprime une sonde par sa référence depuis la DataTable ObjetDataListeSonde.
        /// </summary>
        /// <param name="refSonde">Référence de la sonde à supprimer.</param>
        public void DeleteSonde(string refSonde)
        {
            DataRow[] rows = ObjetDataListeSonde.Select($"refSonde = '{refSonde}'");
            if (rows.Length > 0)
            {
                ObjetDataListeSonde.Rows.Remove(rows[0]);
            }
        }

        //**************************************************************************
        // Gestion des EssaisExpansion
        //**************************************************************************

        /// <summary>
        /// Ajoute un nouvel essai d'expansion à la DataTable ObjetDataLesEssaisExpansionPropre.
        /// </summary>
        /// <param name="nouvelEssai">Essai à ajouter.</param>
        public void AddEssaiExpansion(Essai_Expansion nouvelEssai)
        {
            DataRow row = ObjetDataLesEssaisExpansionPropre.NewRow();
            row["refEssai"] = nouvelEssai.RefEssai;
            row["refSonde"] = nouvelEssai.RefSonde;
            row["ClassPrecis"] = nouvelEssai.ClassPrecis;
            row["NomEssai"] = nouvelEssai.NomEssai;
            row["DateEssai"] = nouvelEssai.DateEssai;
            row["difPresEauAir"] = nouvelEssai.DifPresEauAir;
            row["hauteurCpv"] = nouvelEssai.HauteurCpv;
            row["Di"] = nouvelEssai.Di;
            row["Vc"] = nouvelEssai.Vc;
            row["Vs"] = nouvelEssai.Vs;
            row["EpMembrane"] = nouvelEssai.EpMembrane;
            row["Prp"] = nouvelEssai.Prp;
            row["PrV"] = nouvelEssai.PrV;
            row["coefficientA"] = nouvelEssai.CoefficientA;
            row["coefficientB"] = nouvelEssai.CoefficientB;
            row["PrecisVc"] = nouvelEssai.PrecisVc;
            row["PrecisVs"] = nouvelEssai.PrecisVs;
            row["PrEpMembrane"] = nouvelEssai.PrEpMembrane;
            row["PrecisA"] = nouvelEssai.PrecisA;
            row["PrecisB"] = nouvelEssai.PrecisB;
            ObjetDataLesEssaisExpansionPropre.Rows.Add(row);
        }

        /// <summary>
        /// Récupère un essai d'expansion par sa référence depuis ObjetDataLesEssaisExpansionPropre.
        /// </summary>
        /// <param name="refEssai">Référence de l'essai.</param>
        /// <returns>Essai d'expansion correspondant ou null.</returns>
        public Essai_Expansion GetEssaiExpansionByRef(string refEssai)
        {
            DataRow[] rows = ObjetDataLesEssaisExpansionPropre.Select($"refEssai = '{refEssai}'");

            if (rows.Length == 0)
            {
                return null;
            }

            DataRow row = rows[0];
            return new Essai_Expansion
            {
                RefSonde = row["refSonde"] == DBNull.Value ? string.Empty : row["refSonde"].ToString(),
                ClassPrecis = row["ClassPrecis"] == DBNull.Value ? 0 : (int)Convert.ToSingle(row["ClassPrecis"]),
                NomEssai = row["NomEssai"] == DBNull.Value ? string.Empty : row["NomEssai"].ToString(),
                DateEssai = row["DateEssai"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["DateEssai"]),
                DifPresEauAir = row["difPresEauAir"] == DBNull.Value ? 0f : Convert.ToSingle(row["difPresEauAir"]),
                HauteurCpv = row["hauteurCpv"] == DBNull.Value ? 0f : Convert.ToSingle(row["hauteurCpv"]),
                Di = row["Di"] == DBNull.Value ? 0f : Convert.ToSingle(row["Di"]),
                Vc = row["Vc"] == DBNull.Value ? 0f : Convert.ToSingle(row["Vc"]),
                Vs = row["Vs"] == DBNull.Value ? 0f : Convert.ToSingle(row["Vs"]),
                EpMembrane = row["EpMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["EpMembrane"]),
                Prp = row["Prp"] == DBNull.Value ? 0 : Convert.ToInt32(row["Prp"]),
                PrV = row["PrV"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrV"]),
                CoefficientA = row["coefficientA"] == DBNull.Value ? 0f : Convert.ToSingle(row["coefficientA"]),
                CoefficientB = row["coefficientB"] == DBNull.Value ? 0f : Convert.ToSingle(row["coefficientB"]),
                PrecisVc = row["PrecisVc"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrecisVc"]),
                PrecisVs = row["PrecisVs"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrecisVs"]),
                PrEpMembrane = row["PrEpMembrane"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrEpMembrane"]),
                PrecisA = row["PrecisA"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrecisA"]),
                PrecisB = row["PrecisB"] == DBNull.Value ? 0f : Convert.ToSingle(row["PrecisB"])
            };
        }

        /// <summary>
        /// Met à jour un essai d'expansion existant dans la DataTable ObjetDataLesEssaisExpansionPropre.
        /// </summary>
        /// <param name="nouvelEssai">Essai avec les nouvelles valeurs.</param>
        public void UpDateEssaiExpansion(Essai_Expansion nouvelEssai)
        {
            foreach (DataRow row in ObjetDataLesEssaisExpansionPropre.Rows)
            {
                if (row["refEssai"].ToString() == nouvelEssai.RefEssai)
                {
                    row["refSonde"] = nouvelEssai.RefSonde;
                    row["ClassPrecis"] = nouvelEssai.ClassPrecis;
                    row["NomEssai"] = nouvelEssai.NomEssai;
                    row["DateEssai"] = nouvelEssai.DateEssai;
                    row["difPresEauAir"] = nouvelEssai.DifPresEauAir;
                    row["hauteurCpv"] = nouvelEssai.HauteurCpv;
                    row["Di"] = nouvelEssai.Di;
                    row["Vc"] = nouvelEssai.Vc;
                    row["Vs"] = nouvelEssai.Vs;
                    row["EpMembrane"] = nouvelEssai.EpMembrane;
                    row["Prp"] = nouvelEssai.Prp;
                    row["PrV"] = nouvelEssai.PrV;
                    row["coefficientA"] = nouvelEssai.CoefficientA;
                    row["coefficientB"] = nouvelEssai.CoefficientB;
                    row["PrecisVc"] = nouvelEssai.PrecisVc;
                    row["PrecisVs"] = nouvelEssai.PrecisVs;
                    row["PrEpMembrane"] = nouvelEssai.PrEpMembrane;
                    row["PrecisA"] = nouvelEssai.PrecisA;
                    row["PrecisB"] = nouvelEssai.PrecisB;
                    break;
                }
            }
        }
    }
}