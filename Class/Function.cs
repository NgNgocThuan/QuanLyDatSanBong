using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDatSanBong.Class
{
    internal class Function
    {
        public void FillCombox(DataTable dt, ComboBox cb, string Display, string Value)
        {
            cb.DataSource = dt;
            cb.DisplayMember = Display;
            cb.ValueMember = Value;
        }
    }
}
