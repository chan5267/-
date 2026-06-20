using AccountBookProject.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace AccountBookProject.ViewModel
{
    // 메인 화면의 거래 목록, 필터, 요약 정보를 관리하는 ViewModel
    public class MainViewModel : Notifier
    {
        private readonly AccountBook accountBook;
        private readonly FileManager fileManager;
        private readonly StatisticsManager statisticsManager;

        private TransactionBase selectedTransaction;
        private string selectedMonth;
        private string selectedCategory;
        private decimal totalIncome;
        private decimal totalExpense;
        private decimal balance;
        private decimal monthlyBudget;
        private string budgetStatus;
        private Budget currentBudget;

        public User LoginUser { get; set; }

        public ObservableCollection<TransactionBase> TransactionList { get; set; }

        public ObservableCollection<string> MonthList { get; set; }

        public ObservableCollection<string> CategoryList { get; set; }

        public TransactionBase SelectedTransaction
        {
            get { return selectedTransaction; }
            set { SetProperty(ref selectedTransaction, value); }
        }

        public string SelectedMonth
        {
            get { return selectedMonth; }
            set
            {
                if (SetProperty(ref selectedMonth, value))
                {
                    FilterByMonth();
                }
            }
        }

        public string SelectedCategory
        {
            get { return selectedCategory; }
            set
            {
                if (SetProperty(ref selectedCategory, value))
                {
                    FilterByCategory();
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

        public MainViewModel(User loginUser)
        {
            LoginUser = loginUser;

            accountBook = new AccountBook();
            fileManager = new FileManager();
            statisticsManager = new StatisticsManager();

            TransactionList = new ObservableCollection<TransactionBase>();
            MonthList = new ObservableCollection<string>();
            CategoryList = new ObservableCollection<string>();

            MakeDefaultMonthList();
            MakeDefaultCategoryList();

            selectedMonth = DateTime.Today.ToString("yyyy-MM");
            selectedCategory = "전체";
            monthlyBudget = 0;
            currentBudget = new Budget
            {
                Month = selectedMonth,
                LimitAmount = 0
            };

            Load();
        }

        private void MakeDefaultMonthList()
        {
            MonthList.Clear();
            MonthList.Add("전체");

            int startYear = DateTime.Today.Year - 1;
            int endYear = DateTime.Today.Year + 1;

            for (int year = startYear; year <= endYear; year++)
            {
                for (int month = 1; month <= 12; month++)
                {
                    MonthList.Add($"{year}-{month:00}");
                }
            }
        }

        private void MakeDefaultCategoryList()
        {
            CategoryList.Clear();

            List<Category> categories = new List<Category>
            {
                new Category { Name = "전체", Type = "전체" },
                new Category { Name = "용돈", Type = "수입" },
                new Category { Name = "알바비", Type = "수입" },
                new Category { Name = "장학금", Type = "수입" },
                new Category { Name = "식비", Type = "지출" },
                new Category { Name = "교통", Type = "지출" },
                new Category { Name = "월세", Type = "지출" },
                new Category { Name = "공과금", Type = "지출" },
                new Category { Name = "쇼핑", Type = "지출" },
                new Category { Name = "카페", Type = "지출" },
                new Category { Name = "기타", Type = "공통" }
            };

            foreach (string categoryName in categories.Select(c => c.Name).Distinct())
            {
                CategoryList.Add(categoryName);
            }
        }

        public List<TransactionBase> GetAllTransactions()
        {
            return accountBook.TransactionList.ToList();
        }

        public void AddTransaction(TransactionBase transaction)
        {
            accountBook.AddTransaction(transaction);
            AddMonthIfNotExists(transaction.Date.ToString("yyyy-MM"));
            ApplyFilter();
        }

        public void UpdateTransaction(TransactionBase transaction)
        {
            accountBook.UpdateTransaction(transaction);
            AddMonthIfNotExists(transaction.Date.ToString("yyyy-MM"));
            ApplyFilter();
        }

        public bool DeleteTransaction()
        {
            if (SelectedTransaction == null)
            {
                return false;
            }

            TransactionBase target = accountBook.TransactionList.FirstOrDefault(t => t.Id == SelectedTransaction.Id);

            if (target != null)
            {
                accountBook.DeleteTransaction(target);
                SelectedTransaction = null;
                ApplyFilter();
                return true;
            }

            return false;
        }

        public void FilterByMonth()
        {
            ApplyFilter();
        }

        public void FilterByCategory()
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<TransactionBase> query = accountBook.TransactionList;

            // 월별 조회 LINQ
            if (!string.IsNullOrWhiteSpace(SelectedMonth) && SelectedMonth != "전체")
            {
                query = query.Where(t => t.Date.ToString("yyyy-MM") == SelectedMonth);
            }

            // 카테고리 필터 LINQ
            if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != "전체")
            {
                query = query.Where(t => t.CategoryName == SelectedCategory);
            }

            List<TransactionBase> filteredList = query
                .OrderByDescending(t => t.Date)
                .ToList();

            TransactionList.Clear();

            foreach (TransactionBase transaction in filteredList)
            {
                TransactionList.Add(transaction);
            }

            RefreshSummary();
        }

        public void RefreshSummary()
        {
            // 현재 화면에 보이는 거래 기준으로 요약 계산
            TotalIncome = statisticsManager.CalculateTotalIncome(TransactionList);
            TotalExpense = statisticsManager.CalculateTotalExpense(TransactionList);
            Balance = statisticsManager.CalculateBalance(TransactionList);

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
        }

        public void SetBudget(decimal amount)
        {
            MonthlyBudget = amount;

            currentBudget = new Budget
            {
                Month = SelectedMonth,
                LimitAmount = amount
            };

            RefreshSummary();
        }

        public void Save()
        {
            fileManager.SaveTransactions(accountBook.TransactionList);
        }

        public void Load()
        {
            ObservableCollection<TransactionBase> loadedList = fileManager.LoadTransactions();

            accountBook.TransactionList.Clear();

            foreach (TransactionBase transaction in loadedList)
            {
                accountBook.TransactionList.Add(transaction);
                AddMonthIfNotExists(transaction.Date.ToString("yyyy-MM"));
            }

            ApplyFilter();
        }

        private void AddMonthIfNotExists(string month)
        {
            if (!MonthList.Contains(month))
            {
                MonthList.Add(month);
            }
        }
    }
}
