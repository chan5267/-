using AccountBookProject.ViewModel;
using System.Windows;

namespace AccountBookProject.View
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel viewModel;

        public LoginWindow()
        {
            InitializeComponent();

            viewModel = new LoginViewModel();
            DataContext = viewModel;
        }

        // 이벤트 1. 로그인 버튼 Click
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            viewModel.Id = txtId.Text.Trim();
            viewModel.Password = pwPassword.Password;

            bool result = viewModel.Login();

            if (result)
            {
                MessageBox.Show("로그인 성공!", "확인", MessageBoxButton.OK, MessageBoxImage.Information);

                MainWindow mainWindow = new MainWindow(viewModel.CurrentUser);
                mainWindow.Show();

                Close();
            }
            else
            {
                MessageBox.Show(viewModel.ResultMessage, "로그인 실패", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // 이벤트 2. 회원가입 버튼 Click
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            viewModel.Id = txtId.Text.Trim();
            viewModel.Password = pwPassword.Password;
            viewModel.Name = txtName.Text.Trim();

            bool result = viewModel.Register();

            if (result)
            {
                MessageBox.Show("회원가입이 완료되었습니다.", "확인", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(viewModel.ResultMessage, "회원가입 실패", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
