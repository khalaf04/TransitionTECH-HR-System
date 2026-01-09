using TransitionTECH.Infrastructure.Services;
using Xunit;

namespace TransitionTECH.Infrastructure.Tests.Services;

public class SocialSecurityServiceTests
{
    private readonly SocialSecurityService _service;

    public SocialSecurityServiceTests()
    {
        _service = new SocialSecurityService();
    }

    [Theory]
    [InlineData(1000, 75)]      // 1000 * 7.5% = 75
    [InlineData(2000, 150)]     // 2000 * 7.5% = 150
    [InlineData(5000, 375)]     // 5000 * 7.5% = 375
    [InlineData(10000, 750)]    // 10000 * 7.5% = 750
    [InlineData(500.50, 37.5375)] // Test with decimals
    public void CalculateEmployeeContribution_ShouldReturn7Point5Percent(decimal baseSalary, decimal expected)
    {
        // Act
        var result = _service.CalculateEmployeeContribution(baseSalary);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1000, false, 142.5)]    // 1000 * 14.25% = 142.5
    [InlineData(2000, false, 285)]      // 2000 * 14.25% = 285
    [InlineData(5000, false, 712.5)]    // 5000 * 14.25% = 712.5
    [InlineData(10000, false, 1425)]    // 10000 * 14.25% = 1425
    public void CalculateEmployerContribution_NormalJob_ShouldReturn14Point25Percent(decimal baseSalary, bool isHazardous, decimal expected)
    {
        // Act
        var result = _service.CalculateEmployerContribution(baseSalary, isHazardous);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1000, true, 152.5)]     // 1000 * 15.25% = 152.5
    [InlineData(2000, true, 305)]       // 2000 * 15.25% = 305
    [InlineData(5000, true, 762.5)]     // 5000 * 15.25% = 762.5
    [InlineData(10000, true, 1525)]     // 10000 * 15.25% = 1525
    public void CalculateEmployerContribution_HazardousJob_ShouldReturn15Point25Percent(decimal baseSalary, bool isHazardous, decimal expected)
    {
        // Act
        var result = _service.CalculateEmployerContribution(baseSalary, isHazardous);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1000, false, 217.5)]    // 75 + 142.5 = 217.5 (21.75%)
    [InlineData(2000, false, 435)]      // 150 + 285 = 435 (21.75%)
    [InlineData(5000, false, 1087.5)]   // 375 + 712.5 = 1087.5 (21.75%)
    [InlineData(10000, false, 2175)]    // 750 + 1425 = 2175 (21.75%)
    public void GetTotalContribution_NormalJob_ShouldReturn21Point75Percent(decimal baseSalary, bool isHazardous, decimal expected)
    {
        // Act
        var result = _service.GetTotalContribution(baseSalary, isHazardous);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1000, true, 227.5)]     // 75 + 152.5 = 227.5 (22.75%)
    [InlineData(2000, true, 455)]       // 150 + 305 = 455 (22.75%)
    [InlineData(5000, true, 1137.5)]    // 375 + 762.5 = 1137.5 (22.75%)
    [InlineData(10000, true, 2275)]     // 750 + 1525 = 2275 (22.75%)
    public void GetTotalContribution_HazardousJob_ShouldReturn22Point75Percent(decimal baseSalary, bool isHazardous, decimal expected)
    {
        // Act
        var result = _service.GetTotalContribution(baseSalary, isHazardous);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateEmployeeContribution_ZeroSalary_ShouldReturnZero()
    {
        // Act
        var result = _service.CalculateEmployeeContribution(0);

        // Assert
        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CalculateEmployerContribution_ZeroSalary_ShouldReturnZero(bool isHazardous)
    {
        // Act
        var result = _service.CalculateEmployerContribution(0, isHazardous);

        // Assert
        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GetTotalContribution_ZeroSalary_ShouldReturnZero(bool isHazardous)
    {
        // Act
        var result = _service.GetTotalContribution(0, isHazardous);

        // Assert
        Assert.Equal(0, result);
    }
}
