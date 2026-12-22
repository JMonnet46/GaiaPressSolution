Using System;

namespace GaiaPressShared.Utils

Public Static Class ModRegresLine
{
    /// <summary>Calcule la régression linéaire d'une série de mesures.</summary>
    Public Static Regression RegresLine(int n, ref float[] x, ref float[] y)
    {
        var regression = New Regression();

        If (n < 1)
        {
            regression.Erreur = true;
            Return regression;
        }

        Double sumX = 0.0;
        Double sumY = 0.0;
        Double sumX2 = 0.0;
        Double sumXY = 0.0;
        Double meanX;
        Double meanY;
        Double centeredX2 = 0.0;
        Double centeredY2 = 0.0;

        For (int i = 0; i <= n; i++)
        {
            sumY += y[i];
            sumX += x[i];
        }

        meanX = sumX / (n + 1);
        meanY = sumY / (n + 1);
        sumX = 0.0;
        sumY = 0.0;

        For (int i = 0; i <= n; i++)
        {
            sumX += x[i];
            sumY += y[i];
            sumXY += x[i] * y[i];
            sumX2 += Math.Pow(x[i], 2.0);
            centeredX2 += Math.Pow(x[i] - meanX, 2.0);
            centeredY2 += Math.Pow(y[i] - meanY, 2.0);
        }

        var aArray = New Double[2, 2];
        var bArray = New Double[2];
        aArray[0, 0] = sumX2;
        aArray[0, 1] = sumX;
        aArray[1, 0] = sumX;
        aArray[1, 1] = n + 1;
        bArray[0] = sumXY;
        bArray[1] = sumY;

        float precision = (float)Math.Sqrt(centeredY2 / (n - 1));
        float precisionA = (float)(precision * Math.Sqrt(sumX2 / ((n + 1) * centeredX2)));
        float precisionB = (float)(precision / Math.Sqrt(centeredX2));

        var result = New Diagonalisation
        {
            A = aArray,
            B = bArray,
            N = 2
        };
        result = Diagonal(result);

        regression.b = result.B[1]; // Ordonnée à l'origine.
        regression.A = result.B[0]; // Pente.
        regression.SigR = precision;
        regression.SigA = precisionA;
        regression.SigB = precisionB;
        regression.Erreur = false;
        Return regression;
    }
}

end namespace
