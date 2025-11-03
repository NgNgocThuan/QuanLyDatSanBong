using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDatSanBong.Class
{
    public static  class TienIch
    {
        public static string SinhMaTuDong(string TenBang, string prefix, string TruongMa)
        {
            DataProcessor dtBase = new DataProcessor();

            string sql = $"select max({TruongMa}) from {TenBang} where {TruongMa} like '{prefix}%'";
            DataTable dt = dtBase.ReadData(sql);
            string maCu = dt.Rows[0][0].ToString();
            int so = 1;
            if (!string.IsNullOrEmpty(maCu))
            {
                string num = maCu.Substring(prefix.Length);
                int.TryParse(num, out so);
                so++;
            }
            string maMoi = prefix + so.ToString("000");
            return maMoi;
        }
    }
}
