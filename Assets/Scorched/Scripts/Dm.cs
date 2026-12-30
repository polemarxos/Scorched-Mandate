using System;

namespace Scorched
{
    /// <summary>
    /// Sine, arc tangent, logarithm and power out of plain additions and multiplications. Those of the system may differ in the last digit between processors,
    /// and then one online battle would slowly become two different ones.
    /// </summary>
    public static class Dm
    {
        const double H = 1.5707963267948966, P1 = 1.57079632673412561417e+00, P1t = 6.07710050650619224932e-11, L2 = 0.693147180559945309417;
        static double Ks(double x) { double z = x * x; return x + x * z * (-1.66666666666666324348e-01 + z * (8.33333333332248946124e-03 + z * (-1.98412698298579493134e-04 + z * (2.75573137070700676789e-06 + z * (-2.50507602534068634195e-08 + z * 1.58969099521155010221e-10))))); }
        static double Kc(double x) { double z = x * x; return 1 - .5 * z + z * z * (4.16666666666666019037e-02 + z * (-1.38888888888741095749e-03 + z * (2.48015872894767294178e-05 + z * (-2.75573143513906633035e-07 + z * (2.08757232129817482790e-09 + z * -1.13596475577881948265e-11))))); }
        static bool Bad(double x) => double.IsNaN(x) || double.IsInfinity(x);
        public static double Sin(double x) { if (Bad(x)) return 0; double k = Math.Floor(x / H + .5), r = x - k * P1 - k * P1t; int q = (int)((long)k & 3); return q == 0 ? Ks(r) : q == 1 ? Kc(r) : q == 2 ? -Ks(r) : -Kc(r); }
        public static double Cos(double x) { if (Bad(x)) return 1; double k = Math.Floor(x / H + .5), r = x - k * P1 - k * P1t; int q = (int)((long)k & 3); return q == 0 ? Kc(r) : q == 1 ? -Ks(r) : q == 2 ? -Kc(r) : Ks(r); }
        static double Atan(double x)
        {
            if (x < 0) return -Atan(-x); double b = 0; if (x > 2.414213562373095) { b = H; x = -1 / x; } else if (x > .4142135623730950) { b = H / 2; x = (x - 1) / (x + 1); }
            double z = x * x, p = (((-8.750608600031904122785e-1 * z - 1.615753718733365076637e1) * z - 7.500855792314704667340e1) * z - 1.228866684490136173410e2) * z - 6.485021904942025371773e1, q = ((((z + 2.485846490142306297962e1) * z + 1.650270098316988542046e2) * z + 4.328810604912902668951e2) * z + 4.853903996359136964868e2) * z + 1.945506571482613964425e2; return b + x + x * z * p / q;
        }
        public static double Atan2(double y, double x) { if (x == 0) return y > 0 ? H : y < 0 ? -H : 0; double a = Atan(y / x); return x > 0 ? a : y >= 0 ? a + Math.PI : a - Math.PI; }
        public static double Log(double x) { if (x <= 0) return -1e9; int e = 0; while (x > 1.4142135623730951) { x *= .5; e++; } while (x < .7071067811865476) { x *= 2; e--; } double f = (x - 1) / (x + 1), z = f * f, s = 0; for (int i = 25; i >= 1; i -= 2) s = s * z + 1.0 / i; return e * L2 + 2 * f * s; }
        public static double Log10(double x) => Log(x) * .43429448190325182765;
        public static double Exp(double x) { double k = Math.Floor(x / L2 + .5), r = x - k * L2, s = 1; for (int i = 18; i >= 1; i--) s = 1 + r * s / i; int n = (int)k; while (n > 0) { s *= 2; n--; } while (n < 0) { s *= .5; n++; } return s; }
        public static double Pow(double a, double b) => a <= 0 ? 0 : Exp(b * Log(a));
    }
}
