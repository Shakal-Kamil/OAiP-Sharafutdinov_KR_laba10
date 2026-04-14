using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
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
    public partial class StartupWindow : Window
    {
        public StartupWindow()
        {
            InitializeComponent();
        }

        private void SwitchToRegister_Click(object sender, MouseButtonEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        private void SwitchToLogin_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginEmailBox.Text))
            {
                MessageBox.Show("Введите Email", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(LoginPasswordBox.Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var context = TeacherContext.GetContext();

            var teacher = context.Teachers.FirstOrDefault(t => t.Email == LoginEmailBox.Text);

            if (teacher != null && PasswordHelper.VerifyPassword(LoginPasswordBox.Password, teacher.PasswordHash))
            {
                MessageBox.Show($"Добро пожаловать, {teacher.FirstName} {teacher.LastName}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                new MainWindow(teacher).Show();

                Close();
            }
            else
            {
                MessageBox.Show("Неверный Email или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RegFirstNameBox.Text) || string.IsNullOrWhiteSpace(RegLastNameBox.Text))
            {
                MessageBox.Show("Заполните Имя и Фамилию"); return;
            }
            if (!Regex.IsMatch(RegEmailBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Некорректный Email"); return;
            }
            if (RegPasswordBox.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не менее 6 символов"); return;
            }

            var context = TeacherContext.GetContext();

            if (context.Teachers.Any(t => t.Email == RegEmailBox.Text))
            {
                MessageBox.Show("Пользователь с таким Email уже существует"); return;
            }

            try
            {
                var newTeacher = new Teacher
                {
                    FirstName = RegFirstNameBox.Text,
                    LastName = RegLastNameBox.Text,
                    BirthDate = RegBirthDatePicker.SelectedDate ?? DateTime.Now,
                    Email = RegEmailBox.Text,
                    PasswordHash = PasswordHelper.HashPassword(RegPasswordBox.Password),
                    Phone = RegPhoneBox.Text,
                    Department = RegDeptBox.Text,
                    AcademicDegree = RegDegreeBox.Text,
                    StartDate = RegStartDatePicker.SelectedDate ?? DateTime.Now
                };

                context.Teachers.Add(newTeacher);
                context.SaveChanges();

                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                RegFirstNameBox.Clear(); RegLastNameBox.Clear(); RegEmailBox.Clear();
                RegPasswordBox.Clear(); RegPhoneBox.Clear(); RegDeptBox.Clear(); RegDegreeBox.Clear();
                SwitchToLogin_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}");
            }
        }

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginEmailBox.Text))
            {
                MessageBox.Show("Введите Email для восстановления"); return;
            }
            new RecoveryWindow(LoginEmailBox.Text).Show();
        }
    }
}
