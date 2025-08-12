using CafeSystem.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeSystem.View
{
    public partial class frmTableView : SampleView
    {
        public frmTableView()
        {
            InitializeComponent();
        }

        private void frmTableView_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public void GetData()
        {
            string qry = "Select * From tables where tname like '%" + txtSearch.Text + "%' ";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvid);
            lb.Items.Add(dgvName);

            MainClass.LoadData(qry, guna2DataGridView1, lb);
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            //frmTableAdd frm = new frmTableAdd();
            //frm.ShowDialog();

            MainClass.BlurBackground(new frmTableAdd());
            GetData();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Skip if no cell or header is clicked
            if (e.RowIndex < 0 || guna2DataGridView1.CurrentCell == null)
                return;

            string colName = guna2DataGridView1.CurrentCell.OwningColumn.Name;

            // Prevent null row
            DataGridViewRow currentRow = guna2DataGridView1.Rows[e.RowIndex];
            if (currentRow == null)
                return;

            if (colName == "dgvedit")
            {
                // Perform edit
                frmTableAdd frm = new frmTableAdd();
                frm.id = Convert.ToInt32(currentRow.Cells["dgvid"].Value);
                frm.txtName.Text = Convert.ToString(currentRow.Cells["dgvName"].Value);

                frm.ShowDialog();
                GetData();
            }
            else if (colName == "dgvdel")
            {
                // Confirm before delete
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Question;
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.YesNo;
                if (guna2MessageDialog1.Show("Are you sure you want to delete?") == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(currentRow.Cells["dgvid"].Value);
                    string qry = "DELETE FROM tables WHERE tid = " + id;

                    Hashtable ht = new Hashtable();
                    MainClass.SQL(qry, ht);

                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Show("Deleted Successfully");
                    GetData();
                }
            }
        }
    }
}
