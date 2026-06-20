using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace AccountBookProject.Model
{
    // 외부 DB 대신 JSON 파일로 저장/불러오기 하는 클래스
    public class FileManager
    {
        public string FilePath { get; set; }

        private string UserFilePath { get; set; }

        public FileManager()
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            FilePath = Path.Combine(dataFolder, "transactions.json");
            UserFilePath = Path.Combine(dataFolder, "users.json");
        }

        public void SaveTransactions(IEnumerable<TransactionBase> transactions)
        {
            List<TransactionSaveData> saveList = new List<TransactionSaveData>();

            foreach (TransactionBase transaction in transactions)
            {
                TransactionSaveData data = new TransactionSaveData
                {
                    Id = transaction.Id,
                    Amount = transaction.Amount,
                    Date = transaction.Date,
                    Memo = transaction.Memo,
                    CategoryName = transaction.CategoryName,
                    TransactionType = transaction.TransactionType
                };

                if (transaction is IncomeTransaction income)
                {
                    data.IncomeType = income.IncomeType;
                }

                if (transaction is ExpenseTransaction expense)
                {
                    data.PaymentMethod = expense.PaymentMethod;
                }

                saveList.Add(data);
            }

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(saveList, options);
            File.WriteAllText(FilePath, json);
        }

        public ObservableCollection<TransactionBase> LoadTransactions()
        {
            ObservableCollection<TransactionBase> result = new ObservableCollection<TransactionBase>();

            if (!File.Exists(FilePath))
            {
                return result;
            }

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return result;
            }

            List<TransactionSaveData> saveList = JsonSerializer.Deserialize<List<TransactionSaveData>>(json);

            if (saveList == null)
            {
                return result;
            }

            foreach (TransactionSaveData data in saveList)
            {
                TransactionBase transaction;

                if (data.TransactionType == "수입")
                {
                    transaction = new IncomeTransaction
                    {
                        IncomeType = data.IncomeType
                    };
                }
                else
                {
                    transaction = new ExpenseTransaction
                    {
                        PaymentMethod = data.PaymentMethod
                    };
                }

                transaction.Id = data.Id;
                transaction.Amount = data.Amount;
                transaction.Date = data.Date;
                transaction.Memo = data.Memo;
                transaction.CategoryName = data.CategoryName;
                transaction.TransactionType = data.TransactionType;

                result.Add(transaction);
            }

            return result;
        }

        public void SaveUsers(IEnumerable<User> users)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(users, options);
            File.WriteAllText(UserFilePath, json);
        }

        public ObservableCollection<User> LoadUsers()
        {
            ObservableCollection<User> result = new ObservableCollection<User>();

            if (!File.Exists(UserFilePath))
            {
                return result;
            }

            string json = File.ReadAllText(UserFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return result;
            }

            ObservableCollection<User> users = JsonSerializer.Deserialize<ObservableCollection<User>>(json);

            if (users != null)
            {
                result = users;
            }

            return result;
        }

        // TransactionBase 상속 객체를 안전하게 저장하기 위한 내부 DTO 클래스
        private class TransactionSaveData
        {
            public Guid Id { get; set; }

            public decimal Amount { get; set; }

            public DateTime Date { get; set; }

            public string Memo { get; set; }

            public string CategoryName { get; set; }

            public string TransactionType { get; set; }

            public string IncomeType { get; set; }

            public string PaymentMethod { get; set; }
        }
    }
}
