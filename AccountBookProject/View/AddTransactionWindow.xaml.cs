using AccountBookProject.Model;
using AccountBookProject.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace AccountBookProject.View
{
    public partial class AddTransactionWindow : Window
    {
        private readonly TransactionViewModel viewModel;

        public TransactionBase ResultTransaction { get; set; }

        // 추가 모드 생성자
        public AddTransactionWindow(string transactionType)
        {
            InitializeComponent();

            viewModel = new TransactionViewModel(transactionType);
            DataContext = viewModel;

            Title = transactionType + " 추가";
        }

        // 수정 모드 생성자
        public AddTransactionWindow(TransactionBase editTarget)
        {
            InitializeComponent();

            viewModel = new TransactionViewModel(editTarget);
            DataContext = viewModel;

            Title = "거래 수정";
        }

        // 거래 구분이 바뀌면 ViewModel에서 카테고리와 결제수단/수입유형 목록을 바꿈
        private void cbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Binding을 통해 TransactionType이 변경되므로 별도 로직은 ViewModel에서 처리
        }

        // 이벤트 5. 거래 저장 버튼 Click
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            bool result = viewModel.CreateTransaction(out TransactionBase transaction, out string errorMessage);

            if (!result)
            {
                MessageBox.Show(errorMessage, "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ResultTransaction = transaction;
            DialogResult = true;
            Close();
        }

        // 이벤트 6. 거래 취소 버튼 Click
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
