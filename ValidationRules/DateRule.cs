using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace prak7_romanov.ValidationRules
{
    class DateRule:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();
             if (!DateTime.TryParse(input, out DateTime dateValue))
            {
                return new ValidationResult(false, "Неверный формат даты");
            }
            if (dateValue>DateTime.Now)
            {
                return new ValidationResult(false,"Дата превышает нынешнюю");
            }
            if (dateValue<new DateTime(1900,1,1))
            {
                return new ValidationResult(false, "Вам больше 110 лет?");
            }
           return ValidationResult.ValidResult;
        }
    }
}
