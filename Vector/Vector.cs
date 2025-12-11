using System.Runtime.InteropServices;

namespace Vector
{

    public struct Vector
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Magnitude => Math.Sqrt(X * X + Y * Y);
        public double Direction => Math.Atan2(Y, X) * 180 / Math.PI;


        public Vector Add(Vector other)
        {
            Vector result = new Vector();
            result.X = this.X + other.X;
            result.Y = this.Y + other.Y;
            return result;
        }

        public static Vector Add(Vector v1, Vector v2)
        {
            return v1.Add(v2);
        }

        public static Vector operator +(Vector v1, Vector v2)
        {
            return v1.Add(v2);
        }
        //TODO: Add Subtract, dot, and angle between (cuemath has the formula)

        public Vector Subtract(Vector other) {
            Vector result = new Vector();
            result.X = this.X - other.X;
            result.Y = this.Y - other.Y;
            return result;
        }

        public static Vector Subtract(Vector v1, Vector v2)
        {
            return v1.Subtract(v2);
        }

        public static Vector operator -(Vector v1, Vector v2)
        {
            return v1.Subtract(v2);
        }
        public double Dot(Vector other)
        {
            return this.X * other.X + this.Y * other.Y;
        }
        public static double Dot(Vector v1, Vector v2)
        {
            return v1.Dot(v2);
        }
        public static double operator *(Vector a, Vector b)
        {
        return a.Dot(b);
        }
        public double AngleBetween(Vector other)
        {
            double dotProduct = this.Dot(other);
            double magnitudes = this.Magnitude * other.Magnitude;
            return Math.Acos(dotProduct / magnitudes) * 180 / Math.PI;
        }

        public override string ToString()
        {
            return $"<{X}, {Y}>";
        }

        public override bool Equals(object? obj)
        {
            if (!(obj is Vector))
                return false;
            Vector other = (Vector)obj;
            return this.X == other.X && this.Y == other.Y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
}

}