namespace GeometricFigures.Backend
{
    public class GeometricFigure
    {
        public string Name { get; set; }


        public virtual float GetArea()
        {
            return 0;
        }

        public virtual float GetPerimiter()
        {
            return 0;
        }
        public override string ToString()
        {
            return $"{Name,-15} => Area.....: {GetArea(),10:F5}  Perimiter: {GetPerimiter(),10:F5}";
        }
    }

    public class Circle : GeometricFigure
    {
        private float _r;

        public Circle(string name, float r)
        {
            Name = name;
            R = r;
        }

        public float R
        {
            get => _r;
            set => _r = ValidateR(value);
        }

        private float ValidateR(float r)
        {
            if (r < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The radio: {r}, is not valid.");
            }
            return r;
        }


        public override float GetArea()
        {
            double pi = CalculatePi();
            float area = (float)pi * R * R;
            return area;
        }

        public override float GetPerimiter()
        {
            double pi = CalculatePi();
            float perimeter = 2 * (float)pi * R;
            return perimeter;
        }

        public static double CalculatePi(int n = 250000)
        {
            double sum = 0;
            double den = 1;
            int sig = 1;

            for (int i = 0; i < n; i++)
            {
                double ter = 1 / den * sig;
                sum += ter;
                den += 2;
                sig *= -1;
            }
            return sum * 4;
        }

    }


    public class Square : GeometricFigure
    {
        private float _a;

        public Square(string name, float a)
        {
            Name = name;
            A = a;
        }


        public float A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public override float GetArea()
        {
            var area = A * A;
            return area;
        }

        public override float GetPerimiter()
        {
            var perimiter = 4 * A;
            return perimiter;
        }

        private float ValidateA(float a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {a}, is not valid.");
            }
            return a;
        }
    }

    public class Rhombus : GeometricFigure
    {
        private float _d1;
        private float _d2;
        private float _a;

        public Rhombus(string name, float d1, float d2, float a)
        {
            Name = name;
            D1 = d1;
            D2 = d2;
            A = a;
        }

        public float D1
        {
            get => _d1;
            set => _d1 = ValidateD1(value);
        }

        public float D2
        {
            get => _d2;
            set => _d2 = ValidateD2(value);
        }

        public float A
        {
            get => _a;
            set => _a = ValidateA(value);
        }
        public override float GetArea()
        {
            float area = (D1 * D2) / 2;
            return area;
        }

        public override float GetPerimiter()
        {
            float perimiter = 4 * A;
            return perimiter;
        }


        private float ValidateD1(float d1)
        {
            if (d1 < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {d1}, is not valid.");
            }
            return d1;
        }
        private float ValidateD2(float d2)
        {
            if (d2 < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {d2}, is not valid.");
            }
            return d2;
        }

        private float ValidateA(float a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {a}, is not valid.");
            }
            return a;
        }
    }



    public class Kite : GeometricFigure
    {
        private float _b;
        private float _d1;
        private float _d2;
        private float _a;

        public Kite(string name, float b, float d1, float d2, float a)
        {
            Name = name;
            B = b;
            D1 = d1;
            D2 = d2;
            A = a;
        }

        public float B
        {
            get => _b;
            set => _b = ValidateB(value);
        }

        public float D1
        {
            get => _d1;
            set => _d1 = ValidateD1(value);
        }

        public float D2
        {
            get => _d2;
            set => _d2 = ValidateD2(value);
        }

        public float A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public override float GetArea()
        {
            float area = (D1 * D2) / 2;
            return area;
        }

        public override float GetPerimiter()
        {
            float perimeter = 2 * (A + B);
            return perimeter;
        }

        private float ValidateB(float b)
        {
            if (b < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {b}, is not valid.");
            }
            return b;
        }

        private float ValidateD1(float d1)
        {
            if (d1 < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {d1}, is not valid.");
            }
            return d1;
        }


        private float ValidateD2(float d2)
        {
            if (d2 < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {d2}, is not valid.");
            }
            return d2;
        }

        private float ValidateA(float a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {a}, is not valid.");
            }
            return a;
        }

    }


    public class Rectangle : GeometricFigure
    {
        private double _a;
        private double _b;

        public Rectangle(string name, double a, double b)
        {
            Name = name;
            A = a;
            B = b;
        }

        public double B
        {
            get => _b;
            set => _b = ValidateB(value);
        }

        public double A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public override float GetArea()
        {
            double area = A * B;
            return (float)area;
        }

        public override float GetPerimiter()
        {
            double perimiter = 2 * (A + B);
            return (float)perimiter;
        }

        private double ValidateB(double b)
        {
            if (b < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {b}, is not valid.");
            }
            return b;
        }

        private double ValidateA(double a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {a}, is not valid.");
            }
            return a;
        }
    }


    public class Parallelogram : GeometricFigure
    {
        private double _a;
        private double _b;
        private double _h;

        public Parallelogram(string name, double a, double b, double h)
        {
            Name = name;
            A = a;
            B = b;
            H = h;
        }

        public double A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public double B
        {
            get => _b;
            set => _b = ValidateB(value);
        }

        public double H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public override float GetArea()
        {
            double area = B * H;
            return (float)area;
        }

        public override float GetPerimiter()
        {
            double perimiter = 2 * (A + B);
            return (float)perimiter;
        }

        private double ValidateA(double a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {a}, is not valid.");
            }
            return a;
        }

        private double ValidateB(double b)
        {
            if (b < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {b}, is not valid.");
            }
            return b;
        }

        private double ValidateH(double h)
        {
            if (h < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {h}, is not valid.");
            }
            return h;
        }
    }

    public class Triangle : GeometricFigure
    {
        private double _a;
        private double _b;
        private double _c;
        private double _h;

        public Triangle(string name, double a, double b, double c, double h)
        {
            Name = name;
            A = a;
            B = b;
            C = c;
            H = h;
        }

        public double A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public double B
        {
            get => _b;
            set => _b = ValidateB(value);
        }

        public double C
        {
            get => _c;
            set => _c = ValidateC(value);
        }

        public double H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public override float GetArea()
        {
            double area = (B * H) / 2;
            return (float)area;
        }

        public override float GetPerimiter()
        {
            double perimiter = A + B + C;
            return (float)perimiter;
        }

        private double ValidateA(double a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {a}, is not valid.");
            }
            return a;
        }

        private double ValidateB(double b)
        {
            if (b < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {b}, is not valid.");
            }
            return b;
        }

        private double ValidateC(double c)
        {
            if (c < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {c}, is not valid.");
            }
            return c;
        }

        private double ValidateH(double h)
        {
            if (h < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {h}, is not valid.");
            }
            return h;
        }
    }

    public class Trapeze : GeometricFigure
    {
        private float _a;
        private float _b;
        private float _c;
        private float _d;
        private float _h;

        public Trapeze(string name, float a, float b, float c, float d, float h)
        {
            Name = name;
            A = a;
            B = b;
            C = c;
            D = d;
            H = h;
        }

        public float A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public float B
        {
            get => _b;
            set => _b = ValidateB(value);
        }

        public float C
        {
            get => _c;
            set => _c = ValidateC(value);
        }

        public float D
        {
            get => _d;
            set => _d = ValidateD(value);
        }

        public float H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public override float GetArea()
        {
            float area = (B + D) * H / 2;
            return area;
        }

        public override float GetPerimiter()
        {
            float perimiter = A + B + C + D;
            return perimiter;
        }

        private float ValidateA(float a)
        {
            if (a < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {a}, is not valid.");
            }
            return a;
        }

        private float ValidateB(float b)
        {
            if (b < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {b}, is not valid.");
            }
            return b;
        }

        private float ValidateC(float c)
        {
            if (c < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {c}, is not valid.");
            }
            return c;
        }

        private float ValidateD(float d)
        {
            if (d < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The side: {d}, is not valid.");
            }
            return d;
        }

        private float ValidateH(float h)
        {
            if (h < 0)
            {
                throw new ArgumentOutOfRangeException(null, $"The value: {h}, is not valid.");
            }
            return h;
        }
    }
}
