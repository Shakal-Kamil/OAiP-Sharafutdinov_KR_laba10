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
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!Regex.IsMatch(EmailBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            { MessageBox.Show("Некорректный Email"); return; }
            if (PasswordBox.Password.Length < 6)
            { MessageBox.Show("Пароль должен быть не менее 6 символов"); return; }
            if (string.IsNullOrWhiteSpace(PhoneBox.Text) || !Regex.IsMatch(PhoneBox.Text, @"^\+?\d{10,12}$"))
            { MessageBox.Show("Некорректный номер телефона"); return; }

            try
            {
                var teacher = new Teacher
                {
                    FirstName = FirstNameBox.Text,
                    LastName = LastNameBox.Text,
                    BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Now,
                    Email = EmailBox.Text,
                    Phone = PhoneBox.Text,
                    Department = DeptBox.Text,
                    AcademicDegree = DegreeBox.Text,
                    StartDate = StartDatePicker.SelectedDate ?? DateTime.Now,
                    PasswordHash = PasswordHelper.HashPassword(PasswordBox.Password)
                };

                TeacherContext.GetContext().Teachers.Add(teacher);
                TeacherContext.GetContext().SaveChanges();

                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                new LoginWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
