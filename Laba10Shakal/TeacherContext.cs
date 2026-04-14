using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Laba10Shakal
{
    public class TeacherContext : DbContext
    {
        private static TeacherContext? _context;

        public TeacherContext()
        {
            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД:\n{ex.Message}\n\nПроверьте, запущен ли SQL Server и корректна ли строка подключения.", "Ошибка БД");
            }
        }

        public DbSet<Teacher> Teachers { get; set; } = null!;

        public static TeacherContext GetContext()
        {
            if (_context == null) _context = new TeacherContext();
            return _context;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=TeacherAuthDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
