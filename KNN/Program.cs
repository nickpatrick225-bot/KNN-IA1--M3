using KNN.Dados;
using KNN.Ml;
using KNN.Models;
using KNN.Visualizacao;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var gerador = new GeradorDados(semente: 42);
List<Fruta> dados = gerador.GerarFrutas(porClasse: 150);
var (treino, teste) = gerador.SepararTreinoTeste(dados, proporcaoTeste: 0.30);

Titulo("CONJUNTO DE DADOS");
Console.WriteLine($"  {dados.Count} frutas geradas (150 macas e 150 laranjas).");
Console.WriteLine("  Features: peso (g) e diametro (cm).");
Console.WriteLine("  Exemplo de 6 amostras:");
foreach (var f in dados.Take(3).Concat(dados.TakeLast(3)))
    Console.WriteLine($"    peso={f.Peso,6:F1} g | diametro={f.Diametro,4:F1} cm -> {f.Classe}");

Titulo("SEPARACAO DOS DADOS");
Console.WriteLine($"  Treino: {treino.Count} frutas  |  Teste: {teste.Count} frutas");

var normalizador = new Normalizador();
normalizador.Ajustar(treino);

Titulo("NORMALIZACAO (z-score)");
Console.WriteLine($"  Peso:     media={normalizador.PesoMedia:F1} g   desvio={normalizador.PesoDesvio:F1} g");
Console.WriteLine($"  Diametro: media={normalizador.DiametroMedia:F2} cm  desvio={normalizador.DiametroDesvio:F2} cm");

var knn = new KnnClassifier(normalizador);
knn.Treinar(treino);

var avaliador = new AvaliadorModelo(knn);
var acuraciasPorK = avaliador.TestarValoresDeK(teste, kMaximo: 15);
int melhorK = avaliador.EscolherMelhorK(acuraciasPorK);

Titulo("ESCOLHA DO K (acuracia por valor de K)");
foreach (var (k, acc) in acuraciasPorK)
    Console.WriteLine($"  K = {k,2}  ->  acuracia = {acc * 100,5:F1}%");
Console.WriteLine($"\n  Melhor K escolhido: {melhorK}");

var matriz = avaliador.GerarMatrizConfusao(teste, melhorK);
Titulo($"MATRIZ DE CONFUSAO (K = {melhorK}, teste)");
Console.WriteLine(matriz.ParaTexto());

Titulo("CLASSIFICANDO FRUTAS NOVAS");
var novas = new[]
{
    new Fruta(150, 7.2, Classe.Desconhecida),
    new Fruta(195, 8.3, Classe.Desconhecida),
    new Fruta(175, 7.7, Classe.Desconhecida)
};
foreach (var f in novas)
    Console.WriteLine($"  peso={f.Peso,5:F0} g, diametro={f.Diametro:F1} cm -> {knn.Classificar(f, melhorK)}");

var graficos = new GeradorGraficos(knn, normalizador);
graficos.GerarTodos(treino, melhorK, acuraciasPorK, novas[2]);
Console.WriteLine("\nGraficos salvos: 1_dados.png, 2_fronteira.png, 3_vizinhos.png, 4_acuracia_k.png");

static void Titulo(string texto)
{
    Console.WriteLine("\n" + new string('=', 62));
    Console.WriteLine(" " + texto);
    Console.WriteLine(new string('=', 62));
}
