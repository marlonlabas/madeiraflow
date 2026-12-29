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

    private static void ValidarQuantidade(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade deve ser maior que zero");
    }

    public void Baixar(decimal quantidade)
    {
        ValidarQuantidade(quantidade);

        if (Estoque < quantidade)
            throw new InvalidOperationException("Estoque insuficiente");

        Estoque -= quantidade;
    }
    public void DarEntrada(decimal quantidade)
    {
        ValidarQuantidade(quantidade);

        Estoque += quantidade;
    }
}