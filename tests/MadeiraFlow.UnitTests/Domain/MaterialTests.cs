using System.Reflection;
using MadeiraFlow.Domain.Entities;

namespace MadeiraFlow.UnitTests.Domain;

public class MaterialTests
{
    [Fact]
    public void Baixar_QuantidadeDentroDoEstoque_ReduzirEstoque()
    {
        // Arrange
        var material = new Material("Pinus", "m²", 10m);
        // Act
        material.Baixar(3m);
        //Assert 
        Assert.Equal(7m, material.Estoque);
    }

    [Fact]
    public void Baixar_QuantidadeMaiorQueEstoque_LancaEscecaoEMantemEstoque()
    {
        //Arrange
        var material = new Material("Pinus", "m²", 2m);
        //Act e Assert
        Assert.Throws<InvalidOperationException>(()=> material.Baixar(5m));
        Assert.Equal(2m, material.Estoque);
    }
}