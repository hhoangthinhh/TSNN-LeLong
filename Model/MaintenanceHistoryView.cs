using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSNN_LeLong.Model
{
    internal class MaintenanceHistoryView
    {
        public string MachineID { get; set; }

        public string MachineName { get; set; }

        public string ItemName { get; set; }

        public DateTime MaintenanceDate { get; set; }

        public string MaintencanceContent { get; set; }

        public string FullName { get; set; }
    }
}
