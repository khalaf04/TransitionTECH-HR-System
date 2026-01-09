namespace TransitionTECH.Infrastructure.Services;

public class SocialSecurityService
{
    // Jordanian Social Security Law rates
    private const decimal EMPLOYEE_CONTRIBUTION_RATE = 0.075m; // 7.5%
    private const decimal EMPLOYER_CONTRIBUTION_RATE_NORMAL = 0.1425m; // 14.25%
    private const decimal EMPLOYER_CONTRIBUTION_RATE_HAZARDOUS = 0.1525m; // 15.25%

    /// <summary>
    /// Calculates the employee's social security contribution (7.5% of base salary)
    /// </summary>
    /// <param name="baseSalary">The employee's base salary</param>
    /// <returns>The employee contribution amount</returns>
    public decimal CalculateEmployeeContribution(decimal baseSalary)
    {
        return baseSalary * EMPLOYEE_CONTRIBUTION_RATE;
    }

    /// <summary>
    /// Calculates the employer's social security contribution
    /// 14.25% for normal jobs, 15.25% for hazardous jobs
    /// </summary>
    /// <param name="baseSalary">The employee's base salary</param>
    /// <param name="isHazardous">Whether the job is classified as hazardous</param>
    /// <returns>The employer contribution amount</returns>
    public decimal CalculateEmployerContribution(decimal baseSalary, bool isHazardous)
    {
        var rate = isHazardous ? EMPLOYER_CONTRIBUTION_RATE_HAZARDOUS : EMPLOYER_CONTRIBUTION_RATE_NORMAL;
        return baseSalary * rate;
    }

    /// <summary>
    /// Calculates the total social security contribution (employee + employer)
    /// 21.75% for normal jobs (7.5% + 14.25%), 22.75% for hazardous jobs (7.5% + 15.25%)
    /// </summary>
    /// <param name="baseSalary">The employee's base salary</param>
    /// <param name="isHazardous">Whether the job is classified as hazardous</param>
    /// <returns>The total contribution amount</returns>
    public decimal GetTotalContribution(decimal baseSalary, bool isHazardous)
    {
        var employeeContribution = CalculateEmployeeContribution(baseSalary);
        var employerContribution = CalculateEmployerContribution(baseSalary, isHazardous);
        return employeeContribution + employerContribution;
    }
}
