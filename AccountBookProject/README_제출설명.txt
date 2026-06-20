C# WPF 텀프로젝트 최종본
주제: WPF 기반 대학생 자취생 가계부 및 소비 통계 관리 프로그램

1. 실행 방법
- Visual Studio 2022에서 WPF 프로젝트를 새로 만들거나, 이 폴더의 AccountBookProject.csproj를 직접 엽니다.
- 프로젝트 이름은 AccountBookProject로 맞추는 것을 권장합니다.
- 실행 시작 화면은 App.xaml의 StartupUri="View/LoginWindow.xaml"입니다.
- 실행 후 회원가입을 먼저 하고 로그인합니다.

2. 저장 파일
- 실행 폴더의 Data 폴더 안에 users.json, transactions.json이 생성됩니다.
- 외부 DB는 사용하지 않습니다.
- System.Text.Json으로 파일 저장/불러오기를 처리합니다.

3. 수업 요구사항 체크
- C# WPF 프로젝트 구현: 완료
- 8개 이상 클래스 구현: Model 9개 + ViewModel 5개 + Window 코드 포함
- 기본 클래스 및 상속 클래스: TransactionBase, IncomeTransaction, ExpenseTransaction
- 2개 이상 Window: LoginWindow, MainWindow, AddTransactionWindow, StatisticsWindow
- 10가지 이상 이벤트 처리:
  1) 로그인 버튼 Click
  2) 회원가입 버튼 Click
  3) 수입 추가 버튼 Click
  4) 지출 추가 버튼 Click
  5) 거래 저장 버튼 Click
  6) 거래 취소 버튼 Click
  7) 거래 수정 버튼 Click
  8) 거래 삭제 버튼 Click
  9) 월 선택 ComboBox SelectionChanged
  10) 카테고리 ComboBox SelectionChanged
  11) 통계 보기 버튼 Click
  12) 예산 설정 버튼 Click
  13) 저장 버튼 Click
  14) 불러오기 버튼 Click
  15) Window Closing 자동 저장
- LINQ 사용:
  AccountBook, StatisticsManager, MainViewModel, StatisticsViewModel에서 Where, Sum, GroupBy, OrderBy 사용
- MVVM 구조:
  Model, View, ViewModel 폴더 분리
  DataContext 연결
  Binding, ObservableCollection, INotifyPropertyChanged 사용

4. 발표 멘트 예시
이 프로그램은 대학생 자취생이 직접 수입과 지출을 입력하고, 월별 소비 흐름과 예산 초과 여부를 확인할 수 있는 WPF 기반 가계부 프로그램입니다.
Model에는 거래, 사용자, 카테고리, 예산, 파일 저장 클래스를 두었고, ViewModel에서는 화면과 데이터를 연결하며 LINQ로 월별 합계와 카테고리별 지출 통계를 계산했습니다.
외부 DB는 사용하지 않고 JSON 파일로 저장하며, 프로그램 종료 시 Window Closing 이벤트에서 자동 저장되도록 구현했습니다.
