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
        if(quantidade <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade deve ser maior que zero");

        if(Estoque < quantidade)
            throw new InvalidOperationException("Estoque insuficiente");
        
        Estoque -= quantidade;
    }
    public void DarEntrada(decimal quantidade)
    {
        if(quantidade <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade deve ser maior que zero");
  
        Estoque += quantidade;
    }
}