using AccountBookProject.Model;
using System;
using System.Collections.ObjectModel;

namespace AccountBookProject.ViewModel
{
    // 거래 추가/수정 화면에서 입력값을 관리하는 ViewModel
    public class TransactionViewModel : Notifier
    {
        private string transactionType;
        private string amountText;
        private DateTime selectedDate;
        private string categoryName;
        private string detailType;
        private string memo;
        private string detailLabel;

        public TransactionBase EditTarget { get; set; }

        public ObservableCollection<string> TypeList { get; set; }

        public ObservableCollection<string> CategoryList { get; set; }

        public ObservableCollection<string> DetailTypeList { get; set; }

        public string TransactionType
        {
            get { return transactionType; }
            set
            {
                if (SetProperty(ref transactionType, value))
                {
                    ResetComboBoxItems();
                }
            }
        }

        public string AmountText
        {
            get { return amountText; }
            set { SetProperty(ref amountText, value); }
        }

        public DateTime SelectedDate
        {
            get { return selectedDate; }
            set { SetProperty(ref selectedDate, value); }
        }

        public string CategoryName
        {
            get { return categoryName; }
            set { SetProperty(ref categoryName, value); }
        }

        public string DetailType
        {
            get { return detailType; }
            set { SetProperty(ref detailType, value); }
        }

        public string Memo
        {
            get { return memo; }
            set { SetProperty(ref memo, value); }
        }

        public string DetailLabel
        {
            get { return detailLabel; }
            set { SetProperty(ref detailLabel, value); }
        }

        public TransactionViewModel(string defaultType)
        {
            TypeList = new ObservableCollection<string> { "수입", "지출" };
            CategoryList = new ObservableCollection<string>();
            DetailTypeList = new ObservableCollection<string>();

            selectedDate = DateTime.Today;
            amountText = "";
            memo = "";
            transactionType = defaultType;

            ResetComboBoxItems();
        }

        public TransactionViewModel(TransactionBase editTarget)
        {
            TypeList = new ObservableCollection<string> { "수입", "지출" };
            CategoryList = new ObservableCollection<string>();
            DetailTypeList = new ObservableCollection<string>();

            EditTarget = editTarget;
            transactionType = editTarget.TransactionType;
            amountText = editTarget.Amount.ToString();
            selectedDate = editTarget.Date;
            memo = editTarget.Memo;

            ResetComboBoxItems();

            CategoryName = editTarget.CategoryName;

            if (editTarget is IncomeTransaction income)
            {
                DetailType = income.IncomeType;
            }
            else if (editTarget is ExpenseTransaction expense)
            {
                DetailType = expense.PaymentMethod;
            }
        }

        private void ResetComboBoxItems()
        {
            if (CategoryList == null || DetailTypeList == null)
            {
                return;
            }

            CategoryList.Clear();
            DetailTypeList.Clear();

            if (TransactionType == "수입")
            {
                DetailLabel = "수입유형";

                CategoryList.Add("용돈");
                CategoryList.Add("알바비");
                CategoryList.Add("장학금");
                CategoryList.Add("기타");

                DetailTypeList.Add("현금");
                DetailTypeList.Add("계좌이체");
                DetailTypeList.Add("부모님지원");
                DetailTypeList.Add("기타");
            }
            else
            {
                DetailLabel = "결제수단";

                CategoryList.Add("식비");
                CategoryList.Add("교통");
                CategoryList.Add("월세");
                CategoryList.Add("공과금");
                CategoryList.Add("쇼핑");
                CategoryList.Add("카페");
                CategoryList.Add("기타");

                DetailTypeList.Add("현금");
                DetailTypeList.Add("체크카드");
                DetailTypeList.Add("신용카드");
                DetailTypeList.Add("계좌이체");
                DetailTypeList.Add("기타");
            }

            if (string.IsNullOrWhiteSpace(CategoryName) || !CategoryList.Contains(CategoryName))
            {
                CategoryName = CategoryList.Count > 0 ? CategoryList[0] : "";
            }

            if (string.IsNullOrWhiteSpace(DetailType) || !DetailTypeList.Contains(DetailType))
            {
                DetailType = DetailTypeList.Count > 0 ? DetailTypeList[0] : "";
            }
        }

        public bool CreateTransaction(out TransactionBase transaction, out string errorMessage)
        {
            transaction = null;
            errorMessage = "";

            if (string.IsNullOrWhiteSpace(TransactionType))
            {
                errorMessage = "거래 구분을 선택하세요.";
                return false;
            }

            if (!decimal.TryParse(AmountText, out decimal amount) || amount <= 0)
            {
                errorMessage = "금액은 0보다 큰 숫자로 입력하세요.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                errorMessage = "카테고리를 선택하세요.";
                return false;
            }

            if (TransactionType == "수입")
            {
                IncomeTransaction income = new IncomeTransaction
                {
                    Amount = amount,
                    Date = SelectedDate,
                    CategoryName = CategoryName,
                    IncomeType = DetailType,
                    Memo = Memo,
                    TransactionType = "수입"
                };

                transaction = income;
            }
            else
            {
                ExpenseTransaction expense = new ExpenseTransaction
                {
                    Amount = amount,
                    Date = SelectedDate,
                    CategoryName = CategoryName,
                    PaymentMethod = DetailType,
                    Memo = Memo,
                    TransactionType = "지출"
                };

                transaction = expense;
            }

            // 수정 모드라면 기존 Id 유지
            if (EditTarget != null)
            {
                transaction.Id = EditTarget.Id;
            }

            return true;
        }
    }
}
