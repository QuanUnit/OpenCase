namespace Features.Cases.Data
{
    public static class FreeOpeningsFormatter
    {
        private const string SingleFormat = "{0} FREE OPEN";
        private const string ManyFormat = "{0} FREE OPENS";

        public static string Format(int count)
        {
            return string.Format(count == 1 ? SingleFormat : ManyFormat, count);
        }
    }
}
