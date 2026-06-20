using AccountBookProject.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace AccountBookProject.ViewModel
{
    // 통계 화면의 월별 합계와 카테고리별 지출 통계를 관리하는 ViewModel
    public class StatisticsViewModel : Notifier
    {
        private readonly List<TransactionBase> allTransactions;
        private readonly StatisticsManager statisticsManager;

        private string selectedMonth;
        private decimal totalIncome;
        private decimal totalExpense;
        private decimal balance;
        private decimal monthlyBudget;
        private string budgetStatus;

        public ObservableCollection<string> MonthList { get; set; }

        public ObservableCollection<KeyValuePair<string, decimal>> CategoryExpenseList { get; set; }

        public string SelectedMonth
        {
            get { return selectedMonth; }
            set
            {
                if (SetProperty(ref selectedMonth, value))
                {
                    RefreshStatistics();
                }
            }
        }

        public decimal TotalIncome
        {
            get { return totalIncome; }
            set { SetProperty(ref totalIncome, value); }
        }

        public decimal TotalExpense
        {
            get { return totalExpense; }
            set { SetProperty(ref totalExpense, value); }
        }

        public decimal Balance
        {
            get { return balance; }
            set { SetProperty(ref balance, value); }
        }

        public decimal MonthlyBudget
        {
            get { return monthlyBudget; }
            set { SetProperty(ref monthlyBudget, value); }
        }

        public string BudgetStatus
        {
            get { return budgetStatus; }
            set { SetProperty(ref budgetStatus, value); }
        }

        public StatisticsViewModel(List<TransactionBase> transactions, string defaultMonth, decimal budget)
        {
            allTransactions = transactions;
            statisticsManager = new StatisticsManager();

            MonthList = new ObservableCollection<string>();
            CategoryExpenseList = new ObservableCollection<KeyValuePair<string, decimal>>();

            MonthlyBudget = budget;

            MonthList.Add("전체");

            foreach (string month in allTransactions.Select(t => t.Date.ToString("yyyy-MM")).Distinct().OrderBy(m => m))
            {
                MonthList.Add(month);
            }

            if (!MonthList.Contains(defaultMonth))
            {
                MonthList.Add(defaultMonth);
            }

            selectedMonth = defaultMonth;
            RefreshStatistics();
        }

        public void RefreshStatistics()
        {
            IEnumerable<TransactionBase> query = allTransactions;

            if (!string.IsNullOrWhiteSpace(SelectedMonth) && SelectedMonth != "전체")
            {
                query = query.Where(t => t.Date.ToString("yyyy-MM") == SelectedMonth);
            }

            List<TransactionBase> selectedTransactions = query.ToList();

            TotalIncome = statisticsManager.CalculateTotalIncome(selectedTransactions);
            TotalExpense = statisticsManager.CalculateTotalExpense(selectedTransactions);
            Balance = statisticsManager.CalculateBalance(selectedTransactions);

            if (MonthlyBudget <= 0)
            {
                BudgetStatus = "예산 미설정";
            }
            else if (TotalExpense > MonthlyBudget)
            {
                BudgetStatus = $"예산 초과 ({TotalExpense - MonthlyBudget:N0}원 초과)";
            }
            else
            {
                BudgetStatus = $"예산 이내 ({MonthlyBudget - TotalExpense:N0}원 남음)";
            }

            CategoryExpenseList.Clear();

            // LINQ GroupBy 결과를 ListView에 표시
            Dictionary<string, decimal> categoryData = statisticsManager.CalculateExpenseByCategory(selectedTransactions);

            foreach (KeyValuePair<string, decimal> item in categoryData.OrderByDescending(i => i.Value))
            {
                CategoryExpenseList.Add(item);
            }
        }
    }
}
