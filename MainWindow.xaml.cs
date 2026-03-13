using Excelconversion.Services;
using System.Windows;
using Microsoft.Win32;
using System;

namespace Excelconversion
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ExcelFileButton.Click += ExcelFileButton_Click;
            SaveFolderButton.Click += SaveFolderButton_Click;
            RunButton.Click += RunButton_Click;
        }

        private void ExcelFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Excel Files (*.xlsx)|*.xlsx";
            if (dlg.ShowDialog() == true)
            {
                ExcelFileTextBox.Text = dlg.FileName;
            }
        }

        private void SaveFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new System.Windows.Forms.FolderBrowserDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                SaveFolderTextBox.Text = dlg.SelectedPath;
            }
        }

        private void RunButton_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "작업을 시작합니다...";
            // 서비스 호출 예시
            var excelService = new ExcelService();
            var webImageService = new WebImageService();
            var imageProcessingService = new ImageProcessingService();

            // 실제 구현은 각 서비스에 맞게 추가
            StatusTextBlock.Text = "작업이 완료되었습니다.";
        }
    }
}
