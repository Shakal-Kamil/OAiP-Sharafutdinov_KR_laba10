using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Laba10Shakal 
{
    public static class EmailHelper
    {
        private const string SmtpHost = "smtp.mail.ru";
        private const int SmtpPort = 587;

        private const string SenderEmail = "ваш_логин@mail.ru";

        private const string SenderAppPassword = "ваш_20-значный_пароль";


        public static string SendResetCode(string toEmail)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Email получателя не указан.");

            var code = new Random().Next(100000, 999999).ToString();

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(SenderEmail, SenderAppPassword)
            };

            var mail = new MailMessage
            {
                From = new MailAddress(SenderEmail, "Система Преподавателей"),
                Subject = "Код подтверждения для смены пароля",
                Body = $"<h1>Ваш код восстановления: {code}</h1><p>Введите его в приложении для сброса пароля.</p>",
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8
            };
            mail.To.Add(toEmail);

            client.Send(mail);
            return code; 
        }
    }
}
