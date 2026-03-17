namespace InclusiveFinanceApp.Api.Services.AI
{
    public class FinancialRecommendationService
    {
        public (string Recommendation, double ConfidenceScore)
            GenerateRecommendation(
                decimal monthlyIncome,
                decimal monthlySpending,
                decimal monthlySavings)
        {
            if (monthlyIncome <= 0)
            {
                return ("Insufficient data to generate recommendation", 0.0);
            }

            decimal spendingRatio = monthlySpending / monthlyIncome;
            decimal savingsRatio = monthlySavings / monthlyIncome;

            if (spendingRatio > 0.8m)
            {
                return ("High Risk: Overspending detected. Reduce expenses.", 0.35);
            }

            if (savingsRatio >= 0.2m)
            {
                return ("Good Financial Health. Continue current strategy.", 0.85);
            }

            return ("Moderate Risk: Increase savings for better stability.", 0.65);
        }
    }
}
