using AccountBookProject.Model;
using AccountBookProject.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;

namespace AccountBookProject.View
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel viewModel;

        public MainWindow(User loginUser)
        {
            InitializeComponent();

            viewModel = new MainViewModel(loginUser);
            DataContext = viewModel;
        }

        // 기본 생성자: XAML 디자이너 또는 테스트용
        public MainWindow() : this(new User { Id = "guest", Name = "게스트", Password = "" })
        {
        }

        // 이벤트 3. 수입 추가 버튼 Click
        private void btnAddIncome_Click(object sender, RoutedEventArgs e)
        {
            AddTransactionWindow addWindow = new AddTransactionWindow("수입");
            bool? result = addWindow.ShowDialog();

            if (result == true && addWindow.ResultTransaction != null)
            {
                viewModel.AddTransaction(addWindow.ResultTransaction);
                MessageBox.Show("수입 거래가 추가되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 이벤트 4. 지출 추가 버튼 Click
        private void btnAddExpense_Click(object sender, RoutedEventArgs e)
        {
            AddTransactionWindow addWindow = new AddTransactionWindow("지출");
            bool? result = addWindow.ShowDialog();

            if (result == true && addWindow.ResultTransaction != null)
            {
                viewModel.AddTransaction(addWindow.ResultTransaction);
                MessageBox.Show("지출 거래가 추가되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 이벤트 7. 거래 수정 버튼 Click
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (viewModel.SelectedTransaction == null)
            {
                MessageBox.Show("수정할 거래를 선택하세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddTransactionWindow editWindow = new AddTransactionWindow(viewModel.SelectedTransaction);
            bool? result = editWindow.ShowDialog();

            if (result == true && editWindow.ResultTransaction != null)
            {
                viewModel.UpdateTransaction(editWindow.ResultTransaction);
                MessageBox.Show("거래가 수정되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 이벤트 8. 거래 삭제 버튼 Click
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (viewModel.SelectedTransaction == null)
            {
                MessageBox.Show("삭제할 거래를 선택하세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "선택한 거래를 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                bool deleted = viewModel.DeleteTransaction();

                if (deleted)
                {
                    MessageBox.Show("거래가 삭제되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // 이벤트 9. 월 선택 ComboBox SelectionChanged
        private void cbMonth_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (viewModel != null)
            {
                viewModel.FilterByMonth();
            }
        }

        // 이벤트 10. 카테고리 ComboBox SelectionChanged
        private void cbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (viewModel != null)
            {
                viewModel.FilterByCategory();
            }
        }

        // 이벤트 11. 통계 보기 버튼 Click
        private void btnStatistics_Click(object sender, RoutedEventArgs e)
        {
            StatisticsWindow statisticsWindow = new StatisticsWindow(
                viewModel.GetAllTransactions(),
                viewModel.SelectedMonth,
                viewModel.MonthlyBudget);

            statisticsWindow.ShowDialog();
        }

        // 이벤트 12. 예산 설정 버튼 Click
        private void btnBudget_Click(object sender, RoutedEventArgs e)
        {
            bool result = ShowBudgetInputWindow(out decimal budget);

            if (result)
            {
                viewModel.SetBudget(budget);
                MessageBox.Show("예산이 설정되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 예산 설정을 위한 간단한 입력창
        private bool ShowBudgetInputWindow(out decimal budget)
        {
            budget = 0;
            decimal tempBudget = 0; // 람다식 안에서 사용할 임시 변수
            Window inputWindow = new Window
            {
                Title = "예산 설정",
                Width = 320,
                Height = 180,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(15)
            };

            Label label = new Label
            {
                Content = "월 예산 금액을 입력하세요.",
                FontSize = 14
            };

            TextBox txtBudget = new TextBox
            {
                Width = 250,
                Height = 30,
                Margin = new Thickness(0, 5, 0, 10),
                Padding = new Thickness(5),
                FontSize = 14,
                Text = viewModel.MonthlyBudget > 0 ? viewModel.MonthlyBudget.ToString() : ""
            };

            StackPanel buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            Button btnOk = new Button
            {
                Content = "확인",
                Width = 80,
                Height = 30,
                Margin = new Thickness(5)
            };

            Button btnCancel = new Button
            {
                Content = "취소",
                Width = 80,
                Height = 30,
                Margin = new Thickness(5)
            };

            bool isOk = false;

            btnOk.Click += (s, args) =>
            {
                if (!decimal.TryParse(txtBudget.Text, out decimal value) || value < 0)
                {
                    MessageBox.Show("예산은 0 이상의 숫자로 입력하세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                tempBudget = value;
                isOk = true;
                inputWindow.DialogResult = true;
                inputWindow.Close();
            };

            btnCancel.Click += (s, args) =>
            {
                inputWindow.DialogResult = false;
                inputWindow.Close();
            };

            buttonPanel.Children.Add(btnOk);
            buttonPanel.Children.Add(btnCancel);

            panel.Children.Add(label);
            panel.Children.Add(txtBudget);
            panel.Children.Add(buttonPanel);

            inputWindow.Content = panel;
            inputWindow.ShowDialog();

            if (isOk)
            {
                budget = tempBudget;
            }

            return isOk;
        }

        // 이벤트 13. 저장 버튼 Click
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                viewModel.Save();
                MessageBox.Show("거래 내역이 저장되었습니다.", "저장 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 중 오류가 발생했습니다.\n" + ex.Message, "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 이벤트 14. 불러오기 버튼 Click
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                viewModel.Load();
                MessageBox.Show("거래 내역을 불러왔습니다.", "불러오기 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("불러오기 중 오류가 발생했습니다.\n" + ex.Message, "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // 이벤트 15. Window Closing 이벤트에서 자동 저장
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                viewModel.Save();
            }
            catch
            {
                // 종료 중 자동 저장 실패는 프로그램 종료를 막지 않도록 처리
            }
        }
    }
}
