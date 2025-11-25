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
    public class EmptySpace:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = value?.ToString().Trim();
            if (value == null)
                return new ValidationResult(false, "Заполните поле");
            
            if (input.Length == 0)
                return new ValidationResult(false, "Заполните поле");

            return ValidationResult.ValidResult;
        }
    }
}
