using KNN.Models;

namespace KNN.Ml;

public class MatrizConfusao
{
    public int MacaComoMaca { get; private set; }
    public int LaranjaComoLaranja { get; private set; }
    public int MacaComoLaranja { get; private set; }
    public int LaranjaComoMaca { get; private set; }

    public int Total => MacaComoMaca + LaranjaComoLaranja + MacaComoLaranja + LaranjaComoMaca;
    public double Acuracia => Total == 0 ? 0 : (double)(MacaComoMaca + LaranjaComoLaranja) / Total;

    public void Registrar(Classe real, Classe prevista)
    {
        if (real == Classe.Maca && prevista == Classe.Maca) MacaComoMaca++;
        else if (real == Classe.Laranja && prevista == Classe.Laranja) LaranjaComoLaranja++;
        else if (real == Classe.Maca && prevista == Classe.Laranja) MacaComoLaranja++;
        else if (real == Classe.Laranja && prevista == Classe.Maca) LaranjaComoMaca++;
    }

    public string ParaTexto()
    {
        return
            "                     Previsto Maca   Previsto Laranja\n" +
            $"  Real Maca      {MacaComoMaca,12}   {MacaComoLaranja,16}\n" +
            $"  Real Laranja   {LaranjaComoMaca,12}   {LaranjaComoLaranja,16}\n" +
            $"\n  Acuracia geral: {Acuracia * 100:F1}%";
    }
}
