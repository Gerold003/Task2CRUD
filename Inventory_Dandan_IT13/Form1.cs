using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Inventory_Dandan_IT13
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DB_Inventory_Dandan_IT13;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            TestDatabaseConnection();
            SetupDataGridViewColumns();
            AttachEventHandlers();
            CreateSampleLogo();
            LoadTransactions();
            ApplyModernStyling();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using (SqlConnection testConn = new SqlConnection(connectionString))
                {
                    testConn.Open();
                    MessageBox.Show("Database connected successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridViewColumns()
        {
            // Configure DataGridView columns
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.MultiSelect = false;
            dgvTransactions.ReadOnly = true;

            // Clear existing columns
            dgvTransactions.Columns.Clear();

            // Add columns with proper configuration
            var columns = new[]
            {
                new { Name = "TransactionID", Header = "ID", Width = 50 },
                new { Name = "ProductName", Header = "Product Name", Width = 120 },
                new { Name = "ProductCode", Header = "Product Code", Width = 100 },
                new { Name = "Description", Header = "Description", Width = 150 },
                new { Name = "Quantity", Header = "Quantity", Width = 70 },
                new { Name = "UnitPrice", Header = "Unit Price", Width = 80 },
                new { Name = "TransactionType", Header = "Type", Width = 60 },
                new { Name = "TransactionDate", Header = "Date", Width = 120 },
                new { Name = "Supplier", Header = "Supplier", Width = 100 },
                new { Name = "Category", Header = "Category", Width = 90 }
            };

            foreach (var col in columns)
            {
                dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = col.Name,
                    HeaderText = col.Header,
                    DataPropertyName = col.Name,
                    Width = col.Width
                });
            }

            // Format columns
            dgvTransactions.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            dgvTransactions.Columns["TransactionDate"].DefaultCellStyle.Format = "MM/dd/yyyy HH:mm";
            dgvTransactions.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTransactions.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void AttachEventHandlers()
        {
            // Attach event handlers to buttons
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            dgvTransactions.SelectionChanged += dgvTransactions_SelectionChanged;
        }

        private void ApplyModernStyling()
        {
            // Style the DataGridView
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.BorderStyle = BorderStyle.None;
            dgvTransactions.EnableHeadersVisualStyles = false;
            dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvTransactions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvTransactions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 237, 250);
            dgvTransactions.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvTransactions.RowTemplate.Height = 30;
        }

        private void CreateSampleLogo()
        {
            // Create a simple logo
            Bitmap bmp = new Bitmap(50, 50);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Draw inventory icon
                using (Brush brush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brush, 10, 15, 30, 20);
                    g.FillRectangle(brush, 15, 10, 20, 25);
                }

                using (Pen pen = new Pen(Color.White, 2))
                {
                    g.DrawRectangle(pen, 10, 15, 30, 20);
                }
            }
            picLogo.Image = bmp;
        }

        private void LoadTransactions()
        {
            try
            {
                string query = @"SELECT TransactionID, ProductName, ProductCode, Description, 
                        Quantity, UnitPrice, TransactionType, TransactionDate, 
                        Supplier, Category 
                        FROM InventoryTransactions 
                        ORDER BY TransactionDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTransactions.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                string query = @"INSERT INTO InventoryTransactions 
                        (ProductName, ProductCode, Description, Quantity, UnitPrice, 
                         TransactionType, TransactionDate, Supplier, Category)
                        VALUES (@ProductName, @ProductCode, @Description, @Quantity, 
                            @UnitPrice, @TransactionType, @TransactionDate, 
                            @Supplier, @Category)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ProductCode", txtProductCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@UnitPrice", decimal.Parse(txtUnitPrice.Text));
                    cmd.Parameters.AddWithValue("@TransactionType", cmbTransactionType.SelectedItem.ToString().Split('-')[0].Trim());
                    cmd.Parameters.AddWithValue("@TransactionDate", dtpTransactionDate.Value);
                    cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem?.ToString() ?? "Other");

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Transaction added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTransactions();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding transaction: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                int transactionID = (int)dgvTransactions.SelectedRows[0].Cells["TransactionID"].Value;

                string query = @"UPDATE InventoryTransactions 
                        SET ProductName = @ProductName, ProductCode = @ProductCode,
                          Description = @Description, Quantity = @Quantity,
                          UnitPrice = @UnitPrice, TransactionType = @TransactionType,
                          TransactionDate = @TransactionDate, Supplier = @Supplier,
                          Category = @Category
                        WHERE TransactionID = @TransactionID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ProductCode", txtProductCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@UnitPrice", decimal.Parse(txtUnitPrice.Text));
                    cmd.Parameters.AddWithValue("@TransactionType", cmbTransactionType.SelectedItem.ToString().Split('-')[0].Trim());
                    cmd.Parameters.AddWithValue("@TransactionDate", dtpTransactionDate.Value);
                    cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem?.ToString() ?? "Other");

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Transaction updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTransactions();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating transaction: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this transaction?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int transactionID = (int)dgvTransactions.SelectedRows[0].Cells["TransactionID"].Value;

                    string query = "DELETE FROM InventoryTransactions WHERE TransactionID = @TransactionID";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaction deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadTransactions();
                            ClearFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting transaction: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                string query = @"SELECT TransactionID, ProductName, ProductCode, Description, 
                            Quantity, UnitPrice, TransactionType, TransactionDate, 
                            Supplier, Category 
                            FROM InventoryTransactions 
                            WHERE ProductName LIKE @SearchTerm 
                              OR ProductCode LIKE @SearchTerm 
                              OR Description LIKE @SearchTerm
                            ORDER BY TransactionDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTransactions.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No transactions found matching your search criteria.",
                            "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching transactions: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvTransactions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count > 0 && dgvTransactions.SelectedRows[0].Index >= 0)
            {
                DataGridViewRow row = dgvTransactions.SelectedRows[0];
                if (row.Cells["ProductName"].Value != null)
                {
                    txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                    txtProductCode.Text = row.Cells["ProductCode"].Value.ToString();
                    txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                    txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();

                    string transactionType = row.Cells["TransactionType"].Value.ToString();
                    cmbTransactionType.SelectedItem = transactionType == "IN" ? "IN - Stock In" : "OUT - Stock Out";

                    dtpTransactionDate.Value = Convert.ToDateTime(row.Cells["TransactionDate"].Value);
                    txtSupplier.Text = row.Cells["Supplier"].Value?.ToString() ?? "";
                    cmbCategory.SelectedItem = row.Cells["Category"].Value?.ToString() ?? "Other";
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter Product Name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Please enter Product Code.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductCode.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid Quantity (positive number).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            if (!decimal.TryParse(txtUnitPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid Unit Price (non-negative number).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return false;
            }

            if (cmbTransactionType.SelectedItem == null)
            {
                MessageBox.Show("Please select Transaction Type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTransactionType.Focus();
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtProductName.Clear();
            txtProductCode.Clear();
            txtDescription.Clear();
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            cmbTransactionType.SelectedIndex = -1;
            dtpTransactionDate.Value = DateTime.Now;
            txtSupplier.Clear();
            cmbCategory.SelectedIndex = -1;
            txtSearch.Clear();
            dgvTransactions.ClearSelection();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblSystemTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblFormHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblSearch_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}