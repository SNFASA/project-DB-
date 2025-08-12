using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeSystem
{
    class MainClass
    {
        public static readonly string con_string = "server=localhost;user=root;password=Azila_0288;database=cafeSystem;";
        public static MySqlConnection con = new MySqlConnection(con_string);

        public static bool IsValidUser(string user, string pass)
        {
            bool isValid = false;

            string qry = "SELECT * FROM users WHERE username = @user AND upass = @pass";
            MySqlCommand cmd = new MySqlCommand(qry, con);
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@pass", pass);

            DataTable dt = new DataTable();
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            try
            {
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    isValid = true;
                    USER = dt.Rows[0]["uName"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            return isValid;
        }

        public static string user;

        public static string USER
        {
            get { return user; }
            private set { user = value; }
        }

        //method for curd operation

        /// <summary>
        /// Executes an SQL query with parameters
        /// </summary>
        /// <param name="qry">The SQL query to execute</param>
        /// <param name="ht">A <see cref="Hashtable"/> containing the parameters for the query</param>
        /// <returns>The number of rows affected by the query</returns>
        public static int SQL(string qry, Hashtable ht)
        {
            int res = 0;
            try
            {
                MySqlCommand cmd = new MySqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;

                foreach (DictionaryEntry item in ht)
                {
                    cmd.Parameters.AddWithValue(item.Key.ToString(), item.Value);
                }

                if (con.State == ConnectionState.Closed) con.Open();
                res = cmd.ExecuteNonQuery();
                if (con.State == ConnectionState.Open) con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in SQL(): " + ex.ToString());
                con.Close();
            }

            return res;
        }

        /// <summary>
        /// Loads data into a <see cref="DataGridView"/> from a MySQL query.
        /// <para>
        /// This method is used to load data into a DataGridView from a MySQL query.
        /// It also sets the data bindings for the column headers of the DataGridView.
        /// </para>
        /// <list type="bullet">
        /// <item>
        /// <term>qry</term>
        /// <description>The MySQL query to execute</description>
        /// </item>
        /// <item>
        /// <term>gv</term>
        /// <description>The DataGridView to load the data into</description>
        /// </item>
        /// <item>
        /// <term>lb</term>
        /// <description>The ListBox that contains the column headers for the data</description>
        /// </item>
        /// </list>
        /// </summary>
        public static void LoadData(string qry, DataGridView gv, ListBox lb)
        {
            //serial no in gridview

            gv.CellFormatting += new DataGridViewCellFormattingEventHandler(gv_CellFormatting);
            try
            {
                MySqlCommand cmd = new MySqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                for (int i = 0; i < lb.Items.Count; i++)
                {
                    string colNam1 = ((DataGridViewColumn)lb.Items[i]).Name;
                    gv.Columns[colNam1].DataPropertyName = dt.Columns[i].ToString();
                }

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in LoadData(): " + ex.ToString());
                con.Close();
            }
        }


        private static void gv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Guna.UI2.WinForms.Guna2DataGridView gv = (Guna.UI2.WinForms.Guna2DataGridView)sender;
            int count = 0;

            foreach (DataGridViewRow row in gv.Rows)
            {
                count++;
                row.Cells[0].Value = count;
            }
        }

        public static void BlurBackground(Form Model)
        {
            Form Background = new Form();
            using (Model)
            {
                Background.StartPosition = FormStartPosition.Manual;
                Background.FormBorderStyle = FormBorderStyle.None;
                Background.Opacity = 0.5d;
                Background.BackColor = Color.Black;
                Background.Size = MainForm.Instance.Size;
                Background.Location = MainForm.Instance.Location;
                Background.ShowInTaskbar = false;
                Background.Show();
                Model.Owner = Background;
                Model.ShowDialog(Background);
                Background.Dispose();
            }
        }

        public static void CBFill(string qry, ComboBox cb)
        {
            MySqlCommand cmd = new MySqlCommand(qry, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb.DisplayMember = "name";
            cb.ValueMember = "id";
            cb.DataSource = dt;
            cb.SelectedIndex = -1;
        }
    }
}
