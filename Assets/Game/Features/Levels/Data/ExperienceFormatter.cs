using System.Globalization;

namespace Features.Levels.Data
{
    public static class ExperienceFormatter
    {
        private const string NumberFormat = "#,0";

        private static readonly NumberFormatInfo Format = new NumberFormatInfo { NumberGroupSeparator = " " };

        public static string FormatAmount(long amount)
        {
            return amount.ToString(NumberFormat, Format);
        }
    }
}
