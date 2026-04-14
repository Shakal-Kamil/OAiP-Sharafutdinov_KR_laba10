using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laba10Shakal
{
    public partial class MainWindow : Window
    {
        private Teacher _currentTeacher;

        public MainWindow(Teacher teacher)
        {
            InitializeComponent();
            _currentTeacher = teacher;
            ShowInfo();
        }

        private void ShowInfo()
        {
            InfoText.Text = $" Имя: {_currentTeacher.FirstName}\n" +
                            $" Фамилия: {_currentTeacher.LastName}\n" +
                            $" Дата рождения: {_currentTeacher.BirthDate.ToShortDateString()}\n" +
                            $" Email: {_currentTeacher.Email}\n" +
                            $" Телефон: {_currentTeacher.Phone}\n" +
                            $" Кафедра: {_currentTeacher.Department}\n" +
                            $" Степень: {_currentTeacher.AcademicDegree}\n" +
                            $" Начало работы: {_currentTeacher.StartDate.ToShortDateString()}";
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new StartupWindow().Show();
            Close();
        }
    }
}