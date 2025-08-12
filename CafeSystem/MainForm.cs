using CafeSystem.Model;
using CafeSystem.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.FormClosed += MainForm_FormClosed;
        }

        //method to add controls in main form
        private static MainForm _obj;

        public static MainForm Instance
        {
            get
            {
                if (_obj == null)
                {
                    _obj = new MainForm();
                }
                return _obj;
            }
        }

        public void AddContols(Form f)
        {
            ControlsPanel.Controls.Clear();
            f.Dock = DockStyle.Fill;
            f.TopLevel = false;
            ControlsPanel.Controls.Add(f);
            f.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            labelUser.Text = MainClass.USER;
            _obj = this;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AddContols(new HomeForm());
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            frmCategoryView frm = new frmCategoryView();
            AddContols(frm);
            frm.GetData();
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            frmTableView frm = new frmTableView();
            AddContols(frm);
            frm.GetData();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            frmStaffView frm = new frmStaffView();
            AddContols(frm);
            frm.GetData();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            frmProductView frm = new frmProductView();
            AddContols(frm);
            frm.GetData();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            frmPOS frm = new frmPOS();
            frm.Show();
        }

        private void btnKitchen_Click(object sender, EventArgs e)
        {
            AddContols(new frmKitchenView());
        }


    }
}
