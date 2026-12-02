namespace Edutronix.Helper
{
    public static class FileNameHelper
    {
        public static string SafeTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "file";
            }

            var clean = string.Concat(title.Split(Path.GetInvalidFileNameChars()));
            clean = clean.Replace(" ", "_");
            return clean;
        }
    }
}