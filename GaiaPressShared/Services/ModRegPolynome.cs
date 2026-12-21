using System;
using System.Collections.Generic;
using System.Linq;

namespace GaiaPressShared.Services
{
    /// <summary>
    /// Régression polynomiale (degré quelconque) en précision simple (float).
    /// </summary>
    public static class ModPolynome
    {
        /// <summary>
        /// Ajuste un polynôme de degré <paramref name="degre"/> sur les points (x, y)
        /// par la méthode des moindres carrés (résolution normale + Gauss).
        /// Retourne les coefficients (du terme constant au terme de plus haut degré) et le R².
        /// </summary>
        public static (float[] coefficients, float r2) RegPolynome(List<float> x, List<float> y, int degre)
        {
            if (x == null || y == null || x.Count != y.Count || x.Count < degre + 1)
                throw new ArgumentException("Listes invalides ou trop peu de points pour le degré demandé.");

            int n = x.Count;
            int m = degre + 1;
            float[,] A = new float[m, m];
            float[] B = new float[m];

            // Construction du système des équations normales
            for (int k = 0; k < m; k++)
            {
                for (int j = 0; j < m; j++)
                {
                    float s = 0f;
                    for (int i = 0; i < n; i++) s += (float)Math.Pow(x[i], j + k);
                    A[k, j] = s;
                }
                float sb = 0f;
                for (int i = 0; i < n; i++) sb += y[i] * (float)Math.Pow(x[i], k);
                B[k] = sb;
            }

            // Résolution par élimination de Gauss avec pivot partiel
            for (int col = 0; col < m; col++)
            {
                int pivot = col;
                for (int r = col + 1; r < m; r++)
                    if (Math.Abs(A[r, col]) > Math.Abs(A[pivot, col])) pivot = r;

                for (int j = 0; j < m; j++) (A[col, j], A[pivot, j]) = (A[pivot, j], A[col, j]);
                (B[col], B[pivot]) = (B[pivot], B[col]);

                for (int r = col + 1; r < m; r++)
                {
                    float f = A[r, col] / A[col, col];
                    for (int j = col; j < m; j++) A[r, j] -= f * A[col, j];
                    B[r] -= f * B[col];
                }
            }

            float[] coef = new float[m];
            for (int r = m - 1; r >= 0; r--)
            {
                float s = B[r];
                for (int j = r + 1; j < m; j++) s -= A[r, j] * coef[j];
                coef[r] = s / A[r, r];
            }

            // Calcul du coefficient de détermination R²
            float moyY = y.Average();
            float sst = 0f, sse = 0f;
            for (int i = 0; i < n; i++)
            {
                float yhat = 0f;
                for (int k = 0; k < m; k++) yhat += coef[k] * (float)Math.Pow(x[i], k);
                sst += (y[i] - moyY) * (y[i] - moyY);
                sse += (y[i] - yhat) * (y[i] - yhat);
            }
            float r2 = sst == 0f ? 1f : 1f - sse / sst;

            return (coef, r2);
        }
    }
}
