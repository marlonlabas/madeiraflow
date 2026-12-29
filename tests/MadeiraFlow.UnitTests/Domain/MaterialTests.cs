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
    public void Baixar_QuantidadeMaiorQueEstoque_LancaExcecaoEMantemEstoque()
    {
        //Arrange
        var material = new Material("Pinus", "m²", 2m);
        //Act e Assert
        Assert.Throws<InvalidOperationException>(() => material.Baixar(5m));
        Assert.Equal(2m, material.Estoque);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-2.5)]
    public void Baixar_QuantidadeZeroOuNegativa_LancaExcecao(double quantidade)
    {
        //Arrange
        var material = new Material("Pinus", "m²", 10m);
        //Act e Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => material.Baixar((decimal)quantidade));
        Assert.Equal(10m, material.Estoque);
    }

    [Fact]
    public void DarEntrada_QuantidadePositiva_AumentaEstoque()
    {
        // Arrange
        var material = new Material("Pinus", "m²", 10m);
        // Act
        material.DarEntrada(4m);
        // Assert
        Assert.Equal(14m, material.Estoque);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-2.5)]
    public void DarEntrada_QuantidadeZeroOuNegativa_LancaExcecao(double quantidade)
    {
        // Arrange
        var material = new Material("Pinus", "m²", 10m);
        // Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => material.DarEntrada((decimal)quantidade));
        Assert.Equal(10m, material.Estoque);
    }
}