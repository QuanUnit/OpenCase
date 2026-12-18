using Shared.Economy;
using Shared.UI.Effects;

namespace Features.Inventory.Data
{
    public class SkinRevealValueFormatter
    {
        private readonly string _inputCountFormat;
        private readonly string _gainFormat;
        private readonly string _lossFormat;

        public SkinRevealValueFormatter(string inputCountFormat, string gainFormat, string lossFormat)
        {
            _inputCountFormat = inputCountFormat;
            _gainFormat = gainFormat;
            _lossFormat = lossFormat;
        }

        public string FormatInput(SkinRevealValue value)
        {
            var input = FormatMoney(value.Input);

            if (value.InputCount > 1)
            {
                return string.Format(_inputCountFormat, value.InputCount, input);
            }

            return input;
        }

        public string FormatResult(Money result)
        {
            return FormatMoney(result);
        }

        public string FormatDelta(Money input, Money result)
        {
            if (result < input)
            {
                return string.Format(_lossFormat, FormatMoney(input - result));
            }

            return string.Format(_gainFormat, FormatMoney(result - input));
        }

        private string FormatMoney(Money money)
        {
            return NumberCounterFormatter.FormatMoney(money.ToUnits());
        }
    }
}
