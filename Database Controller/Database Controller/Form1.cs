using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Database_Controller
{
    public partial class Form1 : Form
    {
        //--- VARIABLES ---\\
        private readonly string connectionString = "Server=BOB;Database=EquipmentCentreDB;Trusted_Connection=True;Encrypt=False";
        //Layout Containers
        private TabControl tabControl;
        private TabPage tabSearchIssue;
        private TabPage tabReturn;
        private TabPage tabVisualization;
        //Search/Allocation components
        private TextBox txtSearchUser;
        private TextBox txtSearchEquipment;
        private DataGridView dgvUsers;
        private DataGridView dgvEquipment;
        private Button btnSearch;
        private Button btnIssue;
        private TextBox txtReservationID;
        //Processing returns components
        private DataGridView dgvActiveLoans;
        private Button btnRefreshLoans;
        private Button btnProcessReturn;
        //Analytics visualization components
        private Panel panelChart;
        private ComboBox cmbRoleFilter;
        private Label lblChartTitle;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomUI();
            LoadInitialData();
        }

        /// <summary>
        /// This function programmatically sets up the main UI & Delegates to other UI setup functions
        /// </summary>
        private void InitializeCustomUI()
        {
            //Screen settings
            this.Text = "University Equipment Centre Manager";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            //Initialize tabs / tab control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.Buttons,
                Padding = new Point(12, 6)
            };
            tabSearchIssue = new TabPage { Text = "Search & Issue Item" };
            tabReturn = new TabPage { Text = "Process Returns" };
            tabVisualization = new TabPage { Text = "Usage Visualization" };

            tabControl.TabPages.AddRange(new TabPage[] { tabSearchIssue, tabReturn, tabVisualization });
            this.Controls.Add(tabControl);

            //Set up other UI tabs
            SetupSearchIssueTab();
            SetupReturnTab();
            SetupVisualizationTab();
        }

        /// <summary>
        /// This function sets up the UI for the Issue Search tab
        /// </summary>
        private void SetupSearchIssueTab()
        {
            //Set up table styling
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            //Set up user search panel
            TableLayoutPanel pnlUserSearch = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(3, 3, 3, 10),
            };
            pnlUserSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlUserSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            Label lblUserTitle = new Label 
            { 
                Text = "Search Users Table", 
                Font = new Font("Segoe UI", 11F, FontStyle.Bold), 
                ForeColor = Color.DarkSlateBlue, 
                AutoSize = true,
                Anchor = AnchorStyles.None
            };

            //Sub-Layout Panel for buttons & Input
            FlowLayoutPanel rowUserControls = new FlowLayoutPanel 
            { 
                AutoSize = true, 
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.None
            };
            Label lblUser = new Label { Text = "Enter a Name", AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 5, 0) };
            txtSearchUser = new TextBox { Width = 150, Margin = new Padding(0, 0, 5, 0) };
            Button btnSearchUser = new Button { Text = "Search", Width = 100, Height = 28, BackColor = Color.White, Margin = new Padding(0, -2, 0, 0) };
            btnSearchUser.Click += BtnSearchUser_Click;

            //Add search controls to sub-layout panel
            rowUserControls.Controls.Add(lblUser);
            rowUserControls.Controls.Add(txtSearchUser);
            rowUserControls.Controls.Add(btnSearchUser);

            //Add title & search control panel to the user search panel
            pnlUserSearch.Controls.Add(lblUserTitle, 0, 0);
            pnlUserSearch.Controls.Add(rowUserControls, 0, 1);

            //Set up sub-layout panel for equipment search actions
            TableLayoutPanel pnlEquipSearch = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(3, 3, 3, 10)
            };
            pnlEquipSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlEquipSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            Label lblEquipTitle = new Label
            {
                Text = "Search Equipment Table",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                AutoSize = true,
                Anchor = AnchorStyles.None
            };
            FlowLayoutPanel rowEquipControls = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Anchor = AnchorStyles.None };
            Label lblEquip = new Label { Text = "Enter Equipment:", AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Anchor = AnchorStyles.Left, Margin = new Padding(0, 4, 5, 0) };
            txtSearchEquipment = new TextBox { Width = 150, Margin = new Padding(0, 0, 5, 0) };
            Button btnSearchEquip = new Button { Text = "Search", Width = 120, Height = 28, BackColor = Color.White };
            btnSearchEquip.Click += BtnSearchEquip_Click;

            //Add labels & controls to equipment controls sub-layout panel
            rowEquipControls.Controls.Add(lblEquip);
            rowEquipControls.Controls.Add(txtSearchEquipment);
            rowEquipControls.Controls.Add(btnSearchEquip);

            //Add title & controls to the equipment search panel
            pnlEquipSearch.Controls.Add(lblEquipTitle, 0, 0);
            pnlEquipSearch.Controls.Add(rowEquipControls, 0, 1);

            //Add search panels to the main layout panel
            layout.Controls.Add(pnlUserSearch, 0, 0);
            layout.Controls.Add(pnlEquipSearch, 1, 0);

            //Set up grid views for results
            dgvUsers = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvEquipment = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            //Add results to table
            layout.Controls.Add(dgvUsers, 0, 1);
            layout.Controls.Add(dgvEquipment, 1, 1);

            //Set up equipment issuing panel
            TableLayoutPanel pnlIssue = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(3, 10, 3, 3)
            };
            pnlIssue.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            pnlIssue.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            Label lblIssueTitle = new Label
            {
                Text = "Asset Allocation (Issue Item to Active Reservation)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                AutoSize = true,
                Anchor = AnchorStyles.None // Centers heading perfectly
            };

            //Create layout panel for issue controls
            FlowLayoutPanel rowIssueControls = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Anchor = AnchorStyles.None };
            Label lblRes = new Label { Text = "Enter Active Reservation ID:", AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Anchor = AnchorStyles.Left, Margin = new Padding(0, 4, 5, 0) };
            txtReservationID = new TextBox { Width = 80, Margin = new Padding(0, 0, 8, 0) };
            btnIssue = new Button { Text = "Issue Selected Item", Width = 180, Height = 30, BackColor = Color.LightGreen };
            btnIssue.Click += BtnIssue_Click;

            //Add labels and controls to the issues controls layout panel
            rowIssueControls.Controls.Add(lblRes);
            rowIssueControls.Controls.Add(txtReservationID);
            rowIssueControls.Controls.Add(btnIssue);

            //Add title and issue controls to the issue panel
            pnlIssue.Controls.Add(lblIssueTitle, 0, 0);
            pnlIssue.Controls.Add(rowIssueControls, 0, 1);

            //Add the issue panel to the main layout panel
            layout.Controls.Add(pnlIssue, 0, 2);
            layout.SetColumnSpan(pnlIssue, 2);

            //Add the main layout panel to the tab controls
            tabSearchIssue.Controls.Add(layout);
        }

        /// <summary>
        /// This function sets up the UI for the returns tab
        /// </summary>
        private void SetupReturnTab()
        {
            //Set up the main returns panel
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));

            //Set up a grid view to display active loans
            dgvActiveLoans = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            layout.Controls.Add(dgvActiveLoans, 0, 0);

            //Set up layout panel for return controls
            TableLayoutPanel pnlReturnOps = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(3, 10, 3, 3)
            };
            pnlReturnOps.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            pnlReturnOps.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            //Create the panel title
            Label lblReturnTitle = new Label
            {
                Text = "Inventory Check-In (Process Selected Equipment Return)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                AutoSize = true,
                Anchor = AnchorStyles.None
            };

            //Set up a layout panel for return controls
            FlowLayoutPanel rowReturnControls = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Anchor = AnchorStyles.None };

            //Create refresh loans button
            btnRefreshLoans = new Button { Text = "Refresh Active Loans", Width = 180, Height = 30, BackColor = Color.White };
            btnRefreshLoans.Click += (s, e) => LoadActiveLoans();

            //Create process return button
            btnProcessReturn = new Button { Text = "Process Return", Width = 180, Height = 30, BackColor = Color.LightCoral };
            btnProcessReturn.Click += BtnProcessReturn_Click;

            //Add buttons to the return controls panel
            rowReturnControls.Controls.Add(btnRefreshLoans);
            rowReturnControls.Controls.Add(new Label { Width = 10, AutoSize = false });
            rowReturnControls.Controls.Add(btnProcessReturn);

            //Add the title and controls to the returns panel
            pnlReturnOps.Controls.Add(lblReturnTitle, 0, 0);
            pnlReturnOps.Controls.Add(rowReturnControls, 0, 1);

            //Add the returns panel to the main layout and the main layout to the tab controls
            layout.Controls.Add(pnlReturnOps, 0, 1);
            tabReturn.Controls.Add(layout);
        }

        /// <summary>
        /// This function sets up the UI for the data visualization tab
        /// </summary>
        private void SetupVisualizationTab()
        {
            //Create data visualization panel
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //Set up the filter panel
            FlowLayoutPanel pnlFilter = new FlowLayoutPanel { Dock = DockStyle.Fill };
            pnlFilter.Controls.Add(new Label { Text = "Filter Trends by Role:", AutoSize = true });
            cmbRoleFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRoleFilter.Items.AddRange(new string[] { "All Roles", "Undergraduate", "Graduate", "Faculty" });
            cmbRoleFilter.SelectedIndex = 0;
            cmbRoleFilter.SelectedIndexChanged += (s, e) => panelChart.Invalidate();
            pnlFilter.Controls.Add(cmbRoleFilter);

            //Set up chart title & add it to filter panel
            lblChartTitle = new Label { Text = "Total Items Borrowed by Type", Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true };
            pnlFilter.Controls.Add(lblChartTitle);

            //Set up the panel chart
            panelChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            panelChart.Paint += PanelChart_Paint;

            //Add the filter panel and panel chart to data visualization panel & visualization panel to main tab layout
            layout.Controls.Add(pnlFilter, 0, 0);
            layout.Controls.Add(panelChart, 0, 1);
            tabVisualization.Controls.Add(layout);
        }

        /// <summary>
        /// This function refreshes the layout grids & loads active loans
        /// </summary>
        private void LoadInitialData()
        {
            BtnSearchUser_Click(this, EventArgs.Empty);
            BtnSearchEquip_Click(this, EventArgs.Empty);
            LoadActiveLoans();
        }

        /// <summary>
        /// This is the user search button's click action
        /// Sends a query to the database based on the input in the user search box
        /// Sets the user data grid view's data source to the query results
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSearchUser_Click(object sender, EventArgs e)
        {
            try
            {   //Query the database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string userQuery = "SELECT UserID, UserName, Role FROM Users WHERE UserName LIKE @userSearch";
                    using (SqlCommand cmd = new SqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userSearch", "%" + txtSearchUser.Text.Trim() + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtUsers = new DataTable();
                        da.Fill(dtUsers);
                        dgvUsers.DataSource = dtUsers;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error locating users: {ex.Message}", "Database Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// This is the search equipment button's click function
        /// Sends the database a query based on the input in the equipment search box
        /// Sets the query results as the equipment data grid view's data source
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSearchEquip_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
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
                        cmd.Parameters.AddWithValue("@equipSearch", "%" + txtSearchEquipment.Text.Trim() + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtEquip = new DataTable();
                        da.Fill(dtEquip);
                        dgvEquipment.DataSource = dtEquip;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error locating equipment assets: {ex.Message}", "Database Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// This function sends an SQL query to grab all loans with no return date
        /// Loads the query result into a Data Adapter and sets that as the data source for the Active Loans data grid
        /// </summary>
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
            catch (Exception ex)    //Error handling
            {
                MessageBox.Show($"Error listing active loans: {ex.Message}", "DATABASE ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// This function is the Issue button's event function
        /// Ensures equipment availability and checks equipment out if available
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnIssue_Click(object sender, EventArgs e)
        {
            //Ensure all required information exists
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("Please select an item from the equipment pool grid.", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReservationID.Text) || !int.TryParse(txtReservationID.Text, out int resID))
            {
                MessageBox.Show("Please specify a valid numeric Reservation ID record.", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string assetTag = dgvEquipment.CurrentRow.Cells["ItemAssetTag"].Value.ToString();   //Grab the selected asset's tag

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();    //Connect to SQL server

                //Force serializable isolation levels
                using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        //Verify state availability
                        string checkQuery = @"
                            SELECT COUNT(1) FROM Loans WHERE ItemAssetTag = @AssetTag AND ReturnDate IS NULL;
                            SELECT COUNT(1) FROM Maintenance WHERE ItemAssetTag = @AssetTag AND MaintEnd IS NULL;";

                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, trans))
                        {
                            checkCmd.Parameters.AddWithValue("@AssetTag", assetTag);
                            using (SqlDataReader reader = checkCmd.ExecuteReader())
                            {
                                if (reader.Read() && reader.GetInt32(0) > 0)
                                    throw new Exception("ERROR: This item was allocated by another clerk.");

                                reader.NextResult();
                                if (reader.Read() && reader.GetInt32(0) > 0)
                                    throw new Exception("This physical equipment tag is currently flagged for maintenance.");
                            }
                        }

                        //Determine student/faculty loan policies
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

                        //Write transaction allocation entry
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
                        MessageBox.Show($"Asset {assetTag} successfully checked out!", "Transaction Clear", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        BtnSearchUser_Click(this, EventArgs.Empty);
                        BtnSearchEquip_Click(this, EventArgs.Empty);
                    }
                    catch (Exception ex)    //Error handling
                    {
                        trans.Rollback();
                        MessageBox.Show($"Allocation Terminated: {ex.Message}", "CONCURRENCY ROLLBACK", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// This function is the Process Return button's click event
        /// Ensures a loan is selected and attempts to update the return date & status
        /// Displays a message box with error if one occurs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnProcessReturn_Click(object sender, EventArgs e)
        {
            //Ensure required data exists
            if (dgvActiveLoans.CurrentRow == null)
            {
                MessageBox.Show("Please select an active checkout line item to process returns.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Grab loanID and asset tag
            int loanID = Convert.ToInt32(dgvActiveLoans.CurrentRow.Cells["LoanID"].Value);
            string assetTag = dgvActiveLoans.CurrentRow.Cells["ItemAssetTag"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //Attempt to update loan entry's return date to current date & status to 'Returned'
                try
                {
                    conn.Open();
                    string returnQuery = "UPDATE Loans SET ReturnDate = CAST(GETDATE() AS DATE), LoanStatus = 'Returned' WHERE LoanID = @LoanID";

                    using (SqlCommand cmd = new SqlCommand(returnQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Asset {assetTag} successfully processed back into inventory pools.", "Return Finalized", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    BtnSearchUser_Click(this, EventArgs.Empty);
                    BtnSearchEquip_Click(this, EventArgs.Empty);
                    LoadActiveLoans();
                }
                catch (Exception ex)    //Error handling
                {
                    MessageBox.Show($"Database update failure during return: {ex.Message}", "EXECUTION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// This function is the Panel Chart's event function.
        /// Draws a chart based on total items borrowed by type
        /// The chart can be filtered by role (Graduate, Undergraduate, Faucilty)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PanelChart_Paint(object sender, PaintEventArgs e)
        {
            //---VARIABLES---\\
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            string selectedRole = "All Roles";
            if (cmbRoleFilter.SelectedItem != null)
            {
                selectedRole = cmbRoleFilter.SelectedItem.ToString();
            }

            int xStart = 160;
            int yStart = 40;
            int barHeight = 28;
            int gap = 22;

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

                    //Query the databse
                    using (SqlCommand cmd = new SqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Role", selectedRole);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int index = 0;
                            Font font = new Font("Segoe UI", 9.5F);
                            Brush textBrush = Brushes.Black;
                            Brush barBrush = Brushes.DodgerBlue;

                            //Draw the chart
                            while (reader.Read())
                            {
                                string typeName = "Unknown";
                                if (reader["EquipmentTypeName"] != DBNull.Value && reader["EquipmentTypeName"] != null){
                                    typeName = reader["EquipmentTypeName"].ToString();
                                }
                                int count = Convert.ToInt32(reader["TotalBorrowed"]);

                                int yPos = yStart + (index * (barHeight + gap));
                                int barWidth = count * 35;

                                //Draw Labels
                                g.DrawString(typeName, font, textBrush, 15, yPos + 4);

                                //Draw Bars
                                g.FillRectangle(barBrush, xStart, yPos, Math.Max(barWidth, 6), barHeight);
                                g.DrawRectangle(Pens.SlateGray, xStart, yPos, Math.Max(barWidth, 6), barHeight);

                                //Draw Counter Metrics
                                g.DrawString(count.ToString(), font, textBrush, xStart + barWidth + 12, yPos + 4);

                                index++;
                            }

                            if (index == 0)
                            {
                                g.DrawString("No allocation records match your role query definitions.", font, Brushes.DarkGray, xStart, yStart);
                            }
                        }
                    }
                }
                catch (Exception ex)    //Error handling
                {
                    g.DrawString($"Drawing Context Execution Failure: {ex.Message}", new Font("Arial", 9), Brushes.Crimson, 20, 20);
                }
            }
        }
    }
}
