Using System;

namespace GaiaPressShared.Utils

Public Static Class ModStatProba
{
    Private Const Long GclMaxDF = 16384;

    /// <summary>Valeurs renvoyées par RegLinDom.</summary>
    Public struct tRegLin
    {
        Public bool BErreur;
        Public String SMsgErreur;
        Public Double DPente;
        Public Double DStdDevPente;
        Public Double DOrdonnee;
        Public Double DStdDevOrigine;
        Public Double DErreurTypeY;
        Public float Fr2;
        Public Long LCompte;
        Public Long LCompteX;
        Public Object VMinX;
        Public Object VMaxX;
        Public float FProbaFisherLinearite;
        Public float FProbaStudentPente;
    }

    // Validation sommaire des paramètres de domaine d'une fonction statistique.
    Private Static bool IsStatDomErr(ref String message, String functionName,
        String domain, String expression1, String expression2 = null)
    {
        message = null;
        If (String.IsNullOrWhiteSpace(domain))
        {
            message = "<Domaine> ne peut être vide...";
        }
        Else
        {
            message = StatExpressionErr(functionName, expression1?.Trim() ?? string.Empty);
            If (String.IsNullOrEmpty(message) && expression2!= null)
                message = StatExpressionErr(functionName, expression2.Trim());
        }

        Return !string.IsNullOrEmpty(message);
    }

    // Validation sommaire d'une expression de champ.
    Private Static String StatExpressionErr(String functionName, String expression)
    {
        If (String.IsNullOrEmpty(expression))
    Return "<Expression> ne peut être vide...";
        If (expression == "*" || expression.IndexOf(".*", StringComparison.Ordinal) >= 0)
            Return "Le " + functionName + " ne peut être calculé sur l'ensemble des colonnes (*)...";
        If (expression.IndexOf(",", StringComparison.Ordinal) >= 0)
    Return "<Expression> ne doit pas retourner plus d'un champ...";
        If (expression.IndexOf(" AS ", StringComparison.OrdinalIgnoreCase) >= 0)
    Return "Le champ de <Expression> ne doit pas être aliasé...";
        Return String.Empty;
    }

    /// <summary>Renvoie la probabilité de queue supérieure selon la loi F de Fisher.</summary>
    Public Static float ProbFisher(Double fRatio, Long df1, Long df2)
    {
        Const Double epsilon = 0.000001;
        Try
        {
            If (fRatio < epsilon || df1 < 1 || df2 < 1)
                Return 1.0F;

            If (df1 > GclMaxDF) df1 = GclMaxDF;
            If (df2 > GclMaxDF) df2 = GclMaxDF;

            Double invPi = 1.0 / Math.PI;
            int a = df1 % 2 == 0 ? 2 : 1;
            int b = df2 % 2 == 0 ? 2 : 1;
            Double w = fRatio * df1 / df2;
            Double z = 1.0 / (1.0 + w);
            Double d;
            Double p;
            Double y;
            Double zk;

            If (a == 1)
            {
                If (b == 1)
                {
                    p = Math.Sqrt(w);
                    d = invPi * z / p;
                    p = 2.0 * invPi * Math.Atan(p);
                }
                Else
                {
                    p = Math.Sqrt(w * z);
                    d = 0.5 * p * z / w;
                }
            }
            ElseIf (b == 1)
            {
                p = Math.Sqrt(z);
                d = 0.5 * p * z;
                p = 1.0 - p;
            }
            Else
            {
                d = z * z;
                p = w * z;
            }

            y = 2.0 * w / z;
            If (a == 1)
            {
                For (Long i = b + 2; i <= df2; i += 2)
                {
                    d = d * (1.0 + (double)a / (i - 2)) * z;
                    p += d * y / (i - 1);
                }
            }
            Else
            {
                // Correction to the original algorithm for the b == 2 case.
                zk = Math.Pow(z, (b == 2 ? df2 - 2 : df2 - 1) / 2.0);
                d = d * zk * df2 / b;
                p = p * zk + w * z * (zk - 1.0) / (z - 1.0);
            }

            y = w * z;
            z = 2.0 / z;
            b = (int)df2 - 2;
            For (Long i = a + 2; i <= df1; i += 2)
            {
                Long j = i + b;
                d = d * y * j / (i - 2);
                p -= z * d / j;
            }

            p = Math.Max(0.0, Math.Min(1.0, p));
            Return (float)(1.0 - p);
        }
        Catch
        {
            // Preserve the VB routine's error sentinel.
            Return -1.0F;
        }
    }

    /// <summary>Renvoie la probabilité bilatérale selon la loi t de Student.</summary>
    Public Static float ProbStudent(Double q, Long df) => ProbFisher(Math.Pow(q, 2.0), 1, df);

    /// <summary>Inverse numérique de la probabilité bilatérale de Student.</summary>
    Public Static float ProbStudent_Inverse(Double probability, Long df)
    {
        float qMax = 318.0F;
        float qMin = 0.674F;
        float q = (qMax + qMin) / 2.0F;

        For (int i = 0; i <= 10000; i++)
        {
            float pMid = ProbFisher(Math.Pow(q, 2.0), 1, df);
            If (Math.Abs(pMid - probability) < 0.001)
                break;
            If (pMid > probability)
                qMin = q;
            Else
                qMax = q;
            q = (qMax + qMin) / 2.0f;
        }

        Return q;
    }

    /// <summary>Renvoie une valeur tabulée de Student (i compris entre 1 et 50).</summary>
    Public Static float ProbStudent_InverseTab(int i)
    {
        If (i < 1 || i > 50)
            Return 0.0F;

        float[] values =
        {
            0.0f,
            1.832607384f, 1.318781408f, 1.19483604f, 1.139767749f, 1.108748712f,
            1.088874346f, 1.075061826f, 1.064908212f, 1.057131235f, 1.050984641f,
            1.04600478f, 1.041888475f, 1.038429159f, 1.03548125f, 1.032939201f,
            1.030724629f, 1.028778106f, 1.027053759f, 1.025515616f, 1.024135068f,
            1.022889082f, 1.021758903f, 1.020729106f, 1.019786889f, 1.018921536f,
            1.018124013f, 1.017386646f, 1.016702878f, 1.016067069f, 1.015474347f,
            1.014920475f, 1.014401755f, 1.013914944f, 1.013457186f, 1.013025955f,
            1.012619012f, 1.01223436f, 1.011870217f, 1.011524985f, 1.011197228f,
            1.010885653f, 1.010589091f, 1.01030648f, 1.010036861f, 1.009779357f,
            1.009533169f, 1.009297568f, 1.009071886f, 1.008855508f, 1.008647871f
        };
        Return values[i];
    }

    /// <summary>Renvoie la probabilité de queue supérieure selon la loi du Khi-deux.</summary>
    Public Static float ProbKhi2(Double khi2, Long df) => df > 0 ? ProbFisher(khi2 / df, df, GclMaxDF) : -1.0f;
}

end namespace