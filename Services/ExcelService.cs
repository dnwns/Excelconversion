using Excelconversion.Models;
using System.Collections.Generic;

namespace Excelconversion.Services
{
    public class ExcelService
    {
        public List<ProductInfo> ReadProductInfos(string filePath)
        {
            // 엑셀 파일 읽기 로직
            return new List<ProductInfo>();
        }

        public void WriteStoreExcel(List<ProductInfo> products, string filePath)
        {
            // 스토어 등록용 엑셀 작성 로직
        }
    }
}
