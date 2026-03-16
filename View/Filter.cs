using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TSNN_LeLong.View
{
    public partial class Filter : Form
    {
        HomePage mainForm;
        public Filter(HomePage form)
        {
            InitializeComponent();
            mainForm = form;
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (i != e.Index)
                {
                    checkedListBox1.SetItemChecked(i, false);
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count > 0)
            {
                string filter = checkedListBox1.CheckedItems[0].ToString();

                mainForm.LoadMachine(filter);
            }

            this.Close();
        }
    }
}
