using KNN.Models;

namespace KNN.Ml;

public class AvaliadorModelo
{
    private readonly KnnClassifier _knn;

    public AvaliadorModelo(KnnClassifier knn)
    {
        _knn = knn;
    }

    public double CalcularAcuracia(List<Fruta> teste, int k)
    {
        int acertos = teste.Count(f => _knn.Classificar(f, k) == f.Classe);
        return (double)acertos / teste.Count;
    }

    public List<(int k, double acuracia)> TestarValoresDeK(List<Fruta> teste, int kMaximo = 15)
    {
        var resultados = new List<(int, double)>();
        for (int k = 1; k <= kMaximo; k += 2)
            resultados.Add((k, CalcularAcuracia(teste, k)));
        return resultados;
    }

    public int EscolherMelhorK(List<(int k, double acuracia)> resultados)
    {
        int melhorK = resultados[0].k;
        double melhorAcc = -1;
        foreach (var (k, acc) in resultados)
            if (acc > melhorAcc) { melhorAcc = acc; melhorK = k; }
        return melhorK;
    }

    public MatrizConfusao GerarMatrizConfusao(List<Fruta> teste, int k)
    {
        var matriz = new MatrizConfusao();
        foreach (var f in teste)
            matriz.Registrar(f.Classe, _knn.Classificar(f, k));
        return matriz;
    }
}
