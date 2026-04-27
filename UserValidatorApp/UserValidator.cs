using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace UserValidatorApp
{
    /// <summary>
    /// Класс для валидации пользовательских данных
    /// </summary>
    public class UserValidator
    {
        private int _passwordMinLength = 6;

        /// <summary>
        /// Минимальная длина пароля
        /// </summary>
        public int PasswordMinLength
        {
            get => _passwordMinLength;
            private set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "Минимальная длина пароля должна быть не менее 1");
                _passwordMinLength = value;
            }
        }

        /// <summary>
        /// Проверка корректности email-адреса
        /// Правила: наличие @ и домена (хотя бы одна точка после @)
        /// </summary>
        public bool IsValidEmail(string email)
        {
            // null или пустая строка - невалидны
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Должен содержать @
            if (!email.Contains('@'))
                return false;

            // Разделяем на локальную часть и домен
            string[] parts = email.Split('@');
            if (parts.Length != 2)
                return false;

            string localPart = parts[0];
            string domain = parts[1];

            // Локальная часть не должна быть пустой
            if (string.IsNullOrWhiteSpace(localPart))
                return false;

            // Домен не должен быть пустым
            if (string.IsNullOrWhiteSpace(domain))
                return false;

            // Домен должен содержать хотя бы одну точку
            if (!domain.Contains('.'))
                return false;

            // Точка не должна быть первой или последней в домене
            if (domain.StartsWith('.') || domain.EndsWith('.'))
                return false;

            return true;
        }

        /// <summary>
        /// Проверка соответствия пароля требованиям
        /// Правила:
        /// - Не null и не пустой
        /// - Минимальная длина (_passwordMinLength)
        /// - Содержит хотя бы одну цифру
        /// - Содержит хотя бы одну заглавную букву
        /// </summary>
        public bool IsValidPassword(string password)
        {
            // null или пустая строка - невалидны
            if (string.IsNullOrEmpty(password))
                return false;

            // Проверка минимальной длины
            if (password.Length < _passwordMinLength)
                return false;

            // Проверка наличия цифры
            if (!password.Any(char.IsDigit))
                return false;

            // Проверка наличия заглавной буквы
            if (!password.Any(char.IsUpper))
                return false;

            return true;
        }

        /// <summary>
        /// Возвращает оценку сложности пароля
        /// </summary>
        public string GetPasswordStrength(string password)
        {
            // null или пустой пароль
            if (string.IsNullOrEmpty(password))
                return "Очень слабый";

            int score = 0;

            // Критерии оценки
            if (password.Length >= 8)
                score++;
            if (password.Length >= 12)
                score++;
            if (password.Any(char.IsDigit))
                score++;
            if (password.Any(char.IsUpper))
                score++;
            if (password.Any(char.IsLower))
                score++;
            if (password.Any(ch => !char.IsLetterOrDigit(ch)))
                score++;

            // Определение сложности
            if (score <= 2)
                return "Очень слабый";
            if (score <= 4)
                return "Слабый";
            if (score <= 6)
                return "Средний";
            if (score <= 8)
                return "Сильный";
            return "Очень сильный";
        }

        /// <summary>
        /// Устанавливает минимальную длину пароля
        /// </summary>
        public void SetPasswordMinLength(int minLength)
        {
            if (minLength < 1)
                throw new ArgumentOutOfRangeException(nameof(minLength), "Минимальная длина пароля должна быть не менее 1");

            _passwordMinLength = minLength;
        }
    }
}