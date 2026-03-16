using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSNN_LeLong.Controller;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.View
{
    public partial class HomePage : Form
    {
        MachineItemController machineItemController = new MachineItemController();
        MachineController machineController = new MachineController();
        private List<object[]> machineMaintenanceCache;
        private List<Machine> machineCache;

        public HomePage()
        {
            InitializeComponent();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void LoadDataFromDatabase()
        {
            var machineItems = machineItemController.GetAllMachineItems();
            machineCache = machineController.GetAllMachines();

            machineMaintenanceCache = machineItems
                .GroupBy(x => x.MachineID)
                .Select(g => new object[]
                {
                    g.Key,
                    g.FirstOrDefault(x => x.ItemName == "Ống chì")?.LastMaintenanceDate,
                    g.FirstOrDefault(x => x.ItemName == "Ống chì")?.NextMaintenanceDate,
                    g.FirstOrDefault(x => x.ItemName == "Cây chì")?.LastMaintenanceDate,
                    g.FirstOrDefault(x => x.ItemName == "Cây chì")?.NextMaintenanceDate
                    }
                ).ToList();
        }

        // Refresh toàn bộ dashboard
        public void RefreshData()
        {
            LoadDataFromDatabase();
            LoadMachine("none");
            LoadStatusCount();
        }

        // Lấy machine từ cache
        private Machine GetMachineFromCache(string machineID)
        {
            return machineCache.FirstOrDefault(x => x.MachineID == machineID);
        }

        // Load machine card
        public void LoadMachine(string filter)
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var row in machineMaintenanceCache)
            {
                string machineID = row[0].ToString();

                DateTime? nextDate1 = row[2] as DateTime?;
                DateTime? nextDate2 = row[4] as DateTime?;

                Machine machine = GetMachineFromCache(machineID);

                int status = CheckStatus(nextDate1, nextDate2);

                bool show = false;

                if (filter == "none")
                    show = true;
                else if (filter == "Vượt cảnh báo" && status == 1)
                    show = true;
                else if (filter == "Cảnh báo" && status == 2)
                    show = true;
                else if (filter == "Đang hoạt động" && status == 0)
                    show = true;

                if (show)
                {
                    MachineCard card = new MachineCard(this, machine, nextDate1, nextDate2);
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
        }

        // Đếm trạng thái
        public void LoadStatusCount()
        {
            int normal = 0;
            int warning = 0;
            int overWarning = 0;

            foreach (var row in machineMaintenanceCache)
            {
                DateTime? nextDate1 = row[2] as DateTime?;
                DateTime? nextDate2 = row[4] as DateTime?;

                int status = CheckStatus(nextDate1, nextDate2);

                if (status == 0)
                    normal++;
                else if (status == 2)
                    warning++;
                else if (status == 1)
                    overWarning++;
            }

            lblNormal.Text = normal.ToString();
            lblWarning.Text = warning.ToString();
            lblOverWarning.Text = overWarning.ToString();
        }

        // Search
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchTerm)) return;

            flowLayoutPanel1.Controls.Clear();

            foreach (var row in machineMaintenanceCache)
            {
                string machineID = row[0].ToString();

                if (machineID.ToLower().Contains(searchTerm))
                {
                    DateTime? nextDate1 = row[2] as DateTime?;
                    DateTime? nextDate2 = row[4] as DateTime?;

                    Machine machine = GetMachineFromCache(machineID);

                    MachineCard card = new MachineCard(this, machine, nextDate1, nextDate2);
                    flowLayoutPanel1.Controls.Add(card);
                }
            }

            if (flowLayoutPanel1.Controls.Count == 0)
            {
                MessageBox.Show("Không tìm thấy máy.");
            }
        }

        // Reload
        private void btnReload_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadMachine("none");
        }

        // Filter
        private void btnFilter_Click(object sender, EventArgs e)
        {
            Filter form = new Filter(this);
            form.ShowDialog();
        }

        private void btnListDetail_Click(object sender, EventArgs e)
        {
            ListDetail form = new ListDetail();
            form.Show();
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private int CheckStatus(DateTime? nextDate1, DateTime? nextDate2)
        {
            DateTime today = DateTime.Today;

            DateTime? minDate = null;

            if (nextDate1 != null && nextDate2 != null)
                minDate = nextDate1 < nextDate2 ? nextDate1 : nextDate2;
            else
                minDate = nextDate1 ?? nextDate2;

            if (minDate == null)
                return 0;

            if (today >= minDate)
                return 1; 

            if ((minDate.Value - today).TotalDays <= 7)
                return 2; 

            return 0;
        }
    }
}

