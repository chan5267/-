using System;

namespace AccountBookProject.Model
{
    // 수입과 지출 거래가 공통으로 가지는 기본 클래스
    public class TransactionBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public string Memo { get; set; }

        public string CategoryName { get; set; }

        public string TransactionType { get; set; }
    }
}
