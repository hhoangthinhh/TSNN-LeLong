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

namespace TSNN_LeLong.View
{
    public partial class ListDetail : Form
    {
        MachineItemController controller = new MachineItemController();
        public ListDetail()
        {
            InitializeComponent();

        }
        private void ListDetail_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var list = controller.GetAllMachineItems();

            dataGridView1.Rows.Clear();

            MessageBox.Show(list.Count.ToString());
        }
    }
}
