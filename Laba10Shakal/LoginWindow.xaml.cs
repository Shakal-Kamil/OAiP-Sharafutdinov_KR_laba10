using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Laba10Shakal
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var context = TeacherContext.GetContext();
            var teacher = context.Teachers.FirstOrDefault(t => t.Email == EmailBox.Text);

            if (teacher != null && PasswordHelper.VerifyPassword(PasswordBox.Password, teacher.PasswordHash))
            {
                MessageBox.Show("Авторизация успешна!", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                new MainWindow(teacher).Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Неверный Email или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenRecovery_Click(object sender, RoutedEventArgs e)
        {
            new RecoveryWindow().Show();
        }
    }
}
