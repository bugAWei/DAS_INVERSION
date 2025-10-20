using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DAS.Library.Helpers
{
    public static class FileHelper
    {
        /// <summary>
        /// 获取文件类型
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>返回文件类型标识：tdms、dat长飞、dat715</returns>
        public static string GetFileType(string fileName)
        {
            if (Regex.IsMatch(fileName, @"\.tdms$"))
            {
                return "tdms";
            }
            else if (Regex.IsMatch(fileName, @"\d{14}\.\d+\.dat$"))
            {
                return "dat长飞";  // ✓ 修复：14位连续数字格式
            }
            else if (Regex.IsMatch(fileName,  @"DasPhase.*.dat"))
            {
                return "dat715";  // 8位日期_6位时间格式
            }
            else
            {
                throw new ArgumentException("Unknown file type.");
            }
        }

        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <param name="fileType">文件类型（由GetFileType返回）</param>
        /// <returns>解析出的时间戳</returns>
        public static DateTime GetTimestamp(string fileName, string fileType)
        {
            switch (fileType.ToLower())
            {
                case "tdms":
                    // 解析类似 HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms
                    var tdmsMatch = Regex.Match(fileName, @"_(\d{8})_(\d{6})\.");
                    if (tdmsMatch.Success)
                    {
                        var dateStr = tdmsMatch.Groups[1].Value;
                        var timeStr = tdmsMatch.Groups[2].Value;
                        var timestamp = DateTime.ParseExact(dateStr + timeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        return timestamp;
                    }
                    throw new ArgumentException("Invalid TDMS file format.");

                case "dat长飞":
                    // 解析类似 20250621072751.518.dat
                    var dat715Match = Regex.Match(fileName, @"(\d{14})\.");
                    if (dat715Match.Success)
                    {
                        var dateTimeStr = dat715Match.Groups[1].Value;
                        var timestamp = DateTime.ParseExact(dateTimeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        return timestamp;
                    }
                    throw new ArgumentException("Invalid DAT715 file format.");

                case "dat715":
                    // 解析类似 DasPhase-5-5000-1-50-2450-20250706_120000.dat
                    var datMatch = Regex.Match(fileName, @"(\d{8})_(\d{6})\.");
                    if (datMatch.Success)
                    {
                        var dateStr = datMatch.Groups[1].Value;
                        var timeStr = datMatch.Groups[2].Value;
                        var timestamp = DateTime.ParseExact(dateStr + timeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        return timestamp;
                    }
                    throw new ArgumentException("Invalid DAT file format.");

                default:
                    throw new ArgumentException("Unknown file type.");
            }
        }
    }
}