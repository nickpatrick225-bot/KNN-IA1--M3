namespace KNN.Models;

public record Fruta(double Peso, double Diametro, Classe Classe)
{
    public double[] ParaVetor() => new[] { Peso, Diametro };
}

public enum Classe
{
    Desconhecida = -1,
    Maca = 0,
    Laranja = 1
}
