namespace AccountBookProject.Model
{
    // TransactionBase를 상속한 수입 거래 클래스
    public class IncomeTransaction : TransactionBase
    {
        public string IncomeType { get; set; }

        public IncomeTransaction()
        {
            TransactionType = "수입";
        }
    }
}
