using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECTDBMS
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            LoadTopOrderedItems();
            LoadLeastOrderedItems();

            // Customize appearance
            topOrderedGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            topOrderedGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            topOrderedGridView.DefaultCellStyle.BackColor = Color.LightGray;

            leastOrderedGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            leastOrderedGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            leastOrderedGridView.DefaultCellStyle.BackColor = Color.LightYellow;
        }



        private void LoadTopOrderedItems()
        {
            DataTable topItems = Mainclass.GetTopOrderedItems();
            topOrderedGridView.DataSource = topItems;

            // Customize column headers after data binding
            if (topOrderedGridView.Columns.Contains("pName"))
            {
                topOrderedGridView.Columns["pName"].HeaderText = "Item Name";
            }
            if (topOrderedGridView.Columns.Contains("OrderCount"))
            {
                topOrderedGridView.Columns["OrderCount"].HeaderText = "Order Count";
            }
        }

        private void LoadLeastOrderedItems()
        {
            DataTable leastItems = Mainclass.GetLeastOrderedItems();
            leastOrderedGridView.DataSource = leastItems;

            // Customize column headers after data binding
            if (leastOrderedGridView.Columns.Contains("pName"))
            {
                leastOrderedGridView.Columns["pName"].HeaderText = "Item Name";
            }
            if (leastOrderedGridView.Columns.Contains("OrderCount"))
            {
                leastOrderedGridView.Columns["OrderCount"].HeaderText = "Order Count";
            }
        }

        // Call this method after placing an order
        private void PlaceOrderAndUpdateData(int productId, int quantity, int mainID, decimal price)
        {
            bool orderPlaced = Mainclass.PlaceOrder(productId, quantity, mainID, price);

            if (orderPlaced)
            {
                // Refresh the top and least ordered items
                LoadTopOrderedItems();
                LoadLeastOrderedItems();
            }
            else
            {
                MessageBox.Show("Order could not be placed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void exitbtn_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}