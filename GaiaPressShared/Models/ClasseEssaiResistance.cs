using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GaiaPressShared.Services;
using GaiaPressShared.Utils;
using System.Linq;

namespace GaiaPressShared.Models;

public class EssaiResistance
{
    public string RefEntreprise { get; set; }

    [Key]
    public string RefEssai { get; set; }

    public string RefSonde { get; set; }
    public int ClassPrecis { get; set; }
    public string NomEssai { get; set; }
    public DateTime DateEssai { get; set; }
    public float typeEssai { get; set; }
    public float difPresEauAir { get; set; }
    public float hauteurCpv { get; set; }
    public float A0 { get; set; }
    public float A1 { get; set; }
    public float A2 { get; set; }
    public float A3 { get; set; }
    public float Pel { get; set; }
    public float Pe { get; set; }

    public Sonde MySonde { get; set; }
    public int MesureCount { get; set; }

    public bool EventsSuspendus { get; set; } = false;

    // === PROPRIÉTÉ DE NAVIGATION ===
    [ForeignKey("RefSonde")]
    public virtual Sonde MaSonde { get; set; }

    [InverseProperty("EssaiResistance")]
    public virtual List<MesureResistance> MesuresResistanceDb { get; set; } = new List<MesureResistance>();

    public List<MesureResistance> Mesures
    {
        get { return MesuresResistanceDb; }
    }

    public EssaiResistance()
    {
        DateEssai = DateTime.Today;
    }

    public string GetRefEssai()
    {
        return RefEssai;
    }

    public string GetRefSonde()
    {
        return RefSonde;
    }

    public int GetClassPrecis()
    {
        return ClassPrecis;
    }

    public string GetNomEssai()
    {
        return NomEssai;
    }

    public string GetDateEssai()
    {
        return DateEssai.ToString("yyyy-MM-dd");
    }

    public float GetDifPresEauAir()
    {
        return difPresEauAir;
    }

    public float GetHauteurCpv()
    {
        return hauteurCpv;
    }

    public float GetA0()
    {
        return A0;
    }

    public float GetA1()
    {
        return A1;
    }

    public float GetA2()
    {
        return A2;
    }

    public float GetA3()
    {
        return A3;
    }

    public float GetPel()
    {
        return Pel;
    }

    public int GetMesureCount()
    {
        return MesuresResistanceDb?.Count ?? 0;
    }

    public float GetMesures(int ligne, int colonne)
    {
        if (MesuresResistanceDb == null || ligne < 0 || ligne >= MesuresResistanceDb.Count)
            return 0;

        var mesure = MesuresResistanceDb[ligne];
        switch (colonne)
        {
            case 0: return mesure.Ind;
            case 1: return mesure.IndiceMesure;
            case 2: return mesure.Pression;
            case 3: return mesure.Volume;
            default: return 0;
        }
    }

    public void SetRefEssai(string refEssa)
    {
        RefEssai = refEssa;
        IHaveBeenModified();
    }

    public void SetRefSonde(string refSond)
    {
        RefSonde = refSond;
        IHaveBeenModified();
    }

    public void SetClassPrecis(int Precis)
    {
        ClassPrecis = Precis;
        IHaveBeenModified();
    }

    public void SetNomEssai(string nomEssa)
    {
        NomEssai = nomEssa;
        IHaveBeenModified();
    }

    public void SetDateEssai(DateTime dateEssa)
    {
        DateEssai = dateEssa;
        IHaveBeenModified();
    }

    public void SetDifPresEauAir(float difPresEauAi)
    {
        difPresEauAir = difPresEauAi;
        IHaveBeenModified();
    }

    public void SetHauteurCpv(float hauteurCp)
    {
        hauteurCpv = hauteurCp;
        IHaveBeenModified();
    }

    public void SetMesureCount(int Count)
    {
        MesureCount = MesuresResistanceDb?.Count ?? 0;
        IHaveBeenModified();
    }

    public void SetA0(float A)
    {
        A0 = A;
        IHaveBeenModified();
    }

    public void SetA1(float A)
    {
        A1 = A;
        IHaveBeenModified();
    }

    public void SetA2(float A)
    {
        A2 = A;
        IHaveBeenModified();
    }

    public void SetA3(float A)
    {
        A3 = A;
        IHaveBeenModified();
    }

    public void SetPel(float Pression)
    {
        Pel = Pression;
        IHaveBeenModified();
    }

    public void SetMySonde(Sonde sonde)
    {
        MySonde = sonde;
        if (sonde != null)
            RefSonde = sonde.RefSonde;
        IHaveBeenModified();
    }

    public void setResistanceNouvelleMesure(int indice, float pression, float volume)
    {
        var newMesure = new MesureResistance
        {
            RefEssai = RefEssai,
            IndiceMesure = indice,
            Pression = pression,
            Volume = volume
        };
        MesuresResistanceDb.Add(newMesure);
        MesureCount = MesuresResistanceDb.Count;
    }

    public void LesMesuresResistanceDbPropreNouvelleMesure(bool Table, string Reference, int Indice, float pression, float Volume)
    {
        bool NewLine = false;

        if (Indice > MesureCount - 1)
        {
            MesureCount++;
            NewLine = true;
        }

        if (MesuresResistanceDb == null)
        {
            // Gérer l'erreur : liste de mesures non créée
            return;
        }

        if (NewLine)
        {
            MesuresResistanceDb.Add(new MesureResistance
            {
                Ind = MesureCount - 1,
                RefEssai = Reference,
                IndiceMesure = Indice + 1,
                Pression = pression,
                Volume = Volume
            });
        }
        else if (Indice >= 0 && Indice < MesuresResistanceDb.Count)
        {
            var mesure = MesuresResistanceDb[Indice];
            mesure.RefEssai = Reference;
            mesure.IndiceMesure = Indice + 1;
            mesure.Pression = pression;
            mesure.Volume = Volume;
        }

        IHaveBeenModified();
    }

    public void MyResistanceNouvelleMesure(int Indice, float pression, float Volume)
    {
        if (MySonde?.MyResistance == null) return;

        if (MySonde.MyResistance.MesuresResistanceDb == null)
            MySonde.MyResistance.MesuresResistanceDb = new List<MesureResistance>();

        if (Indice < 0 || Indice > MySonde.MyResistance.MesuresResistanceDb.Count)
            return;

        if (Indice == MySonde.MyResistance.MesuresResistanceDb.Count)
        {
            MySonde.MyResistance.MesuresResistanceDb.Add(new MesureResistance
            {
                Pression = pression,
                Volume = Volume
            });
        }
        else
        {
            MySonde.MyResistance.MesuresResistanceDb[Indice].Pression = pression;
            MySonde.MyResistance.MesuresResistanceDb[Indice].Volume = Volume;
        }

        MesureCount = MySonde.MyResistance.MesuresResistanceDb.Count;
        IHaveBeenModified();
    }

    private double VolResistance(double Pres)
    {
        return A3 * Math.Pow(Pres, 3) + A2 * Math.Pow(Pres, 2) + A1 * Pres + A0;
    }

    public void CalculePel(float Vol)
    {
        double Pression = 0, XMin = 0, XMax = 0;
        double Volume, VolPel = 0;
        int i;

        for (i = 0; i <= 100; i++)
        {
            XMax += 100;
            Volume = VolResistance(XMax);

            if (Vol == 0)
            {
                switch (MySonde?.TypeSonde)
                {
                    case TypeDeSonde.SoupleTypeE:
                    case TypeDeSonde.SoupleTypeG:
                        VolPel = 700;
                        if (Volume > 700) break;
                        break;
                    case TypeDeSonde.TubeFenduCourte:
                        VolPel = 550;
                        if (Volume > 550) break;
                        break;
                    case TypeDeSonde.TubeFenduLongue:
                        VolPel = 700;
                        if (Volume > 550) break;
                        break;
                    case TypeDeSonde.Autre:
                        VolPel = 700;
                        if (Volume > 700) break;
                        break;
                }
            }
            else
            {
                VolPel = Vol;
                if (Volume > 700) break;
            }
        }

        for (i = 0; i <= 1000; i++)
        {
            Pression = (XMin + XMax) / 2;
            Volume = VolResistance(Pression);
            if (Math.Abs(Volume - VolPel) < 0.5) break;
            if (Volume > VolPel) XMax = Pression;
            else XMin = Pression;
        }

        if (Vol == 0)
            Pel = (float)Math.Round(Pression, 0);
        else
            Pe = (float)Math.Round(Pression, 0);
    }

    public void CalculeCoef()
    {
        var (coefficients, r2) = ModPolynome.RegPolynome(GetPressions().ToList(), GetVolumes().ToList(), 3);
        if (coefficients != null && coefficients.Length >= 4)
        {
            A0 = (float)Math.Round(coefficients[0], 7);
            A1 = (float)Math.Round(coefficients[1], 7);
            A2 = (float)Math.Round(coefficients[2], 7);
            A3 = (float)Math.Round(coefficients[3], 7);
        }
        MySonde.MaResistance = this;
        IHaveBeenModified();
    }

    private float[] GetPressions()
    {
        var pressures = new float[MesuresResistanceDb.Count];
        for (int i = 0; i < MesuresResistanceDb.Count; i++)
            pressures[i] = MesuresResistanceDb[i].Pression;
        return pressures;
    }

    private float[] GetVolumes()
    {
        var volumes = new float[MesuresResistanceDb.Count];
        for (int i = 0; i < MesuresResistanceDb.Count; i++)
            volumes[i] = MesuresResistanceDb[i].Volume;
        return volumes;
    }

    public void ChargeMesures(string ReferenceEssai)
    {
        int k = 0;
        float Pression, Volume;

        MesureCount = 0;
        if (MySonde?.MyResistance == null)
            MySonde.MyResistance = new EssaiResistance();

        // Les mesures sont lues depuis la liste de cet essai,
        // filtrées sur la référence demandée.
        if (MesuresResistanceDb == null) return;

        foreach (var mesure in MesuresResistanceDb)
        {
            if (ReferenceEssai == mesure.RefEssai)
            {
                Pression = mesure.Pression;
                Volume = mesure.Volume;

                MyResistanceNouvelleMesure(k, (float)Math.Round(Pression, 1), (float)Math.Round(Volume, 1));
                k++;
            }
        }
    }

    public void IHaveBeenModified()
    {
        if (!EventsSuspendus && MySonde != null)
            MySonde.IHaveBeenModified();
    }

    public void SuspendreEvents()
    {
        EventsSuspendus = true;
    }

    public void RetablirEvents()
    {
        EventsSuspendus = false;
    }

    public void AddMesures(string Ref, int IndMesure, float Pression, float Volume)
    {
        var nouvelleMesure = new MesureResistance
        {
            RefEssai = Ref,
            IndiceMesure = IndMesure,
            Pression = Pression,
            Volume = Volume
        };
        MesuresResistanceDb.Add(nouvelleMesure);
        MesureCount = MesuresResistanceDb.Count;

        IHaveBeenModified();
    }

    public void AddMesuresResistanceDb(string Ref, int IndMesure, float Pression, float Volume)
    {
        MesureCount++;
        MesuresResistanceDb.Add(new MesureResistance
        {
            RefEssai = Ref,
            IndiceMesure = IndMesure,
            Pression = Pression,
            Volume = Volume
        });
        IHaveBeenModified();
    }

    public void SupprimeMesures(string Ref, int IndMesure, float Pression, float Volume)
    {
        if (MesuresResistanceDb == null) return;
        if (IndMesure < 0 || IndMesure >= MesuresResistanceDb.Count)
            return;

        MesuresResistanceDb.RemoveAt(IndMesure);
        MesureCount = MesuresResistanceDb.Count;
        IHaveBeenModified();
    }
}
