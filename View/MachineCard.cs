using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.View
{
    public partial class MachineCard : UserControl
    {
        Machine machine;
        HomePage home;

        public MachineCard(HomePage home, Machine machine, DateTime? nextDate1, DateTime? nextDate2)
        {
            InitializeComponent();

            this.home = home;
            this.machine = machine;

            if (machine == null) return;

            lblMachineID.Text = machine.MachineID;
            lblLoca.Text = "Xưởng: " + machine.Loca;

            int status = CheckStatus(nextDate1, nextDate2);

            if (status == 1)
            {
                lblSta.Text = "Trạng thái: Vượt cảnh báo";
                this.BackColor = Color.FromArgb(252, 127, 128);
            }
            else if (status == 2)
            {
                lblSta.Text = "Trạng thái: Cảnh báo";
                this.BackColor = Color.FromArgb(255, 255, 129);
            }
            else
            {
                lblSta.Text = "Trạng thái: Bình thường";
            }
        }

        public static int CheckStatus(DateTime? nextDate1, DateTime? nextDate2)
        {
            DateTime today = DateTime.Today;

            bool overdue = false;
            bool warning = false;

            foreach (var date in new[] { nextDate1, nextDate2 })
            {
                if (date == null) continue;

                double daysLeft = (date.Value.Date - today).TotalDays;

                if (daysLeft <= 0)
                    overdue = true;
                else if (daysLeft <= 7)
                    warning = true;
            }

            if (overdue) return 1;
            if (warning) return 2;

            return 0;
        }

        private void MachineCard_DoubleClick(object sender, EventArgs e)
        {
            UpdateChagerInfo form = new UpdateChagerInfo(machine.MachineID);

            form.DataUpdated += () =>
            {
                home.RefreshData();
            };

            form.ShowDialog();
        }
    }
}