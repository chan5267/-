using AccountBookProject.Model;
using AccountBookProject.ViewModel;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AccountBookProject.View
{
    public partial class StatisticsWindow : Window
    {
        private readonly StatisticsViewModel viewModel;

        public StatisticsWindow(List<TransactionBase> transactions, string selectedMonth, decimal budget)
        {
            InitializeComponent();

            viewModel = new StatisticsViewModel(transactions, selectedMonth, budget);
            DataContext = viewModel;
        }

        private void cbMonth_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (viewModel != null)
            {
                viewModel.RefreshStatistics();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
