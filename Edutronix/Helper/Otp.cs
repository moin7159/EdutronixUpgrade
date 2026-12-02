using RestSharp;
using System.Net.Mail;
using System.Security.Cryptography;

namespace Edutronix.Helper
{
    public class Otp
    {
        byte[] key = Convert.FromBase64String("AAECAwQFBgcICQoLDA0ODw==");
        byte[] iv = Convert.FromBase64String("Zmtsc3VtZGplbGFqc2tmYw==");

        public static string emailTo = "no-reply@webmailservice.in";
        public static string emailFrom = "info@webmailservice.in";

        public Otp()
        {
        }

        public string GenerateOTP()
        {
            Random rnd = null;
            rnd = new Random();
            string otp = null;
            otp = rnd.Next(100000, 999999).ToString();
            return otp;
        }

        public async Task<string> SendOtpAsync(string mobile, string email)
        {
            var otp = GenerateOTP();

            var client = new RestClient("https://www.fast2sms.com/dev/bulkV2");
            var request = new RestRequest("", RestSharp.Method.Post);
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddHeader("authorization", "ftMC0idIm9wbr367uop4zckBPsYU2VFlL1SKOaRNvAnGjTWyDZY76jANFLG2Z84r5XcamqPi1b0QRWEk");

            request.AddParameter("route", "dlt");
            request.AddParameter("sender_id", "IGLOOK");
            request.AddParameter("message", "110478");
            request.AddParameter("variables_values", otp);
            request.AddParameter("flash", 0);
            request.AddParameter("numbers", mobile);

            RestResponse response = await client.ExecuteAsync(request);

            string subject = "Your One Time Password (OTP) for " + email + " and " + mobile;
            string mailBody = "Dear User<br/><br/>Your One Time Password (OTP) for Edutronix - Edurobotix App is " + otp + " For Account:<br/>Email: " + email + "<br/>Contact: " + mobile + "<br/> This OTP is Valid for 20 Min only.<br/><br/><br/>";
            string mailids = email + ",moin.deshmukh1@gmail.com";
            await SendMailAsync(mailids, subject, mailBody);

            var encriptotp = Encrypt(otp);

            //return encriptotp+"  "+otp;
            return encriptotp;

        }

        public async Task SendMailAsync(string mailBcc, string subject, string mailBody)
        {
            //use System.Net.Mail; namespace

            MailMessage mail = new MailMessage();
            mail.To.Add(emailTo);
            mail.From = new MailAddress(emailFrom, "Edutronix - Edurobotix App");
            mail.Subject = subject;
            mail.IsBodyHtml = true;
            mail.Body = mailBody;

            foreach (var address in mailBcc.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
            {
                mail.Bcc.Add(address);
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "mail.webmailservice.in"; //Or Your SMTP Server Address
            smtp.Port = 26;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential
            (emailFrom, "Aman#7159");

            //Or your Smtp Email ID and Password
            smtp.EnableSsl = false;
            try
            {
                await smtp.SendMailAsync(mail);
            }
            catch { }
        }


        public string Encrypt(string simpletext)
        {
            byte[] cipheredtext;


            using (Aes aes = Aes.Create())
            {
                ICryptoTransform encryptor = aes.CreateEncryptor(key, iv);
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                        {
                            streamWriter.Write(simpletext);
                        }

                        cipheredtext = memoryStream.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(cipheredtext); ;
        }

        public string Decrypt(string mytext)
        {
            var cipheredtext = Convert.FromBase64String(mytext);
            string simpletext = String.Empty;
            using (Aes aes = Aes.Create())
            {
                ICryptoTransform decryptor = aes.CreateDecryptor(key, iv);
                using (MemoryStream memoryStream = new MemoryStream(cipheredtext))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            simpletext = streamReader.ReadToEnd();
                        }
                    }
                }
            }
            return simpletext;
        }

        private static Random random = new Random();

        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHJKMNPQRSTUVWXYZ123456789abcdefghjkmnpqrstuvwxyz@#$";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
