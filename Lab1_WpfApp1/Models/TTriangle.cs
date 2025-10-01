using System;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Lab1_WpfApp1.Models
{
    public class TTriangle
    {
        protected int a;
        protected int b;
        protected int c;
        public TTriangle()
        {
            a = 4;
            b = 5;
            c = 6;
        }
        public TTriangle(int a, int b, int c)
        {
            if (Check(a, b, c))
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }
        }
        public TTriangle(TTriangle previousTriangle)
        {
            a = previousTriangle.a;
            b = previousTriangle.b;
            c = previousTriangle.c;
        }

        public int A
        {
            get { return a; }
            set
            {
                if (Check(value, b, c))
                {
                    a = value;
                }
            }
        }

        public int B
        {
            get { return b; }
            set
            {
                if (Check(a, value, c))
                {
                    b = value;
                }
            }
        }

        public int C
        {
            get { return c; }
            set
            {
                if (Check(a, b, value))
                {
                    c = value;
                }
            }
        }

        public bool Check(int a, int b, int c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                throw new ArgumentException("Сторони мають бути додатними");
            }
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                throw new ArgumentException("Трикутник з такими сторонами не існує");
            }
            return true;
        }

        public double Area()
        {
            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public double Perimeter()
        {
            return a + b + c;
        }

        public override string ToString()
        {
            return $"Трикутник зі сторонами: a={a}, b={b}, c={c}";
        }
        public string Equals(TTriangle triangle)
        {
            int[] sidesThis = { a, b, c };
            int[] sidesOther = { triangle.a, triangle.b, triangle.c };

            Array.Sort(sidesThis);
            Array.Sort(sidesOther);

            for (int i = 0; i < 3; i++)
            {
                if (sidesThis[i] != sidesOther[i])
                    return "Трикутники нерівні.";
            }
            return "Трикутники рівні.";
        }
        public static TTriangle operator *(TTriangle triangle, int factor)
        {
            if (factor <= 0)
                throw new ArgumentException("Множник має бути додатним");

            return new TTriangle(
                triangle.a * factor,
                triangle.b * factor,
                triangle.c * factor
            );
        }
        public static TTriangle operator *(int factor, TTriangle triangle)
        {
            return triangle * factor;
        }
    }
}