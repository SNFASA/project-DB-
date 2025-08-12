using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Mysqlx.Resultset;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CafeSystem.Model
{
    public partial class frmPOS : Form
    {
        public frmPOS()
        {
            InitializeComponent();
        }

        public int MainID = 0;
        public string OrderType = "";
        public int driverID = 0;
        public string customerName = "";
        public string customerPhone = "";

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyRoundedCorners(FlowLayoutPanel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90); // Top-left
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90); // Top-right
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90); // Bottom-right
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90); // Bottom-left
            path.CloseFigure();

            panel.Region = new Region(path);
        }

        private void ApplyRoundedCorners(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90); // Top-left
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90); // Top-right
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90); // Bottom-right
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90); // Bottom-left
            path.CloseFigure();

            panel.Region = new Region(path);
        }

        private void frmPOS_Load(object sender, EventArgs e)
        {

            guna2DataGridView1.BorderStyle = BorderStyle.FixedSingle;
            AddCategory();
            ApplyRoundedCorners(CategoryPanel, 30);
            ApplyRoundedCorners(ProductPanel, 30);
            ApplyRoundedCorners(guna2Panel3, 30);
            ApplyRoundedCorners(panel1, 30);
            btnCheckout.BorderRadius = 10;

            guna2DataGridView1.CellContentClick -= guna2DataGridView1_CellContentClick;
            guna2DataGridView1.CellContentClick += guna2DataGridView1_CellContentClick;

            ProductPanel.Controls.Clear();
            LoadProducts();
        }

        private void AddCategory()
        {
            string qry = "Select * from Category";
            MySqlCommand cmd = new MySqlCommand(qry, MainClass.con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            CategoryPanel.Controls.Clear();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Guna.UI2.WinForms.Guna2Button b = new Guna.UI2.WinForms.Guna2Button();
                    b.CheckedState.FillColor = Color.White;
                    b.BorderRadius = 20;
                    b.ForeColor = Color.Black;
                    b.FillColor = Color.FromArgb(241, 241, 241);
                    b.Size = new Size(150, 45);
                    b.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
                    b.Text = row["catName"].ToString();

                    b.Click += new EventHandler(b_Click);

                    CategoryPanel.Controls.Add(b);
                }
            }
        }

        private void b_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button b = (Guna.UI2.WinForms.Guna2Button)sender;
            if (b.Text == "All Categories")
            {
                txtSearch.Text = "1";
                txtSearch.Text = "";
                return;
            }

            foreach (var item in ProductPanel.Controls)
            {
                var pro = (ucProduct)item;
                pro.Visible = pro.PCategory.ToLower().Contains(b.Text.Trim().ToLower());
            }
        }

        private void AddItems(string id, string proID, string name, string cat, string price, Image pimage)
        {
            var w = new ucProduct()
            {
                PName = name,
                PPrice = price,
                PCategory = cat,
                PImage = pimage,
                id = Convert.ToInt32(proID)
            };

            ProductPanel.Controls.Add(w);

            w.OnSelect += (ss, ee) =>
            {
                var wdg = (ucProduct)ss;

                foreach (DataGridViewRow item in guna2DataGridView1.Rows)
                {

                    if (Convert.ToInt32(item.Cells["proID"].Value) == wdg.id)
                    {
                        int qty = int.Parse(item.Cells["dgvQty"].Value.ToString()) + 1;
                        item.Cells["dgvQty"].Value = qty;

                        double unitPrice = double.Parse(item.Cells["dgvPrice"].Value.ToString());
                        item.Cells["dgvAmount"].Value = qty * unitPrice;

                        GetTotal();

                        return;
                    }
                }

                guna2DataGridView1.Rows.Add(new object[] { 0, 0, wdg.id, wdg.PName, 1, wdg.PPrice, wdg.PPrice });
                GetTotal();
            };
        }


        private void LoadProducts()
        {
            string qry = "Select * from products inner join category on catID = CategoryID ";
            MySqlCommand cmd = new MySqlCommand(qry, MainClass.con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow item in dt.Rows)
            {
                Byte[] imagearray = (byte[])item["pImage"];
                byte[] imagebytearray = imagearray;

                AddItems(
                            "0",
                            item["pID"].ToString(),
                            item["pName"].ToString(),
                            item["catName"].ToString(),
                            item["pPrice"].ToString(),
                            Image.FromStream(new MemoryStream((imagearray)))
                        );
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            foreach (var item in ProductPanel.Controls)
            {
                var pro = (ucProduct)item;
                pro.Visible = pro.PName.ToLower().Contains(txtSearch.Text.Trim().ToLower());
            }
        }

        private void guna2DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int count = 0;

            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                count++;
                row.Cells[0].Value = count;
            }
        }

        private void GetTotal()
        {
            double tot = 0;
            lblTotal.Text = "";
            foreach (DataGridViewRow item in guna2DataGridView1.Rows)
            {
                tot += double.Parse(item.Cells["dgvAmount"].Value.ToString());

            }

            lblTotal.Text = tot.ToString("N2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            guna2DataGridView1.Rows.Clear();

            MainID = 0;
            lblTotal.Text = "00";
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            OrderType = "Delivery";

            frmAddCustomer frm = new frmAddCustomer();
            frm.mainID = MainID;
            frm.orderType = OrderType;
            MainClass.BlurBackground(frm);

            if (frm.txtName.Text != "")
            {
                driverID = frm.driverID;
                lblDriverName.Text =    "Name         :   " + frm.txtName.Text + "\n\n" +
                                        "Phone No   :   " + frm.txtPhone.Text + "\n\n" +
                                        "Driver         :   " + frm.cbDriver.Text;
                lblDriverName.Visible = true;
                customerName = frm.txtName.Text;
                customerPhone = frm.txtPhone.Text;
            }
        
        }

        private void btnTake_Click(object sender, EventArgs e)
        {
            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            OrderType = "Take Away";

            frmAddCustomer frm = new frmAddCustomer();
            frm.mainID = MainID;
            frm.orderType = OrderType;
            MainClass.BlurBackground(frm);

            if (frm.txtName.Text != "")
            {
                driverID = frm.driverID;
                lblDriverName.Text = "Name         :   " + frm.txtName.Text + "\n\n" +
                                     "Phone No  :   " + frm.txtPhone.Text ;
                lblDriverName.Visible = true;
                customerName = frm.txtName.Text;
                customerPhone = frm.txtPhone.Text;
            }
        }

        private void btnDine_Click(object sender, EventArgs e)
        {
            OrderType = "Dine In";
            lblDriverName.Visible = false;

            frmTableSelect frm = new frmTableSelect();
            MainClass.BlurBackground(frm);
            if (frm.TableName != "")
            {
                lblTable.Text = frm.TableName;
                lblTable.Visible = true;
            }
            else
            {
                lblTable.Text = "";
                lblTable.Visible = false;
            }

            frmWaiterSelect frm2 = new frmWaiterSelect();
            MainClass.BlurBackground(frm2);
            if (frm2.waiterName != "")
            {
                lblWaiter.Text = frm2.waiterName;
                lblWaiter.Visible = true;
            }
            else
            {
                lblWaiter.Text = "";
                lblWaiter.Visible = false;
            }
        }

        private void btnKot_Click(object sender, EventArgs e)
        {
            string qry1 = "";
            string qry2 = "";

            int detailID = 0;

            if (MainID == 0)
            {
                qry1 = @"INSERT INTO tblMain 
                (aDate, aTime, TableName, WaiterName, status, orderType, total, received, changes, driverID, CustName,CustPhone)
                VALUES 
                (@aDate, @aTime, @TableName, @WaiterName, @status, @orderType, @total, @received, @changes, @driverID, @CustName, @CustPhone);
                SELECT LAST_INSERT_ID();";

            }
            else
            {
                qry1 = @"UPDATE tblMain SET 
                 status = @status, total = @total, received = @received, changes = @changes 
                 WHERE MainID = @ID";
            }



            MySqlCommand cmd = new MySqlCommand(qry1, MainClass.con);
            cmd.Parameters.AddWithValue("@ID", MainID);
            cmd.Parameters.AddWithValue("@aDate", DateTime.Now.Date);
            cmd.Parameters.AddWithValue("@aTime", DateTime.Now.ToShortTimeString());
            cmd.Parameters.AddWithValue("@TableName", lblTable.Text);
            cmd.Parameters.AddWithValue("@WaiterName", lblWaiter.Text);
            cmd.Parameters.AddWithValue("@status", "Pending");
            cmd.Parameters.AddWithValue("@orderType", OrderType);
            cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lblTotal.Text));
            cmd.Parameters.AddWithValue("@received", 0.0);
            cmd.Parameters.AddWithValue("@changes", 0.0);
            if (OrderType == "Dine In" || OrderType == "Take Away")
            {
                cmd.Parameters.AddWithValue("@driverID", DBNull.Value);
            }
            else
            {
                // For future-proofing: use driverID only if needed (e.g., Delivery)
                cmd.Parameters.AddWithValue("@driverID", driverID);
            }
           
            cmd.Parameters.AddWithValue("@CustName", customerName);
            cmd.Parameters.AddWithValue("@CustPhone", customerPhone);

            if (MainClass.con.State == ConnectionState.Closed) { MainClass.con.Open(); }
            if (MainID == 0)
                MainID = Convert.ToInt32(cmd.ExecuteScalar());
            else
                cmd.ExecuteNonQuery();
            if (MainClass.con.State == ConnectionState.Open) { MainClass.con.Close(); }

            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                detailID = Convert.ToInt32(row.Cells["dgvid"].Value);

                if (detailID == 0)
                {
                    qry2 = @"INSERT INTO tblDetails 
                     (MainID, proID, qty, price, amount) 
                     VALUES (@MainID, @proID, @qty, @price, @amount)";

                }
                else
                {
                    qry2 = @"UPDATE tblDetails SET 
                     proID = @proID, qty = @qty, price = @price, amount = @amount 
                     WHERE DetailID = @ID";
                }

                MySqlCommand cmd2 = new MySqlCommand(qry2, MainClass.con);
                cmd2.Parameters.AddWithValue("@ID", detailID);
                cmd2.Parameters.AddWithValue("@MainID", MainID);
                cmd2.Parameters.AddWithValue("@proID", row.Cells["proID"].Value);
                cmd2.Parameters.AddWithValue("@qty", row.Cells["dgvQty"].Value);
                cmd2.Parameters.AddWithValue("@price", row.Cells["dgvPrice"].Value);
                cmd2.Parameters.AddWithValue("@amount", row.Cells["dgvAmount"].Value);

                if (MainClass.con.State == ConnectionState.Closed) { MainClass.con.Open(); }
                cmd2.ExecuteNonQuery();
                if (MainClass.con.State == ConnectionState.Open) { MainClass.con.Close(); }

            }
            guna2MessageDialog1.Show("Saved Successfully");
            MainID = 0;
            detailID = 0;
            guna2DataGridView1.Rows.Clear();

            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            lblTotal.Text = "00";
            lblDriverName.Text = "";
        }

        public int id = 0;

        private void btnBill_Click(object sender, EventArgs e)
        {
            frmBillList frm = new frmBillList();
            MainClass.BlurBackground(frm);

            if (frm.MainID > 0)
            {
                id = frm.MainID;
                MainID = frm.MainID;
                LoadEntries();
            }
        }

        private void LoadEntries()
        {
            string qry = @"Select * from tblMain m
                              inner join tblDetails d on m.MainID = d.MainID
                              inner join products p on p.pID = d.proID
                              Where m.MainID = " + id + "";

            MySqlCommand cmd2 = new MySqlCommand(qry, MainClass.con); // ✅ Use MySqlCommand
            DataTable dt2 = new DataTable();
            MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2); // ✅ Use MySqlDataAdapter
            da2.Fill(dt2);

            if (dt2.Rows[0]["orderType"].ToString() == "Delivery")
            {
                btnDelivery.Checked = true;
                lblWaiter.Visible = false;
                lblTable.Visible = false;
            }
            else if (dt2.Rows[0]["orderType"].ToString() == "Take away")
            {
                btnTake.Checked = true;
                lblWaiter.Visible = false;
                lblTable.Visible = false;
            }
            else
            {
                btnDine.Checked = true;
                lblWaiter.Visible = true;
                lblTable.Visible = true;
            }

            guna2DataGridView1.Rows.Clear();

            foreach (DataRow item in dt2.Rows)
            {
                lblTable.Text = item["TableName"].ToString();
                lblWaiter.Text = item["WaiterName"].ToString();

                string detailid = item["DetailID"].ToString();
                string proName = item["pName"].ToString();
                string proid = item["proID"].ToString();
                string qty = item["qty"].ToString();
                string price = item["price"].ToString();
                string amount = item["amount"].ToString();

                object[] obj = { 0, detailid, proid, proName, qty, price, amount };
                guna2DataGridView1.Rows.Add(obj);
            }

            GetTotal();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            frmCheckout frm = new frmCheckout();
            frm.MainID = id;
            frm.amt = Convert.ToDouble(lblTotal.Text);
            MainClass.BlurBackground(frm);

            MainID = 0;
            guna2DataGridView1.Rows.Clear();
            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            lblTotal.Text = "00";
        }

        private void btnHold_Click(object sender, EventArgs e)
        {
            string qry1 = "";
            string qry2 = "";

            int detailID = 0;

            if (OrderType == "")
            {
                guna2MessageDialog1.Show("Please select order type");
                return;
            }

            if (MainID == 0)
            {
                qry1 = @"INSERT INTO tblMain 
                (aDate, aTime, TableName, WaiterName, status, orderType, total, received, changes, driverID, CustName,CustPhone)
                VALUES 
                (@aDate, @aTime, @TableName, @WaiterName, @status, @orderType, @total, @received, @changes, @driverID, @CustName, @CustPhone);
                SELECT LAST_INSERT_ID();";

            }
            else
            {
                qry1 = @"UPDATE tblMain SET 
                 status = @status, total = @total, received = @received, changes = @changes 
                 WHERE MainID = @ID";
            }



            MySqlCommand cmd = new MySqlCommand(qry1, MainClass.con);
            cmd.Parameters.AddWithValue("@ID", MainID);
            cmd.Parameters.AddWithValue("@aDate", DateTime.Now.Date);
            cmd.Parameters.AddWithValue("@aTime", DateTime.Now.ToShortTimeString());
            cmd.Parameters.AddWithValue("@TableName", lblTable.Text);
            cmd.Parameters.AddWithValue("@WaiterName", lblWaiter.Text);
            cmd.Parameters.AddWithValue("@status", "Hold");
            cmd.Parameters.AddWithValue("@orderType", OrderType);
            cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lblTotal.Text));
            cmd.Parameters.AddWithValue("@received", 0.0);
            cmd.Parameters.AddWithValue("@changes", 0.0);
            cmd.Parameters.AddWithValue("@driverID", driverID);
            cmd.Parameters.AddWithValue("@CustName", customerName);
            cmd.Parameters.AddWithValue("@CustPhone", customerPhone);

            if (MainClass.con.State == ConnectionState.Closed) { MainClass.con.Open(); }
            if (MainID == 0)
                MainID = Convert.ToInt32(cmd.ExecuteScalar());
            else
                cmd.ExecuteNonQuery();
            if (MainClass.con.State == ConnectionState.Open) { MainClass.con.Close(); }

            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                detailID = Convert.ToInt32(row.Cells["dgvid"].Value);

                if (detailID == 0)
                {
                    qry2 = @"INSERT INTO tblDetails 
                     (MainID, proID, qty, price, amount) 
                     VALUES (@MainID, @proID, @qty, @price, @amount)";

                }
                else
                {
                    qry2 = @"UPDATE tblDetails SET 
                     proID = @proID, qty = @qty, price = @price, amount = @amount 
                     WHERE DetailID = @ID";
                }

                MySqlCommand cmd2 = new MySqlCommand(qry2, MainClass.con);
                cmd2.Parameters.AddWithValue("@ID", detailID);
                cmd2.Parameters.AddWithValue("@MainID", MainID);
                cmd2.Parameters.AddWithValue("@proID", row.Cells["proID"].Value);
                cmd2.Parameters.AddWithValue("@qty", row.Cells["dgvQty"].Value);
                cmd2.Parameters.AddWithValue("@price", row.Cells["dgvPrice"].Value);
                cmd2.Parameters.AddWithValue("@amount", row.Cells["dgvAmount"].Value);

                if (MainClass.con.State == ConnectionState.Closed) { MainClass.con.Open(); }
                cmd2.ExecuteNonQuery();
                if (MainClass.con.State == ConnectionState.Open) { MainClass.con.Close(); }

            }
            guna2MessageDialog1.Show("Saved Successfully");
            MainID = 0;
            detailID = 0;
            guna2DataGridView1.Rows.Clear();

            lblTable.Text = "";
            lblWaiter.Text = "";
            lblTable.Visible = false;
            lblWaiter.Visible = false;
            lblTotal.Text = "00";
            lblDriverName.Text = "";
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= guna2DataGridView1.Rows.Count) return;
            if (guna2DataGridView1.Rows[e.RowIndex].IsNewRow) return;

            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "dgvdel")
            {
                
                {
                    guna2DataGridView1.Rows.RemoveAt(e.RowIndex);
                    GetTotal();
                }
            }
        }


    }
}
