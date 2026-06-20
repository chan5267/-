namespace AccountBookProject.Model
{
    // TransactionBase를 상속한 지출 거래 클래스
    public class ExpenseTransaction : TransactionBase
    {
        public string PaymentMethod { get; set; }

        public ExpenseTransaction()
        {
            TransactionType = "지출";
        }
    }
}
