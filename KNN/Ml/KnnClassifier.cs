using KNN.Models;
using KNN.Util;

namespace KNN.Ml;

public class KnnClassifier
{
    private readonly Normalizador _normalizador;
    private List<(double[] features, Classe classe)> _treino = new();

    public KnnClassifier(Normalizador normalizador)
    {
        _normalizador = normalizador;
    }

    public void Treinar(List<Fruta> treino)
    {
        _treino = treino
            .Select(f => (_normalizador.Transformar(f), f.Classe))
            .ToList();
    }

    public Classe Classificar(Fruta fruta, int k)
        => ClassificarVetor(_normalizador.Transformar(fruta), k);

    public Classe ClassificarVetor(double[] featuresNormalizadas, int k)
    {
        return _treino
            .Select(t => (dist: Estatistica.DistanciaEuclidiana(t.features, featuresNormalizadas), t.classe))
            .OrderBy(v => v.dist)
            .Take(k)
            .GroupBy(v => v.classe)
            .OrderByDescending(g => g.Count())
            .First().Key;
    }

    public List<Fruta> ObterVizinhos(Fruta fruta, int k, List<Fruta> candidatos)
    {
        double[] alvo = _normalizador.Transformar(fruta);
        return candidatos
            .Select(f => (f, dist: Estatistica.DistanciaEuclidiana(_normalizador.Transformar(f), alvo)))
            .OrderBy(v => v.dist)
            .Take(k)
            .Select(v => v.f)
            .ToList();
    }
}
