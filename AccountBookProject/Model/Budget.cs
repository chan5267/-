namespace AccountBookProject.Model
{
    // 월별 예산 정보를 저장하는 클래스
    public class Budget
    {
        public string Month { get; set; }

        public decimal LimitAmount { get; set; }

        public bool IsOverBudget(decimal totalExpense)
        {
            return LimitAmount > 0 && totalExpense > LimitAmount;
        }
    }
}
