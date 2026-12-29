namespace MadeiraFlow.Domain.Entities;

public class Material
{
    public string Nome { get; }
    public string Unidade { get; }
    public decimal Estoque { get; private set; }

    public Material(string nome, string unidade, decimal estoque)
    {
        Nome = nome;
        Unidade = unidade;
        Estoque = estoque;
    }

    public void Baixar(decimal quantidade)
    {
        Estoque -= quantidade;
    }
}