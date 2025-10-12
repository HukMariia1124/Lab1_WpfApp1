using System;

namespace Lab1_WpfApp1.Models
{
    public class SystemOfEquations
    {
        private double[,] coeff_ = new double[2, 3];

        public double this[int eqIndex, int coeffIndex]
        {
            get
            {
                ValidateIndexes(eqIndex, coeffIndex);
                return coeff_[eqIndex, coeffIndex];
            }
            set
            {
                ValidateIndexes(eqIndex, coeffIndex);
                coeff_[eqIndex, coeffIndex] = value;
            }
        }

        private void ValidateIndexes(int eqIndex, int coeffIndex)
        {
            if (eqIndex < 0 || eqIndex > 1)
                throw new IndexOutOfRangeException("The equation index must be either 0 or 1.");
            if (coeffIndex < 0 || coeffIndex > 2)
                throw new IndexOutOfRangeException("The coefficient index must be 0 (a), 1 (b) or 2 (c).");
        }
        public SystemOfEquations()
        {
            coeff_[0, 0] = 0;
            coeff_[0, 1] = 0;
            coeff_[0, 2] = 0;
            coeff_[1, 0] = 0;
            coeff_[1, 1] = 0;
            coeff_[1, 2] = 0;
        }

        public SystemOfEquations(double a1, double b1, double c1, double a2, double b2, double c2)
        {
            coeff_[0, 0] = a1;
            coeff_[0, 1] = b1;
            coeff_[0, 2] = c1;
            coeff_[1, 0] = a2;
            coeff_[1, 1] = b2;
            coeff_[1, 2] = c2;
        }

        public override string ToString()
        {
            return $"⎧{coeff_[0, 0]}x + {coeff_[0, 1]}y = {coeff_[0, 2]}\n⎨\n⎩{coeff_[1, 0]}x + {coeff_[1, 1]}y = {coeff_[1, 2]}";
        }

        public string Solve()
        {
            const double eps = 1e-12;
            double a1 = coeff_[0, 0], b1 = coeff_[0, 1], c1 = coeff_[0, 2];
            double a2 = coeff_[1, 0], b2 = coeff_[1, 1], c2 = coeff_[1, 2];

            double D = a1 * b2 - a2 * b1;
            double Dx = c1 * b2 - c2 * b1;
            double Dy = a1 * c2 - a2 * c1;

            if (Math.Abs(D) > eps)
            {
                double x = Dx / D;
                double y = Dy / D;
                return ($"Розв'язок системи: ({x:F4}, {y:F4})");
            }
            else
            {
                if (Math.Abs(Dx) < eps && Math.Abs(Dy) < eps)
                {
                    if ((Math.Abs(a1) < eps && Math.Abs(b1) < eps && Math.Abs(c1) > eps) ||
                    (Math.Abs(a2) < eps && Math.Abs(b2) < eps && Math.Abs(c2) > eps))
                    {
                        return ("Система не має розв'язків");
                    }
                    return ("Система має нескінченну кількість розв'язків");
                }
                else
                {
                    return ("Система не має розв'язків");
                }
            }
        }

        public string Check((double x, double y) point)
        {
            double eq1 = coeff_[0, 0] * point.x + coeff_[0, 1] * point.y;
            double eq2 = coeff_[1, 0] * point.x + coeff_[1, 1] * point.y;

            if (Math.Abs(eq1 - coeff_[0, 2]) < 1e-10 && Math.Abs(eq2 - coeff_[1, 2]) < 1e-10)
            {
                return "Точка Є розв'язком системи!";
            }
            else
            {
                return "Точка НЕ Є розв'язком системи!";
            }
        }
    }
}