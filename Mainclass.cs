using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PROJECTDBMS
{
    class Mainclass
    {
        public static readonly string con_string =
@"Data Source=localhost\SQLEXPRESS;Initial Catalog=PROJECTDBMS;Integrated Security=True;";


        public static bool IsValidUser(string emailbox, string passbox)
        {
            bool isValid = false;

            string qry = "SELECT USERNAME, USERPASS FROM USERS WHERE UPPER(LTRIM(RTRIM(EMAIL))) = @Email";

            using (SqlConnection con = new SqlConnection(con_string))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@Email", emailbox.Trim().ToUpper());

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable userTable = new DataTable();
                    adapter.Fill(userTable);

                    if (userTable.Rows.Count > 0)
                    {
                        string storedPassword = userTable.Rows[0]["USERPASS"].ToString().Trim();

                        if (storedPassword == passbox.Trim())
                        {
                            isValid = true;
                            USER = userTable.Rows[0]["USERNAME"].ToString();
                        }
                    }
                }
            }

            return isValid;
        }

        public static string USER
        {
            get;
            private set;
        }

        public static string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public static bool SendOTPEmail(string userEmail, string otp)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("sulenagri@gmail.com");
                mail.To.Add(userEmail);
                mail.Subject = "Password Reset OTP";
                mail.Body = $"Your OTP for password reset is: {otp}";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("sulenagri@gmail.com", "wtnf prpm rgzo ctih"); // Use app password here
                smtp.EnableSsl = true;
                smtp.Timeout = 20000;

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email sending failed: " + ex.Message);
                return false;
            }
        }


        public static bool ResetPassword(string email, string newPassword)
        {
            string qry = "UPDATE USERS SET USERPASS = @NewPassword WHERE UPPER(LTRIM(RTRIM(EMAIL))) = @Email";

            using (SqlConnection con = new SqlConnection(con_string))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(qry, con))
                {
                    cmd.Parameters.AddWithValue("@NewPassword", newPassword.Trim());
                    cmd.Parameters.AddWithValue("@Email", email.Trim().ToUpper());

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public static int SQL(string qry, Hashtable ht)
        {
            int res = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(con_string))
                {
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        foreach (DictionaryEntry item in ht)
                        {
                            cmd.Parameters.AddWithValue(item.Key.ToString(), item.Value);
                        }

                        if (con.State == ConnectionState.Closed) { con.Open(); }
                        res = cmd.ExecuteNonQuery();
                        if (con.State == ConnectionState.Open) { con.Close(); }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                
            }

            return res;
        }

        public static void LoadData(string qry, DataGridView gv, ListBox lb)
        {
            gv.CellFormatting += new DataGridViewCellFormattingEventHandler(gv_CellFormatting);

            try
            {
                using (SqlConnection con = new SqlConnection(con_string))
                {
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Map columns from the DataTable to the DataGridView
                        for (int i = 0; i < lb.Items.Count; i++)
                        {
                            string colName = lb.Items[i].ToString(); // Treat ListBox items as strings
                            if (gv.Columns.Contains(colName)) // Ensure index does not exceed DataTable column count
                            {
                                gv.Columns[colName].DataPropertyName = dt.Columns[i].ColumnName;
                            }
                        }

                        gv.DataSource = dt; // Bind DataTable to DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static bool ExecuteQuery(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(con_string))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                return true; // Query executed successfully
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Query execution failed
            }
        }

        private static void gv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView gv = (DataGridView)sender;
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

                // Cover the entire screen
                Background.Size = Screen.PrimaryScreen.Bounds.Size;
                Background.Location = Screen.PrimaryScreen.Bounds.Location;

                Background.ShowInTaskbar = false;
                Background.Show();

                // Set the model form's owner to the background
                Model.Owner = Background;

                // Show the model form
                Model.ShowDialog(Background);

                // Dispose of the background form
                Background.Dispose();
            }
        }


        //For cb to Fill

        public static void CBFill(string qry, ComboBox cb)
        {
            using (SqlConnection con = new SqlConnection(con_string))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "name";
                cb.ValueMember = "id";
                cb.DataSource = dt;
                cb.SelectedIndex = -1;
            }
        }

        public DataRow GetBillHeader(int mainID)
        {
            DataTable headerData = new DataTable();
            using (SqlConnection conn = new SqlConnection(con_string))
            {
                string query = @"
        SELECT 
            CustName, 
            orderType, 
            aDate, 
            total 
        FROM tblMain 
        WHERE MainID = @MainID"; // Use mainID here
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MainID", mainID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(headerData);
            }
            return headerData.Rows.Count > 0 ? headerData.Rows[0] : null;
        }

        public DataTable GetReceiptData(int mainID)
        {
            DataTable receiptData = new DataTable();
            using (SqlConnection conn = new SqlConnection(con_string))
            {
                string query = @"
            SELECT 
                PRODUCTS.pName, 
                tblDetails.qty, 
                tblDetails.price, 
                (tblDetails.qty * tblDetails.price) as Amount 
            FROM tblDetails 
            INNER JOIN PRODUCTS  ON tblDetails.proID = PRODUCTS.pID
            WHERE tblDetails.MainID = @MainID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MainID", mainID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(receiptData);
            }
            return receiptData;
        }

        public static DataTable GetTopOrderedItems()
        {
            string query = @"
        SELECT TOP 5 pName, COUNT(*) AS OrderCount
        FROM tblDetails
        INNER JOIN PRODUCTS ON tblDetails.proID = PRODUCTS.pID
        GROUP BY pName
        ORDER BY OrderCount DESC";

            return ExecuteQueryAndGetData(query);
        }

        public static DataTable GetLeastOrderedItems()
        {
            string query = @"
        SELECT TOP 5 pName, COUNT(*) AS OrderCount
        FROM tblDetails
        INNER JOIN PRODUCTS ON tblDetails.proID = PRODUCTS.pID
        GROUP BY pName
        ORDER BY OrderCount ASC";

            return ExecuteQueryAndGetData(query);
        }

        private static DataTable ExecuteQueryAndGetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(con_string))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public static bool PlaceOrder(int productId, int quantity, int mainID, decimal price)
        {
            // Insert the order details into tblDetails (or your equivalent order tracking table)
            string insertOrderQuery = @"
        INSERT INTO tblDetails (proID, qty, price, MainID)
        VALUES (@ProductID, @Quantity, @Price, @MainID)";

            using (SqlConnection con = new SqlConnection(con_string))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(insertOrderQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@MainID", mainID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            // Optionally update the order count in PRODUCTS table if necessary
                            UpdateProductOrderCount(productId);
                            return true; // Order placed successfully
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error placing order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return false;
        }

        // Optionally, update the order count for the product in the PRODUCTS table
        private static void UpdateProductOrderCount(int productId)
        {
            string updateOrderCountQuery = @"
        UPDATE PRODUCTS
        SET OrderCount = OrderCount + 1
        WHERE pID = @ProductID";

            using (SqlConnection con = new SqlConnection(con_string))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(updateOrderCountQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating product order count: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



    }

}

