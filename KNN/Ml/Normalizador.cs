using KNN.Models;
using KNN.Util;

namespace KNN.Ml;

public class Normalizador
{
    public double PesoMedia { get; private set; }
    public double PesoDesvio { get; private set; }
    public double DiametroMedia { get; private set; }
    public double DiametroDesvio { get; private set; }

    public void Ajustar(List<Fruta> treino)
    {
        PesoMedia = treino.Average(f => f.Peso);
        PesoDesvio = Estatistica.DesvioPadrao(treino.Select(f => f.Peso), PesoMedia);
        DiametroMedia = treino.Average(f => f.Diametro);
        DiametroDesvio = Estatistica.DesvioPadrao(treino.Select(f => f.Diametro), DiametroMedia);
    }

    public double[] Transformar(Fruta f) => new[]
    {
        (f.Peso - PesoMedia) / PesoDesvio,
        (f.Diametro - DiametroMedia) / DiametroDesvio
    };
}
