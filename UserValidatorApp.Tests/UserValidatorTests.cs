using System;
using System.Collections.Generic;
using Xunit;
using UserValidatorApp;

namespace UserValidatorApp.Tests
{
    public class UserValidatorTests
    {
        private readonly UserValidator _validator;

        // Создание объекта UserValidator вынесено в конструктор
        public UserValidatorTests()
        {
            _validator = new UserValidator();
        }

        // ============================================================
        // ТЕСТЫ ДЛЯ IsValidEmail (с использованием Theory + InlineData)
        // ============================================================

        [Theory]
        [InlineData("user@example.com", true)]      // Корректный email .com
        [InlineData("user@mail.ru", true)]          // Корректный email .ru
        [InlineData("user@domain", false)]          // Нет точки в домене
        [InlineData("userexample.com", false)]      // Нет символа @
        [InlineData("", false)]                     // Пустая строка
        [InlineData(null, false)]                   // null
        [InlineData("user@.com", false)]            // Домен начинается с точки
        [InlineData("user@domain.", false)]         // Домен заканчивается точкой
        [InlineData("user.name@example.com", true)] // Точка в локальной части
        [InlineData("user+tag@example.com", true)]  // Плюс в локальной части
        public void IsValidEmail_TestCases(string email, bool expected)
        {
            // Act
            bool result = _validator.IsValidEmail(email);

            // Assert
            Assert.Equal(expected, result);
        }

        // ============================================================
        // ТЕСТЫ ДЛЯ IsValidPassword (с использованием Theory + MemberData)
        // ============================================================

        // Данные для тестов
        public static IEnumerable<object[]> PasswordTestData =>
            new List<object[]>
            {
                new object[] { "Abc123", true },           // Корректный пароль (длина 6)
                new object[] { "abc123", false },          // Нет заглавной буквы
                new object[] { "ABCDEF", false },          // Нет цифры
                new object[] { "Ab", false },              // Слишком короткий
                new object[] { null, false },              // null
                new object[] { "", false },                // Пустая строка
                new object[] { "Abcdefgh123", true },      // Длинный корректный пароль
                new object[] { "ABCDE12345", false }       // Нет строчной буквы
            };

        [Theory]
        [MemberData(nameof(PasswordTestData))]
        public void IsValidPassword_TestCases(string password, bool expected)
        {
            // Act
            bool result = _validator.IsValidPassword(password);

            // Assert
            Assert.Equal(expected, result);
        }

        // ============================================================
        // ТЕСТЫ ДЛЯ SetPasswordMinLength (с использованием Assert.Throws)
        // ============================================================

        [Fact]
        public void SetPasswordMinLength_NegativeValue_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => _validator.SetPasswordMinLength(-5)
            );

            // Проверка имени параметра
            Assert.Equal("minLength", exception.ParamName);
        }

        [Fact]
        public void SetPasswordMinLength_ZeroValue_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _validator.SetPasswordMinLength(0)
            );
        }

        [Fact]
        public void SetPasswordMinLength_ValidValue_UpdatesProperty()
        {
            // Arrange
            int newMinLength = 10;

            // Act
            _validator.SetPasswordMinLength(newMinLength);

            // Получаем значение через рефлексию (так как свойство private set)
            var propertyInfo = typeof(UserValidator).GetProperty("PasswordMinLength");
            var actualValue = (int)propertyInfo.GetValue(_validator);

            // Assert
            Assert.Equal(newMinLength, actualValue);
        }

        // ============================================================
        // ТЕСТЫ ДЛЯ GetPasswordStrength
        // ============================================================

        [Fact]
        public void GetPasswordStrength_NullOrEmpty_ReturnsVeryWeak()
        {
            // Act
            string result1 = _validator.GetPasswordStrength(null);
            string result2 = _validator.GetPasswordStrength("");

            // Assert
            Assert.Equal("Очень слабый", result1);
            Assert.Equal("Очень слабый", result2);
        }

        [Fact]
        public void GetPasswordStrength_ShortPassword_ReturnsVeryWeak()
        {
            // Arrange
            string password = "Ab1"; // Длина 3, есть цифра и заглавная, но слишком короткий

            // Act
            string result = _validator.GetPasswordStrength(password);

            // Assert
            Assert.Equal("Очень слабый", result);
        }

        [Fact]
        public void GetPasswordStrength_MediumPassword_ReturnsMedium()
        {
            // Arrange
            string password = "Password123"; // Длина 11, есть цифры, заглавные, строчные

            // Act
            string result = _validator.GetPasswordStrength(password);

            // Assert
            Assert.Equal("Средний", result);
        }

        [Fact]
        public void GetPasswordStrength_StrongPassword_ReturnsStrong()
        {
            // Arrange
            string password = "StrongP@ssw0rd123"; // Длина 17, цифры, спецсимволы, регистры

            // Act
            string result = _validator.GetPasswordStrength(password);

            // Assert
            Assert.Equal("Сильный", result);
        }

        [Fact]
        public void GetPasswordStrength_VeryStrongPassword_ReturnsVeryStrong()
        {
            // Arrange
            string password = "VeryStr0ng!P@ssw0rd#2024"; // Длинный, спецсимволы, цифры, регистры

            // Act
            string result = _validator.GetPasswordStrength(password);

            // Assert
            Assert.Equal("Очень сильный", result);
        }

        // Дополнительный тест с Theory для GetPasswordStrength
        [Theory]
        [InlineData("123", "Очень слабый")]           // Только цифры, короткий
        [InlineData("abc", "Очень слабый")]           // Только буквы, короткий
        [InlineData("Abcdef", "Слабый")]              // Длина 6, только буквы с заглавной
        [InlineData("Abc123", "Слабый")]              // Длина 6, буквы и цифры
        [InlineData("Abcdef123", "Средний")]          // Длина 9, буквы и цифры
        [InlineData("Abcdef123!", "Средний")]         // Длина 10, есть спецсимвол
        [InlineData("StrongP@ss1", "Сильный")]        // Хороший пароль
        public void GetPasswordStrength_VariousPasswords_ReturnsExpectedStrength(string password, string expected)
        {
            // Act
            string result = _validator.GetPasswordStrength(password);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}