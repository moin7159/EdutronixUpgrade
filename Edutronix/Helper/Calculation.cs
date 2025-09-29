namespace Edutronix.Helper
{
    public class Calculation
    {
        public Calculation()
        {

        }

        public string GetAcademicYear(DateTime dateTime)
        {
            return (dateTime.Month >= 4 ? dateTime.Year.ToString() : dateTime.AddYears(-1).Year.ToString()) + "-" + (dateTime.Month >= 4 ? dateTime.AddYears(1).ToString("yy") : dateTime.ToString("yy"));
        }
        public string SessionEnd(DateTime dateTime)
        {
            return "31/03/" + (dateTime.Month >= 4 ? dateTime.AddYears(1).Year.ToString() : dateTime.Year.ToString());
        }
    }
}
