using System;

namespace Excelconversion.Utils
{
    public static class FileNameHelper
    {
        public static string GenerateFileName(string productName, DateTime date)
        {
            // 파일명 생성 규칙
            return $"{productName}_{date:yyyyMMdd}.jpg";
        }
    }
}
