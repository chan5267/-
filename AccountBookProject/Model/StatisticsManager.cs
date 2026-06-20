using System.Collections.Generic;
using System.Linq;

namespace AccountBookProject.Model
{
    // LINQ를 이용해 합계와 카테고리별 통계를 계산하는 클래스
    public class StatisticsManager
    {
        public decimal TotalIncome { get; set; }

        public decimal TotalExpense { get; set; }

        public decimal Balance { get; set; }

        public decimal CalculateTotalIncome(IEnumerable<TransactionBase> transactions)
        {
            TotalIncome = transactions
                .Where(t => t.TransactionType == "수입")
                .Sum(t => t.Amount);

            return TotalIncome;
        }

        public decimal CalculateTotalExpense(IEnumerable<TransactionBase> transactions)
        {
            TotalExpense = transactions
                .Where(t => t.TransactionType == "지출")
                .Sum(t => t.Amount);

            return TotalExpense;
        }

        public decimal CalculateBalance(IEnumerable<TransactionBase> transactions)
        {
            Balance = CalculateTotalIncome(transactions) - CalculateTotalExpense(transactions);
            return Balance;
        }

        public Dictionary<string, decimal> CalculateExpenseByCategory(IEnumerable<TransactionBase> transactions)
        {
            // LINQ GroupBy 사용
            return transactions
                .Where(t => t.TransactionType == "지출")
                .GroupBy(t => t.CategoryName)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }
    }
}
