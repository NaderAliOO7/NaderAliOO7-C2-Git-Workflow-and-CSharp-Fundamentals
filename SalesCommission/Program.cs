// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = netSales / monthlyTarget * 100;

    decimal commissionRate;
    if (targetAchievement >= 150)
    {
        commissionRate = 8;
    }
    else if (targetAchievement >= 100)
    {
        commissionRate = 5;
    }
    else if (targetAchievement >= 50)
    {
        commissionRate = 2;
    }
    else
    {
        commissionRate = 0;
    }

    decimal originalCommission = netSales * commissionRate / 100;

    // ========== REPORT ==========

    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
    Console.WriteLine(errorMessage);
}