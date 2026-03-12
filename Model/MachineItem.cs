using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSNN_LeLong.Model
{
    internal class MachineItem
    {
        public int ItemID { get; set; }

        public string MachineID { get; set; }

        public string ItemName { get; set; }

        public int MaintainanceCycle { get; set; }

        public DateTime LastMaintenanceDate { get; set; }

        public DateTime NextMaintenanceDate { get; set; }
    }
}
