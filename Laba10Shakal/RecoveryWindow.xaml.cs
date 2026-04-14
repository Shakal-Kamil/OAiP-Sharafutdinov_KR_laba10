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
    public partial class RecoveryWindow : Window
    {
        private string? _generatedCode;
        private Teacher? _targetTeacher;

        public RecoveryWindow()
        {
            InitializeComponent();
        }

        public RecoveryWindow(string email)
        {
            InitializeComponent();
            EmailBox.Text = email;
        }

        private void BtnSendCode_Click(object sender, RoutedEventArgs e)
        {
            var context = TeacherContext.GetContext();
            _targetTeacher = context.Teachers.FirstOrDefault(t => t.Email == EmailBox.Text);

            if (_targetTeacher == null)
            {
                MessageBox.Show("Пользователь с таким Email не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _generatedCode = EmailHelper.SendResetCode(_targetTeacher.Email);

                MessageBox.Show($"Код подтверждения отправлен на {EmailBox.Text}.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                CodeInputPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки письма:\n{ex.Message}\n\nПроверьте настройки SMTP в EmailHelper.", "Ошибка SMTP", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CodeBox.Text))
            {
                MessageBox.Show("Введите код подтверждения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CodeBox.Text != _generatedCode)
            {
                MessageBox.Show("Неверный код подтверждения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPasswordBox.Password) || NewPasswordBox.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_targetTeacher == null)
            {
                MessageBox.Show("Ошибка: данные пользователя не загружены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _targetTeacher.PasswordHash = PasswordHelper.HashPassword(NewPasswordBox.Password);
                TeacherContext.GetContext().SaveChanges();

                MessageBox.Show("Пароль успешно изменён! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении пароля:\n{ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}