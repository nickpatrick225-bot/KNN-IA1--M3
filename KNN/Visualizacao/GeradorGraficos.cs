using KNN.Ml;
using KNN.Models;
using ScottPlot;

namespace KNN.Visualizacao;

public class GeradorGraficos
{
    private readonly KnnClassifier _knn;
    private readonly Normalizador _normalizador;

    public GeradorGraficos(KnnClassifier knn, Normalizador normalizador)
    {
        _knn = knn;
        _normalizador = normalizador;
    }

    public void GerarTodos(List<Fruta> treino, int melhorK,
                           List<(int k, double acuracia)> acuraciasPorK,
                           Fruta frutaExemplo)
    {
        GraficoDados(treino);
        GraficoFronteira(treino, melhorK);
        GraficoVizinhos(treino, melhorK, frutaExemplo);
        GraficoAcuraciaPorK(acuraciasPorK);
    }

    private void GraficoDados(List<Fruta> treino)
    {
        var plt = new Plot();
        AdicionarPontosPorClasse(plt, treino, Colors.Red, Colors.Orange, 9);
        plt.Title("1) Dados de treino (por classe)");
        plt.XLabel("Peso (g)"); plt.YLabel("Diametro (cm)");
        plt.ShowLegend();
        plt.SavePng("1_dados.png", 700, 500);
    }

    private void GraficoFronteira(List<Fruta> treino, int k)
    {
        var plt = new Plot();
        double pMin = treino.Min(f => f.Peso) - 15, pMax = treino.Max(f => f.Peso) + 15;
        double dMin = treino.Min(f => f.Diametro) - 0.6, dMax = treino.Max(f => f.Diametro) + 0.6;

        var macaX = new List<double>(); var macaY = new List<double>();
        var larX = new List<double>(); var larY = new List<double>();
        const int passos = 60;
        for (int i = 0; i <= passos; i++)
            for (int j = 0; j <= passos; j++)
            {
                double peso = pMin + (pMax - pMin) * i / passos;
                double dia = dMin + (dMax - dMin) * j / passos;
                double[] xn =
                {
                    (peso - _normalizador.PesoMedia) / _normalizador.PesoDesvio,
                    (dia - _normalizador.DiametroMedia) / _normalizador.DiametroDesvio
                };
                if (_knn.ClassificarVetor(xn, k) == Classe.Maca) { macaX.Add(peso); macaY.Add(dia); }
                else { larX.Add(peso); larY.Add(dia); }
            }

        var fm = plt.Add.ScatterPoints(macaX.ToArray(), macaY.ToArray());
        fm.Color = Colors.Red.WithAlpha(0.12); fm.MarkerSize = 5;
        var fl = plt.Add.ScatterPoints(larX.ToArray(), larY.ToArray());
        fl.Color = Colors.Orange.WithAlpha(0.12); fl.MarkerSize = 5;

        AdicionarPontosPorClasse(plt, treino, Colors.DarkRed, Colors.Orange, 9);
        plt.Title($"2) Fronteira de decisao (K = {k})");
        plt.XLabel("Peso (g)"); plt.YLabel("Diametro (cm)");
        plt.ShowLegend();
        plt.SavePng("2_fronteira.png", 700, 500);
    }

    private void GraficoVizinhos(List<Fruta> treino, int k, Fruta frutaNova)
    {
        var plt = new Plot();
        AdicionarPontosPorClasse(plt, treino, Colors.Red, Colors.Orange, 8);

        var vizinhos = _knn.ObterVizinhos(frutaNova, k, treino);
        var vz = plt.Add.ScatterPoints(
            vizinhos.Select(f => f.Peso).ToArray(),
            vizinhos.Select(f => f.Diametro).ToArray());
        vz.LegendText = $"{k} vizinhos mais proximos";
        vz.Color = Colors.Blue; vz.MarkerSize = 15; vz.MarkerShape = MarkerShape.OpenCircle;

        var nova = plt.Add.ScatterPoints(new[] { frutaNova.Peso }, new[] { frutaNova.Diametro });
        nova.LegendText = "Fruta nova (a classificar)";
        nova.Color = Colors.Black; nova.MarkerSize = 14; nova.MarkerShape = MarkerShape.FilledDiamond;

        plt.Title($"3) Classificando uma fruta nova pelos {k} vizinhos");
        plt.XLabel("Peso (g)"); plt.YLabel("Diametro (cm)");
        plt.ShowLegend();
        plt.SavePng("3_vizinhos.png", 700, 500);
    }

    private void GraficoAcuraciaPorK(List<(int k, double acuracia)> resultados)
    {
        var plt = new Plot();
        var curva = plt.Add.Scatter(
            resultados.Select(r => (double)r.k).ToArray(),
            resultados.Select(r => r.acuracia * 100).ToArray());
        curva.LineWidth = 2; curva.MarkerSize = 8;
        plt.Title("4) Acuracia por valor de K");
        plt.XLabel("K (numero de vizinhos)"); plt.YLabel("Acuracia (%)");
        plt.SavePng("4_acuracia_k.png", 700, 500);
    }

    private static void AdicionarPontosPorClasse(Plot plt, List<Fruta> treino,
        Color corMaca, Color corLaranja, float tamanho)
    {
        var maca = treino.Where(f => f.Classe == Classe.Maca).ToList();
        var laranja = treino.Where(f => f.Classe == Classe.Laranja).ToList();

        var m = plt.Add.ScatterPoints(
            maca.Select(f => f.Peso).ToArray(), maca.Select(f => f.Diametro).ToArray());
        m.LegendText = "Maca"; m.Color = corMaca; m.MarkerSize = tamanho;

        var l = plt.Add.ScatterPoints(
            laranja.Select(f => f.Peso).ToArray(), laranja.Select(f => f.Diametro).ToArray());
        l.LegendText = "Laranja"; l.Color = corLaranja; l.MarkerSize = tamanho;
    }
}
