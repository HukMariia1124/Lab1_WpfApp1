using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_WpfApp1.Models
{
    public class TTrianglePrizm: TTriangle
    {
        private int h;
        public TTrianglePrizm() : base()
        {
            h = 1;
        }
        public TTrianglePrizm(int a, int b, int c, int height) : base(a, b, c)
        {
            if (height <= 0)
                throw new ArgumentException("Висота має бути додатною");
            this.h = height;
        }

        public TTrianglePrizm(TTrianglePrizm other) : base(other)
        {
            h = other.h;
        }

        public int H
        {
            get { return h; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Висота має бути додатною");
                h = value;
            }
        }

        public override string ToString()
        {
            return $"Трикутна призма: основа - {base.ToString()}, висота - h={h}";
        }
        public new double Perimeter()
        {
            return base.Perimeter() * 2 + h*3;
        }
        public new double Area()
        {
            return base.Perimeter() * h + base.Area() * 2;
        }
        public double Volume()
        {
            return base.Area() * h;
        }
        public new string Equals(TTrianglePrizm triangle)
        {
            if (base.Equals(triangle) == "Трикутники нерівні.") return "Призми нерівні.";
            if (h != triangle.h) return "Призми нерівні.";
            return "Призми рівні.";
        }
        public static TTrianglePrizm operator *(TTrianglePrizm prism, int factor)
        {
            if (factor <= 0)
                throw new ArgumentException("Множник має бути додатним");

            return new TTrianglePrizm(
                prism.a * factor,
                prism.b * factor,
                prism.c * factor,
                prism.h * factor
            );
        }

        public static TTrianglePrizm operator *(int factor, TTrianglePrizm prism)
        {
            return prism * factor;
        }
    }
}
