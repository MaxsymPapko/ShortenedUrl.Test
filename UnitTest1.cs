using UrlShortener.Api.Services;
using Xunit;

namespace UrlShortener.Test.Services
{
    public class ShortCodeGeneratorTests
    {
        [Fact]
        public void Generate_ReturnsNonNullSixCharacterString()
        {
            // Act
            var code = ShortCodeGenerator.Generate();

            // Assert
            Assert.NotNull(code);
            Assert.Equal(6, code.Length);
        }

        [Fact]
        public void Generate_ReturnsDifferentValuesOnMultipleCalls()
        {
            // Act
            var code1 = ShortCodeGenerator.Generate();
            var code2 = ShortCodeGenerator.Generate();

            // Assert
            Assert.NotEqual(code1, code2);
        }
    }
}
