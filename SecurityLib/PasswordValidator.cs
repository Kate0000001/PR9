using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SecurityLib
{
    public class ValidationError
    {
        public string Code { get; set; }
        public string Message { get; set; }

        public ValidationError(string code, string message)
        {
            Code = code;
            Message = message;
        }
    }

    public class PasswordValidator
    {
        private static readonly HashSet<string> Banned = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "password",
            "qwerty",
            "123456",
            "admin"
        };

        private static readonly Regex Upper = new Regex("[A-Z]");
        private static readonly Regex Lower = new Regex("[a-z]");
        private static readonly Regex Digit = new Regex("[0-9]");
        private static readonly Regex Special = new Regex("[!@#$%^&()\\-_=+\\[\\]{};:'\",.<>/?]");
        private static readonly Regex Repeat4 = new Regex("(.)\\1{3,}");

        public IReadOnlyList<ValidationError> Validate(string password)
        {
            var errors = new List<ValidationError>();

            if (string.IsNullOrEmpty(password))
                return new[] { new ValidationError("EMPTY", "Пароль пустой.") };

            if (!ReferenceEquals(password, password.Trim()))
                errors.Add(new ValidationError("TRIM", "Пробелы в начале/конце запрещены."));

            var pass = password;

            if (pass.Length < 12)
                errors.Add(new ValidationError("LEN", "Длина меньше 12 символов."));

            if (!Upper.IsMatch(pass))
                errors.Add(new ValidationError("UPPER", "Нет буквы верхнего регистра."));

            if (!Lower.IsMatch(pass))
                errors.Add(new ValidationError("LOWER", "Нет буквы нижнего регистра."));

            if (!Digit.IsMatch(pass))
                errors.Add(new ValidationError("DIGIT", "Нет цифры."));

            if (!Special.IsMatch(pass))
                errors.Add(new ValidationError("SPECIAL", "Нет спецсимвола."));

            if (Banned.Contains(pass))
                errors.Add(new ValidationError("BANNED", "Часто используемый пароль."));

            if (Repeat4.IsMatch(pass))
                errors.Add(new ValidationError("REPEAT", "Повтор одного символа более 3 раз подряд."));

            return errors;
        }
    }
}
