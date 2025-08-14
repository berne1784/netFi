
using System.Data;

namespace CapaCorreos.Model
{
    public class SocioTrx
    {
        public string Code { get; set; }
        public string FullNames { get; set; }
        public string CellPhone { get; set; }
        public string Mail { get; set; }

        public static SocioTrx FromDT(DataTable dt)
        {
            return new SocioTrx()
            {
                Code = dt.Rows[0]["CODE"].ToString(),
                FullNames = dt.Rows[0]["FULL_NAMES"].ToString(),
                CellPhone = dt.Rows[0]["CELL_PHONE"].ToString(),
                Mail = dt.Rows[0]["MAIL"].ToString(),

            };
        }
    }
}
