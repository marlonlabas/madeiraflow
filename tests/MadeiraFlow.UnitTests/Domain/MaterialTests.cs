using System.Reflection;
using MadeiraFlow.Domain.Entities;

namespace MadeiraFlow.UnitTests.Domain;

public class MaterialTests
{
    [Fact]
    public void Baixar_QuantidadeDentroDoEstoque_ReduzirEstoque()
    {
        // Arrange
        var material = new MaterialTests ("Pinus", "m²", 10m);
        // Act
        material.Baixar(3m);
        //Assert 
        Assert.Equal(7m, material.Estoque);
    }
}