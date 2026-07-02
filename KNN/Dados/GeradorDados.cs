using KNN.Models;
using KNN.Util;

namespace KNN.Dados;

public class GeradorDados
{
    private readonly Random _rng;

    public GeradorDados(int semente = 42)
    {
        _rng = new Random(semente);
    }

    public List<Fruta> GerarFrutas(int porClasse = 150)
    {
        var frutas = new List<Fruta>();
        for (int i = 0; i < porClasse; i++)
        {
            frutas.Add(new Fruta(
                Estatistica.GerarNormal(_rng, 140, 16),
                Estatistica.GerarNormal(_rng, 7.0, 0.45),
                Classe.Maca));

            frutas.Add(new Fruta(
                Estatistica.GerarNormal(_rng, 195, 18),
                Estatistica.GerarNormal(_rng, 8.2, 0.45),
                Classe.Laranja));
        }
        return frutas;
    }

    public (List<Fruta> treino, List<Fruta> teste) SepararTreinoTeste(
        List<Fruta> dados, double proporcaoTeste = 0.30)
    {
        var embaralhado = dados.OrderBy(_ => _rng.Next()).ToList();
        int nTeste = (int)(embaralhado.Count * proporcaoTeste);
        var teste = embaralhado.Take(nTeste).ToList();
        var treino = embaralhado.Skip(nTeste).ToList();
        return (treino, teste);
    }
}
