using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Database_Controller
{
    public partial class Form1 : Form
    {
        // CHANGE THIS CONNECTION STRING TO MATCH YOUR SQL SERVER INSTANCE
        private readonly string connectionString = "Server=localhost;Database=EquipmentCentreDB;Trusted_Connection=True;Encrypt=False;";

        // UI Controls Layout
        private TabControl tabControl;
        private TabPage tabSearchIssue;
        private TabPage tabReturn;
        private TabPage tabVisualization;

        // Search & Issue Controls
        private TextBox txtSearchUser;
        private TextBox txtSearchEquipment;
        private DataGridView dgvUsers;
        private DataGridView dgvEquipment;
        private Button btnSearch;
        private Button btnIssue;
        private TextBox txtReservationID;

        // Return Controls
        private DataGridView dgvActiveLoans;
        private Button btnRefreshLoans;
        private Button btnProcessReturn;

        // Visualization Controls
        private Panel panelChart;
        private ComboBox cmbRoleFilter;
        private Label lblChartTitle;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeCustomUI();
            LoadInitialData();
        }

        private void InitializeCustomUI()
        {
            this.Text = "University Equipment Centre Manager";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };
            tabSearchIssue = new TabPage { Text = "Search & Issue Item" };
            tabReturn = new TabPage { Text = "Process Returns" };
            tabVisualization = new TabPage { Text = "Usage Visualization" };

            tabControl.TabPages.AddRange(new TabPage[] { tabSearchIssue, tabReturn, tabVisualization });
            this.Controls.Add(tabControl);

            SetupSearchIssueTab();
            SetupReturnTab();
            SetupVisualizationTab();
        }

        private void SetupSearchIssueTab()
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Search Header Panels
            FlowLayoutPanel pnlUserSearch = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlUserSearch.Controls.Add(new Label { Text = "Search User:", AutoSize = true, Anchor = AnchorStyles.Left });
            txtSearchUser = new TextBox { Width = 150 };
            pnlUserSearch.Controls.Add(txtSearchUser);

            FlowLayoutPanel pnlEquipSearch = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlEquipSearch.Controls.Add(new Label { Text = "Search Equip:", AutoSize = true, Anchor = AnchorStyles.Left });
            txtSearchEquipment = new TextBox { Width = 150 };
            pnlEquipSearch.Controls.Add(txtSearchEquipment);
            btnSearch = new Button { Text = "Search All", Width = 100 };
            btnSearch.Click += BtnSearch_Click;
            pnlEquipSearch.Controls.Add(btnSearch);

            layout.Controls.Add(pnlUserSearch, 0, 0);
            layout.Controls.Add(pnlEquipSearch, 1, 0);

            // Data Grids
            dgvUsers = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false };
            dgvEquipment = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false };

            layout.Controls.Add(dgvUsers, 0, 1);
            layout.Controls.Add(dgvEquipment, 1, 1);

            // Issue Control Panel
            FlowLayoutPanel pnlIssue = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            pnlIssue.Controls.Add(new Label { Text = "Reservation ID (Required for Issue):", AutoSize = true });
            txtReservationID = new TextBox { Width = 80 };
            pnlIssue.Controls.Add(txtReservationID);
            btnIssue = new Button { Text = "Issue Selected Item", Width = 150, BackColor = Color.LightGreen };
            btnIssue.Click += BtnIssue_Click;
            pnlIssue.Controls.Add(btnIssue);

            layout.Controls.Add(pnlIssue, 0, 2);
            layout.SetColumnSpan(pnlIssue, 2);

            tabSearchIssue.Controls.Add(layout);
        }

        private void SetupReturnTab()
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            dgvActiveLoans = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false };
            layout.Controls.Add(dgvActiveLoans, 0, 0);

            FlowLayoutPanel pnlReturnOps = new FlowLayoutPanel { Dock = DockStyle.Fill };
            btnRefreshLoans = new Button { Text = "Refresh Loans List", Width = 150 };
            btnRefreshLoans.Click += (s, e) => LoadActiveLoans();
            pnlReturnOps.Controls.Add(btnRefreshLoans);

            btnProcessReturn = new Button { Text = "Process Selected Return", Width = 180, BackColor = Color.LightCoral };
            btnProcessReturn.Click += BtnProcessReturn_Click;
            pnlReturnOps.Controls.Add(btnProcessReturn);

            layout.Controls.Add(pnlReturnOps, 0, 1);
            tabReturn.Controls.Add(layout);
        }

        private void SetupVisualizationTab()
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel pnlFilter = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlFilter.Controls.Add(new Label { Text = "Filter Trends by User Role:", AutoSize = true });
            cmbRoleFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRoleFilter.Items.AddRange(new string[] { "All Roles", "Undergraduate", "Graduate", "Faculty" });
            cmbRoleFilter.SelectedIndex = 0;
            cmbRoleFilter.SelectedIndexChanged += (s, e) => panelChart.Invalidate();
            pnlFilter.Controls.Add(cmbRoleFilter);

            lblChartTitle = new Label { Text = "Total Items Borrowed by Equipment Type", Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true };
            pnlFilter.Controls.Add(lblChartTitle);

            panelChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            panelChart.Paint += PanelChart_Paint;

            layout.Controls.Add(pnlFilter, 0, 0);
            layout.Controls.Add(panelChart, 0, 1);
            tabVisualization.Controls.Add(layout);
        }

        private void LoadInitialData()
        {
            RefreshGrids("", "");
            LoadActiveLoans();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            RefreshGrids(txtSearchUser.Text.Trim(), txtSearchEquipment.Text.Trim());
        }

        private void RefreshGrids(string userSearch, string equipSearch)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Parameterized User Query
                    string userQuery = "SELECT UserID, UserName, Role FROM Users WHERE UserName LIKE @userSearch";
                    using (SqlCommand cmd = new SqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userSearch", "%" + userSearch + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtUsers = new DataTable();
                        da.Fill(dtUsers);
                        dgvUsers.DataSource = dtUsers;
                    }

                    // 2. Parameterized Equipment Availability Query
                    string equipQuery = @"
                        SELECT i.ItemAssetTag, t.EquipmentTypeName,
                               CASE 
                                   WHEN EXISTS (SELECT 1 FROM Loans l WHERE l.ItemAssetTag = i.ItemAssetTag AND l.LoanStatus IN ('OnLoan', 'Overdue')) THEN 'On Loan'
                                   WHEN EXISTS (SELECT 1 FROM Maintenance m WHERE m.ItemAssetTag = i.ItemAssetTag AND m.MaintEnd IS NULL) THEN 'In Maintenance'
                                   ELSE 'Available'
                               END AS AvailabilityStatus
                        FROM EquipmentItems i
                        JOIN EquipmentTypes t ON i.EquipmentTypeID = t.EquipmentTypeID
                        WHERE t.EquipmentTypeName LIKE @equipSearch OR i.ItemAssetTag LIKE @equipSearch";

                    using (SqlCommand cmd = new SqlCommand(equipQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@equipSearch", "%" + equipSearch + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtEquip = new DataTable();
                        da.Fill(dtEquip);
                        dgvEquipment.DataSource = dtEquip;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActiveLoans()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT LoanID, ReservationID, ItemAssetTag, CheckoutDate, DueDate, LoanStatus FROM Loans WHERE ReturnDate IS NULL";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dtLoans = new DataTable();
                    da.Fill(dtLoans);
                    dgvActiveLoans.DataSource = dtLoans;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading active loans: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIssue_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("Please select an item from the equipment grid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReservationID.Text) || !int.TryParse(txtReservationID.Text, out int resID))
            {
                MessageBox.Show("Please enter a valid numeric Reservation ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string assetTag = dgvEquipment.CurrentRow.Cells["ItemAssetTag"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Explicit transaction to isolate race conditions where two operators select the same available asset
                using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Double check status using serializable read locking
                        string checkQuery = @"
                            SELECT COUNT(1) FROM Loans WHERE ItemAssetTag = @AssetTag AND ReturnDate IS NULL;
                            SELECT COUNT(1) FROM Maintenance WHERE ItemAssetTag = @AssetTag AND MaintEnd IS NULL;";

                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, trans))
                        {
                            checkCmd.Parameters.AddWithValue("@AssetTag", assetTag);
                            using (SqlDataReader reader = checkCmd.ExecuteReader())
                            {
                                if (reader.Read() && reader.GetInt32(0) > 0)
                                    throw new Exception("Race condition caught: Item was checked out by another staff member.");

                                reader.NextResult();
                                if (reader.Read() && reader.GetInt32(0) > 0)
                                    throw new Exception("Item is currently placed inside an active maintenance window.");
                            }
                        }

                        // Determine due days dynamically relative to system configurations
                        int loanDays = 7;
                        string policyQuery = @"
                            SELECT TOP 1 lp.MaxLoanDays 
                            FROM LoanPolicies lp
                            JOIN EquipmentItems i ON i.EquipmentTypeID = lp.EquipmentTypeID
                            JOIN Reservations r ON r.ReservationID = @ResID
                            JOIN Users u ON u.UserID = r.UserID
                            WHERE i.ItemAssetTag = @AssetTag AND lp.UserRole = u.Role";

                        using (SqlCommand policyCmd = new SqlCommand(policyQuery, conn, trans))
                        {
                            policyCmd.Parameters.AddWithValue("@AssetTag", assetTag);
                            policyCmd.Parameters.AddWithValue("@ResID", resID);
                            object result = policyCmd.ExecuteScalar();
                            if (result != null) loanDays = Convert.ToInt32(result);
                        }

                        // Insert actual loan record
                        string insertLoan = @"
                            INSERT INTO Loans (ReservationID, ItemAssetTag, CheckoutDate, DueDate, ReturnDate, LoanStatus)
                            VALUES (@ResID, @AssetTag, CAST(GETDATE() AS DATE), DATEADD(day, @LoanDays, CAST(GETDATE() AS DATE)), NULL, 'OnLoan')";

                        using (SqlCommand insertCmd = new SqlCommand(insertLoan, conn, trans))
                        {
                            insertCmd.Parameters.AddWithValue("@ResID", resID);
                            insertCmd.Parameters.AddWithValue("@AssetTag", assetTag);
                            insertCmd.Parameters.AddWithValue("@LoanDays", loanDays);
                            insertCmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show($"Item {assetTag} successfully issued!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshGrids("", "");
                        LoadActiveLoans();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show($"Transaction Failed: {ex.Message}", "Error Processing Loan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnProcessReturn_Click(object sender, EventArgs e)
        {
            if (dgvActiveLoans.CurrentRow == null)
            {
                MessageBox.Show("Please select an active loan entry to process a return.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int loanID = Convert.ToInt32(dgvActiveLoans.CurrentRow.Cells["LoanID"].Value);
            string assetTag = dgvActiveLoans.CurrentRow.Cells["ItemAssetTag"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string returnQuery = @"
                        UPDATE Loans 
                        SET ReturnDate = CAST(GETDATE() AS DATE), LoanStatus = 'Returned' 
                        WHERE LoanID = @LoanID";

                    using (SqlCommand cmd = new SqlCommand(returnQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Item {assetTag} has been successfully checked back in.", "Return Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadActiveLoans();
                    RefreshGrids("", "");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing return transaction: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PanelChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            string selectedRole = cmbRoleFilter.SelectedItem?.ToString() ?? "All Roles";

            // Chart Layout Parameters
            int xStart = 150;
            int yStart = 50;
            int barHeight = 30;
            int gap = 20;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string chartQuery = @"
                        SELECT et.EquipmentTypeName, COUNT(l.LoanID) AS TotalBorrowed
                        FROM EquipmentTypes et
                        LEFT JOIN EquipmentItems ei ON et.EquipmentTypeID = ei.EquipmentTypeID
                        LEFT JOIN Loans l ON ei.ItemAssetTag = l.ItemAssetTag
                        LEFT JOIN Reservations r ON l.ReservationID = r.ReservationID
                        LEFT JOIN Users u ON r.UserID = u.UserID
                        WHERE (@Role = 'All Roles' OR u.Role = @Role)
                        GROUP BY et.EquipmentTypeName";

                    using (SqlCommand cmd = new SqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Role", selectedRole);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int index = 0;
                            Font font = new Font("Arial", 10);
                            Brush textBrush = Brushes.Black;
                            Brush barBrush = Brushes.SteelBlue;

                            while (reader.Read())
                            {
                                string typeName = reader["EquipmentTypeName"].ToString();
                                int count = Convert.ToInt32(reader["TotalBorrowed"]);

                                int yPos = yStart + (index * (barHeight + gap));
                                int barWidth = count * 40; // Scale dynamic width metrics 

                                // Draw Text Label
                                g.DrawString(typeName, font, textBrush, 20, yPos + 5);

                                // Paint Bar Value Visualization
                                g.FillRectangle(barBrush, xStart, yPos, Math.Max(barWidth, 5), barHeight);
                                g.DrawRectangle(Pens.DarkSlateGray, xStart, yPos, Math.Max(barWidth, 5), barHeight);

                                // Paint Numerical Counter Anchor
                                g.DrawString(count.ToString(), font, textBrush, xStart + barWidth + 10, yPos + 5);

                                index++;
                            }

                            if (index == 0)
                            {
                                g.DrawString("No borrowing data matched selected parameter settings.", font, Brushes.Gray, xStart, yStart);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    g.DrawString($"Failed rendering visual elements: {ex.Message}", new Font("Arial", 9), Brushes.Red, 20, 20);
                }
            }
        }
    }
}
