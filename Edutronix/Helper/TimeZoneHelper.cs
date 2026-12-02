namespace Edutronix.Helper
{
    public static class TimeZoneHelper
    {
        private static TimeZoneInfo _indianZone;

        public static TimeZoneInfo IndianZone
        {
            get
            {
                if (_indianZone != null)
                {
                    return _indianZone;
                }

                try
                {
                    _indianZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
                }
                catch
                {
                    _indianZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                }

                return _indianZone;
            }
        }
    }
}