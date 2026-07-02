namespace KNN.Util;

public static class Estatistica
{
    public static double DesvioPadrao(IEnumerable<double> valores, double media)
    {
        double[] v = valores.ToArray();
        double soma = v.Sum(x => (x - media) * (x - media));
        return Math.Sqrt(soma / v.Length);
    }

    public static double DistanciaEuclidiana(double[] a, double[] b)
    {
        double soma = 0;
        for (int i = 0; i < a.Length; i++)
            soma += (a[i] - b[i]) * (a[i] - b[i]);
        return Math.Sqrt(soma);
    }

    public static double GerarNormal(Random rng, double media, double desvio)
    {
        double u1 = 1.0 - rng.NextDouble();
        double u2 = 1.0 - rng.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return media + desvio * z;
    }
}
