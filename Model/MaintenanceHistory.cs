using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSNN_LeLong.Model
{
    internal class MaintenanceHistory
    {
        public int MaintenanceID { get; set; }

        public int ItemID { get; set; }

        public string UserID { get; set; }

        public DateTime MaintenanceDate { get; set; }

        public string MaintencanceContent { get; set; }

        public string Sta { get; set; }
    }
}
