using Xunit;
using httpValidaCpf;

namespace HttpValidaCpf.Tests
{
    public class ValidaCpfTests
    {
    [Theory]
    [InlineData("52998224725", true)] // exemplo válido
    [InlineData("529.982.247-25", true)] // formatado válido
    [InlineData("00000000000", true)] // todos zeros (aceito por requisito)
    [InlineData("11111111111", false)] // sequência repetida inválida
    [InlineData("12345678909", true)] // checksum válido
        public void ValidaCPF_VariosCasos(string cpf, bool esperado)
        {
            bool resultado = FnValidaCpf.ValidaCPF(cpf);
            Assert.Equal(esperado, resultado);
        }
    }
}
