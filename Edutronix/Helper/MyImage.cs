using SkiaSharp;

namespace Edutronix.Helper
{
    public class MyImage
    {
        public bool Compressimage(string targetPath, string filename, byte[] byteArrayIn)
        {
            try
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), targetPath);
                var folder = Path.GetDirectoryName(fullPath);

                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                using (var input = new MemoryStream(byteArrayIn))
                using (var original = SKBitmap.Decode(input))
                {
                    var resized = original.Resize(new SKImageInfo(400, 400), SKSamplingOptions.Default);

                    using (var image = SKImage.FromBitmap(resized))
                    using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 50))
                    using (var stream = File.OpenWrite(fullPath))
                    {
                        data.SaveTo(stream);
                    }
                }

                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}