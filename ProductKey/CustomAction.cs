using Microsoft.Deployment.WindowsInstaller;
using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

namespace ProductKeyCustomAction
{
    public class CustomActions
    {
        const string SecretSalt = "SECRET_2026";

        [CustomAction]
        public static ActionResult VerifyProductKey(Session session)
        {
            session.Log("XL++: Product key validation started");

            try
            {
                string first = (session["FIRSTNAME"] ?? "").Trim();
                string last = (session["LASTNAME"] ?? "").Trim();
                string email = (session["EMAILID"] ?? "").Trim();
                string emp = (session["EMPID"] ?? "").Trim();
                string key = (session["PRODUCTKEY"] ?? "").Trim();

                session.Log("XL++: First Name = " + first);
                session.Log("XL++: Last Name = " + last);
                session.Log("XL++: Email = " + email);
                session.Log("XL++: Employee ID = " + emp);
                session.Log("XL++: User Product Key = " + key);

                string mac = NormalizeMac(GetMac());

                session.Log("XL++: Detected MAC Address = " + mac);

                session["MACADDRESS"] = mac;

                string expected =
                    GenerateKey(first, last, email, emp, mac);

                session.Log("XL++: Expected Product Key = " + expected);

                if (!Clean(key).Equals(Clean(expected)))
                {
                    session.Log("XL++: Product key validation FAILED");

                    session["PRODUCTKEY_VALIDATION_SUCCESS"] = "0";

                    ShowError(session, "Invalid product key");

                    return ActionResult.Success;
                }

                session.Log("XL++: Product key validation SUCCESS");

                session["PRODUCTKEY_VALIDATION_SUCCESS"] = "1";

                return ActionResult.Success;
            }
            catch (Exception ex)
            {
                session.Log("XL++: ERROR during validation: " + ex.Message);

                session["PRODUCTKEY_VALIDATION_SUCCESS"] = "0";

                return ActionResult.Success;
            }
        }

        static string GenerateKey(
            string first,
            string last,
            string email,
            string emp,
            string mac)
        {
            string input =
                (first + last + email + emp + mac + SecretSalt)
                .Replace(" ", "")
                .ToUpperInvariant();

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash =
                    sha.ComputeHash(
                        Encoding.UTF8.GetBytes(input));

                string raw =
                    BitConverter.ToString(hash)
                    .Replace("-", "")
                    .Substring(0, 16);

                return string.Join("-",
                    Enumerable.Range(0, raw.Length / 4)
                    .Select(i => raw.Substring(i * 4, 4)));
            }
        }

        static string Clean(string k)
        {
            return k.Replace("-", "")
                    .Trim()
                    .ToUpperInvariant();
        }

        static string GetMac()
        {
            var adapters = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Unknown &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Ppp &&
                    n.GetPhysicalAddress().GetAddressBytes().Length == 6)
                .ToList();

            // 1️⃣ Prefer WiFi
            var wifi = adapters
                .FirstOrDefault(n =>
                    n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211);

            if (wifi != null)
                return wifi.GetPhysicalAddress().ToString();

            // 2️⃣ Prefer Ethernet
            var ethernet = adapters
                .FirstOrDefault(n =>
                    n.NetworkInterfaceType == NetworkInterfaceType.Ethernet);

            if (ethernet != null)
                return ethernet.GetPhysicalAddress().ToString();

            // 3️⃣ Fallback
            var any = adapters.FirstOrDefault();

            if (any != null)
                return any.GetPhysicalAddress().ToString();

            return "UNKNOWN";
        }

        static string NormalizeMac(string mac)
        {
            return mac.Replace(":", "")
                      .Replace("-", "")
                      .Trim()
                      .ToUpperInvariant();
        }

        static void ShowError(Session s, string msg)
        {
            Record r = new Record(0);
            r.FormatString = msg;
            s.Message(InstallMessage.Error, r);
        }
    }
}