using AccountBookProject.Model;
using System.Collections.ObjectModel;
using System.Linq;

namespace AccountBookProject.ViewModel
{
    // 로그인 화면과 사용자 데이터를 연결하는 ViewModel
    public class LoginViewModel : Notifier
    {
        private readonly FileManager fileManager;

        private string id;
        private string password;
        private string name;
        private string resultMessage;

        public ObservableCollection<User> Users { get; set; }

        public User CurrentUser { get; set; }

        public string Id
        {
            get { return id; }
            set { SetProperty(ref id, value); }
        }

        public string Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }

        public string Name
        {
            get { return name; }
            set { SetProperty(ref name, value); }
        }

        public string ResultMessage
        {
            get { return resultMessage; }
            set { SetProperty(ref resultMessage, value); }
        }

        public LoginViewModel()
        {
            fileManager = new FileManager();
            Users = fileManager.LoadUsers();
            ResultMessage = "아이디와 비밀번호를 입력하세요.";
        }

        public bool Login()
        {
            if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Password))
            {
                ResultMessage = "아이디와 비밀번호를 모두 입력하세요.";
                return false;
            }

            User user = Users.FirstOrDefault(u => u.Id == Id && u.Password == Password);

            if (user == null)
            {
                ResultMessage = "로그인 실패: 아이디 또는 비밀번호가 다릅니다.";
                return false;
            }

            CurrentUser = user;
            ResultMessage = $"{user.Name}님 환영합니다.";
            return true;
        }

        public bool Register()
        {
            if (string.IsNullOrWhiteSpace(Id) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(Name))
            {
                ResultMessage = "회원가입 정보를 모두 입력하세요.";
                return false;
            }

            bool isDuplicated = Users.Any(u => u.Id == Id);

            if (isDuplicated)
            {
                ResultMessage = "이미 사용 중인 아이디입니다.";
                return false;
            }

            User newUser = new User
            {
                Id = Id,
                Password = Password,
                Name = Name
            };

            Users.Add(newUser);
            fileManager.SaveUsers(Users);

            ResultMessage = "회원가입이 완료되었습니다.";
            return true;
        }
    }
}
