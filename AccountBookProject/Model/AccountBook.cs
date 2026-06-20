using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace AccountBookProject.Model
{
    // 거래 목록을 관리하는 클래스
    public class AccountBook
    {
        public ObservableCollection<TransactionBase> TransactionList { get; set; }

        public AccountBook()
        {
            TransactionList = new ObservableCollection<TransactionBase>();
        }

        public void AddTransaction(TransactionBase transaction)
        {
            if (transaction != null)
            {
                TransactionList.Add(transaction);
            }
        }

        public void UpdateTransaction(TransactionBase updatedTransaction)
        {
            if (updatedTransaction == null)
            {
                return;
            }

            TransactionBase oldTransaction = TransactionList.FirstOrDefault(t => t.Id == updatedTransaction.Id);

            if (oldTransaction != null)
            {
                int index = TransactionList.IndexOf(oldTransaction);
                TransactionList[index] = updatedTransaction;
            }
        }

        public void DeleteTransaction(TransactionBase transaction)
        {
            if (transaction != null)
            {
                TransactionList.Remove(transaction);
            }
        }

        public List<TransactionBase> SearchByMonth(string month)
        {
            // month 예시: "2026-06"
            if (string.IsNullOrWhiteSpace(month) || month == "전체")
            {
                return TransactionList.ToList();
            }

            return TransactionList
                .Where(t => t.Date.ToString("yyyy-MM") == month)
                .ToList();
        }

        public List<TransactionBase> SearchByCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName) || categoryName == "전체")
            {
                return TransactionList.ToList();
            }

            return TransactionList
                .Where(t => t.CategoryName == categoryName)
                .ToList();
        }
    }
}
