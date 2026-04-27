using System;
using UserValidatorApp;

namespace UserValidatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("      User Validator - Демонстрация работы");
            Console.WriteLine("==================================================\n");

            var validator = new UserValidator();

            // ===== Демонстрация IsValidEmail =====
            Console.WriteLine("1. ПРОВЕРКА EMAIL:");
            Console.WriteLine($"   IsValidEmail(\"user@example.com\") = {validator.IsValidEmail("user@example.com")}");
            Console.WriteLine($"   IsValidEmail(\"user@mail.ru\") = {validator.IsValidEmail("user@mail.ru")}");
            Console.WriteLine($"   IsValidEmail(\"userdomain.com\") = {validator.IsValidEmail("userdomain.com")}");
            Console.WriteLine($"   IsValidEmail(\"user@domain\") = {validator.IsValidEmail("user@domain")}");
            Console.WriteLine($"   IsValidEmail(\"\") = {validator.IsValidEmail("")}");
            Console.WriteLine($"   IsValidEmail(null) = {validator.IsValidEmail(null)}");
            Console.WriteLine();

            // ===== Демонстрация IsValidPassword =====
            Console.WriteLine("2. ПРОВЕРКА ПАРОЛЯ (мин. длина 6):");
            Console.WriteLine($"   IsValidPassword(\"Abc123\") = {validator.IsValidPassword("Abc123")}");
            Console.WriteLine($"   IsValidPassword(\"abc123\") = {validator.IsValidPassword("abc123")} (нет заглавной)");
            Console.WriteLine($"   IsValidPassword(\"ABCDEF\") = {validator.IsValidPassword("ABCDEF")} (нет цифры)");
            Console.WriteLine($"   IsValidPassword(\"Ab\") = {validator.IsValidPassword("Ab")} (слишком короткий)");
            Console.WriteLine();

            // ===== Демонстрация GetPasswordStrength =====
            Console.WriteLine("3. ОЦЕНКА СЛОЖНОСТИ ПАРОЛЯ:");
            Console.WriteLine($"   GetPasswordStrength(\"123\") = {validator.GetPasswordStrength("123")}");
            Console.WriteLine($"   GetPasswordStrength(\"abc\") = {validator.GetPasswordStrength("abc")}");
            Console.WriteLine($"   GetPasswordStrength(\"Abc123\") = {validator.GetPasswordStrength("Abc123")}");
            Console.WriteLine($"   GetPasswordStrength(\"Password123\") = {validator.GetPasswordStrength("Password123")}");
            Console.WriteLine($"   GetPasswordStrength(\"StrongP@ssw0rd\") = {validator.GetPasswordStrength("StrongP@ssw0rd")}");
            Console.WriteLine();

            // ===== Демонстрация SetPasswordMinLength =====
            Console.WriteLine("4. ИЗМЕНЕНИЕ МИНИМАЛЬНОЙ ДЛИНЫ ПАРОЛЯ:");
            Console.WriteLine("   Устанавливаем минимальную длину = 8");
            validator.SetPasswordMinLength(8);
            Console.WriteLine($"   IsValidPassword(\"Abc123\") = {validator.IsValidPassword("Abc123")} (длина 6 - невалиден)");
            Console.WriteLine($"   IsValidPassword(\"Abcdef123\") = {validator.IsValidPassword("Abcdef123")} (длина 9 - валиден)");
            Console.WriteLine();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}