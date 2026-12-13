// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;
// ========== VALIDATION =========

bool isValid = true;
string errorMessage = "";

//   the checks (Task 2)
if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}


if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;
    decimal commissionRate;
    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement >= 50m && targetAchievement < 100m)
    {
        commissionRate = 2m;
    }
    else if (targetAchievement >= 100m && targetAchievement < 150m)
    {
        commissionRate = 5m;
    }
    else
    {
        commissionRate = 8m;
    }

    decimal originalCommission = netSales * commissionRate / 100m;
    decimal returnRate;
    if (grossSales == 0m)
    {
        returnRate = 0m;
    }
    else
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }
    //

    decimal commissionDeduction;
    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 50m / 100m;
    }
    else
    {
        commissionDeduction = 0m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;
    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
    string performanceStatus;
    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    //   net sales (T1) · commission (T3)
    //   return rate + penalty (T4)
    //   bonus + final compensation (T5)
    // ========== REPORT ==========

    Console.WriteLine("==================================================");
    Console.WriteLine(" MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name : {employeeName}");
    Console.WriteLine($"Basic Salary : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate : {commissionRate:N0}%");
    Console.WriteLine($"Original Commission : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status : {performanceStatus}");
    Console.WriteLine("==================================================");




}
else
{
    //   print errorMessage
}
//
