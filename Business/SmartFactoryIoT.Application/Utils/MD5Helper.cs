using System.Security.Cryptography;
using System.Text;

namespace SmartFactoryIoT.Application.Utils
{
    /// <summary>
    /// MD5 工具（用户密码 / RFID 签名通用）
    /// </summary>
    public static class MD5Helper
    {
        /// <summary>
        /// 计算 32 位小写 MD5
        /// </summary>
        public static string Hash(string input)
        {
            if (input == null) input = string.Empty;
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder(32);
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        /// <summary>
        /// 计算 32 位大写 MD5
        /// </summary>
        public static string HashUpper(string input) => Hash(input).ToUpperInvariant();
    }
}
