namespace BTL_LTTQ
{
    partial class FormDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboard));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelLogout = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAccount = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnImEX = new System.Windows.Forms.Button();
            this.btnBill = new System.Windows.Forms.Button();
            this.btnService = new System.Windows.Forms.Button();
            this.btnRoomType = new System.Windows.Forms.Button();
            this.btnReservation = new System.Windows.Forms.Button();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.tableDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tableTopStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalRooms = new System.Windows.Forms.Panel();
            this.lbTotalRoomsValue = new System.Windows.Forms.Label();
            this.lbTotalRooms = new System.Windows.Forms.Label();
            this.pnlUsingRooms = new System.Windows.Forms.Panel();
            this.lbUsingRoomsValue = new System.Windows.Forms.Label();
            this.lbUsingRoom = new System.Windows.Forms.Label();
            this.pnlStaff = new System.Windows.Forms.Panel();
            this.lbStaffValue = new System.Windows.Forms.Label();
            this.lbStaff = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.lbRevenueValue = new System.Windows.Forms.Label();
            this.lbRevenue = new System.Windows.Forms.Label();
            this.tableCharts = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChartRevenue = new System.Windows.Forms.Panel();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlChartRoomStatus = new System.Windows.Forms.Panel();
            this.chartRoomStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tableBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChartTopRooms = new System.Windows.Forms.Panel();
            this.chartTopRooms = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlChartTopService = new System.Windows.Forms.Panel();
            this.chartTopServices = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.timerMenu = new System.Windows.Forms.Timer(this.components);
            this.panelMenu.SuspendLayout();
            this.panelLogout.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.tableDashboard.SuspendLayout();
            this.tableTopStats.SuspendLayout();
            this.pnlTotalRooms.SuspendLayout();
            this.pnlUsingRooms.SuspendLayout();
            this.pnlStaff.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.tableCharts.SuspendLayout();
            this.pnlChartRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.pnlChartRoomStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRoomStatus)).BeginInit();
            this.tableBottom.SuspendLayout();
            this.pnlChartTopRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopRooms)).BeginInit();
            this.pnlChartTopService.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopServices)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelMenu.Controls.Add(this.panelLogout);
            this.panelMenu.Controls.Add(this.btnAccount);
            this.panelMenu.Controls.Add(this.btnMenu);
            this.panelMenu.Controls.Add(this.btnImEX);
            this.panelMenu.Controls.Add(this.btnBill);
            this.panelMenu.Controls.Add(this.btnService);
            this.panelMenu.Controls.Add(this.btnRoomType);
            this.panelMenu.Controls.Add(this.btnReservation);
            this.panelMenu.Controls.Add(this.btnRooms);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 553);
            this.panelMenu.TabIndex = 0;
            // 
            // panelLogout
            // 
            this.panelLogout.Controls.Add(this.btnLogout);
            this.panelLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLogout.Location = new System.Drawing.Point(0, 486);
            this.panelLogout.Name = "panelLogout";
            this.panelLogout.Size = new System.Drawing.Size(200, 67);
            this.panelLogout.TabIndex = 10;
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new System.Drawing.Point(17, 13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(167, 40);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Image = ((System.Drawing.Image)(resources.GetObject("btnAccount.Image")));
            this.btnAccount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccount.Location = new System.Drawing.Point(13, 440);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(167, 40);
            this.btnAccount.TabIndex = 8;
            this.btnAccount.Text = "Account";
            this.btnAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAccount.UseVisualStyleBackColor = true;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Image = ((System.Drawing.Image)(resources.GetObject("btnMenu.Image")));
            this.btnMenu.Location = new System.Drawing.Point(142, 0);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(58, 48);
            this.btnMenu.TabIndex = 7;
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnImEX
            // 
            this.btnImEX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImEX.FlatAppearance.BorderSize = 0;
            this.btnImEX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImEX.Image = ((System.Drawing.Image)(resources.GetObject("btnImEX.Image")));
            this.btnImEX.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImEX.Location = new System.Drawing.Point(17, 384);
            this.btnImEX.Name = "btnImEX";
            this.btnImEX.Size = new System.Drawing.Size(167, 40);
            this.btnImEX.TabIndex = 6;
            this.btnImEX.Text = "Import/Export";
            this.btnImEX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImEX.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnImEX.UseVisualStyleBackColor = true;
            this.btnImEX.Click += new System.EventHandler(this.btnImEX_Click);
            // 
            // btnBill
            // 
            this.btnBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBill.FlatAppearance.BorderSize = 0;
            this.btnBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBill.Image = ((System.Drawing.Image)(resources.GetObject("btnBill.Image")));
            this.btnBill.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBill.Location = new System.Drawing.Point(14, 328);
            this.btnBill.Name = "btnBill";
            this.btnBill.Size = new System.Drawing.Size(167, 40);
            this.btnBill.TabIndex = 5;
            this.btnBill.Text = "Bill";
            this.btnBill.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBill.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBill.UseVisualStyleBackColor = true;
            this.btnBill.Click += new System.EventHandler(this.btnBill_Click);
            // 
            // btnService
            // 
            this.btnService.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnService.FlatAppearance.BorderSize = 0;
            this.btnService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnService.Image = ((System.Drawing.Image)(resources.GetObject("btnService.Image")));
            this.btnService.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnService.Location = new System.Drawing.Point(14, 216);
            this.btnService.Name = "btnService";
            this.btnService.Size = new System.Drawing.Size(167, 40);
            this.btnService.TabIndex = 4;
            this.btnService.Text = "Service";
            this.btnService.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnService.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnService.UseVisualStyleBackColor = true;
            this.btnService.Click += new System.EventHandler(this.btnService_Click);
            // 
            // btnRoomType
            // 
            this.btnRoomType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoomType.FlatAppearance.BorderSize = 0;
            this.btnRoomType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomType.Image = ((System.Drawing.Image)(resources.GetObject("btnRoomType.Image")));
            this.btnRoomType.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRoomType.Location = new System.Drawing.Point(14, 272);
            this.btnRoomType.Name = "btnRoomType";
            this.btnRoomType.Size = new System.Drawing.Size(167, 40);
            this.btnRoomType.TabIndex = 3;
            this.btnRoomType.Text = "RoomType";
            this.btnRoomType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRoomType.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRoomType.UseVisualStyleBackColor = true;
            this.btnRoomType.Click += new System.EventHandler(this.btnRoomType_Click);
            // 
            // btnReservation
            // 
            this.btnReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReservation.FlatAppearance.BorderSize = 0;
            this.btnReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservation.Image = ((System.Drawing.Image)(resources.GetObject("btnReservation.Image")));
            this.btnReservation.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReservation.Location = new System.Drawing.Point(14, 160);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.Size = new System.Drawing.Size(167, 40);
            this.btnReservation.TabIndex = 2;
            this.btnReservation.Text = "Reservation";
            this.btnReservation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReservation.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReservation.UseVisualStyleBackColor = true;
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            // 
            // btnRooms
            // 
            this.btnRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRooms.FlatAppearance.BorderSize = 0;
            this.btnRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRooms.Image = ((System.Drawing.Image)(resources.GetObject("btnRooms.Image")));
            this.btnRooms.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRooms.Location = new System.Drawing.Point(14, 104);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(167, 40);
            this.btnRooms.TabIndex = 1;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRooms.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRooms.UseVisualStyleBackColor = true;
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard.Image")));
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(14, 48);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(167, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.panelMain.Controls.Add(this.tableDashboard);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(830, 553);
            this.panelMain.TabIndex = 1;
            // 
            // tableDashboard
            // 
            this.tableDashboard.ColumnCount = 1;
            this.tableDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableDashboard.Controls.Add(this.tableTopStats, 0, 0);
            this.tableDashboard.Controls.Add(this.tableCharts, 0, 1);
            this.tableDashboard.Controls.Add(this.tableBottom, 0, 2);
            this.tableDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableDashboard.Location = new System.Drawing.Point(0, 0);
            this.tableDashboard.Name = "tableDashboard";
            this.tableDashboard.RowCount = 3;
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableDashboard.Size = new System.Drawing.Size(830, 553);
            this.tableDashboard.TabIndex = 0;
            // 
            // tableTopStats
            // 
            this.tableTopStats.ColumnCount = 4;
            this.tableTopStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableTopStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableTopStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableTopStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableTopStats.Controls.Add(this.pnlTotalRooms, 0, 0);
            this.tableTopStats.Controls.Add(this.pnlUsingRooms, 1, 0);
            this.tableTopStats.Controls.Add(this.pnlStaff, 2, 0);
            this.tableTopStats.Controls.Add(this.pnlRevenue, 3, 0);
            this.tableTopStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTopStats.Location = new System.Drawing.Point(3, 3);
            this.tableTopStats.Name = "tableTopStats";
            this.tableTopStats.RowCount = 1;
            this.tableTopStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTopStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tableTopStats.Size = new System.Drawing.Size(824, 124);
            this.tableTopStats.TabIndex = 0;
            // 
            // pnlTotalRooms
            // 
            this.pnlTotalRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.pnlTotalRooms.Controls.Add(this.lbTotalRoomsValue);
            this.pnlTotalRooms.Controls.Add(this.lbTotalRooms);
            this.pnlTotalRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalRooms.Location = new System.Drawing.Point(3, 3);
            this.pnlTotalRooms.Name = "pnlTotalRooms";
            this.pnlTotalRooms.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTotalRooms.Size = new System.Drawing.Size(200, 118);
            this.pnlTotalRooms.TabIndex = 0;
            // 
            // lbTotalRoomsValue
            // 
            this.lbTotalRoomsValue.AutoSize = true;
            this.lbTotalRoomsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalRoomsValue.ForeColor = System.Drawing.SystemColors.Window;
            this.lbTotalRoomsValue.Location = new System.Drawing.Point(13, 44);
            this.lbTotalRoomsValue.Name = "lbTotalRoomsValue";
            this.lbTotalRoomsValue.Size = new System.Drawing.Size(31, 32);
            this.lbTotalRoomsValue.TabIndex = 1;
            this.lbTotalRoomsValue.Text = "0";
            this.lbTotalRoomsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbTotalRooms
            // 
            this.lbTotalRooms.AutoSize = true;
            this.lbTotalRooms.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbTotalRooms.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalRooms.ForeColor = System.Drawing.SystemColors.Window;
            this.lbTotalRooms.Location = new System.Drawing.Point(10, 10);
            this.lbTotalRooms.Name = "lbTotalRooms";
            this.lbTotalRooms.Size = new System.Drawing.Size(120, 22);
            this.lbTotalRooms.TabIndex = 0;
            this.lbTotalRooms.Text = "Tổng số phòng";
            // 
            // pnlUsingRooms
            // 
            this.pnlUsingRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.pnlUsingRooms.Controls.Add(this.lbUsingRoomsValue);
            this.pnlUsingRooms.Controls.Add(this.lbUsingRoom);
            this.pnlUsingRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUsingRooms.Location = new System.Drawing.Point(209, 3);
            this.pnlUsingRooms.Name = "pnlUsingRooms";
            this.pnlUsingRooms.Padding = new System.Windows.Forms.Padding(10);
            this.pnlUsingRooms.Size = new System.Drawing.Size(200, 118);
            this.pnlUsingRooms.TabIndex = 1;
            // 
            // lbUsingRoomsValue
            // 
            this.lbUsingRoomsValue.AutoSize = true;
            this.lbUsingRoomsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUsingRoomsValue.ForeColor = System.Drawing.Color.White;
            this.lbUsingRoomsValue.Location = new System.Drawing.Point(8, 48);
            this.lbUsingRoomsValue.Name = "lbUsingRoomsValue";
            this.lbUsingRoomsValue.Size = new System.Drawing.Size(31, 32);
            this.lbUsingRoomsValue.TabIndex = 2;
            this.lbUsingRoomsValue.Text = "0";
            // 
            // lbUsingRoom
            // 
            this.lbUsingRoom.AutoSize = true;
            this.lbUsingRoom.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbUsingRoom.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUsingRoom.ForeColor = System.Drawing.Color.White;
            this.lbUsingRoom.Location = new System.Drawing.Point(10, 10);
            this.lbUsingRoom.Name = "lbUsingRoom";
            this.lbUsingRoom.Size = new System.Drawing.Size(144, 22);
            this.lbUsingRoom.TabIndex = 0;
            this.lbUsingRoom.Text = "Phòng đang dùng";
            // 
            // pnlStaff
            // 
            this.pnlStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.pnlStaff.Controls.Add(this.lbStaffValue);
            this.pnlStaff.Controls.Add(this.lbStaff);
            this.pnlStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStaff.Location = new System.Drawing.Point(415, 3);
            this.pnlStaff.Name = "pnlStaff";
            this.pnlStaff.Padding = new System.Windows.Forms.Padding(10);
            this.pnlStaff.Size = new System.Drawing.Size(200, 118);
            this.pnlStaff.TabIndex = 2;
            // 
            // lbStaffValue
            // 
            this.lbStaffValue.AutoSize = true;
            this.lbStaffValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStaffValue.ForeColor = System.Drawing.Color.White;
            this.lbStaffValue.Location = new System.Drawing.Point(8, 44);
            this.lbStaffValue.Name = "lbStaffValue";
            this.lbStaffValue.Size = new System.Drawing.Size(31, 32);
            this.lbStaffValue.TabIndex = 3;
            this.lbStaffValue.Text = "0";
            // 
            // lbStaff
            // 
            this.lbStaff.AutoSize = true;
            this.lbStaff.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbStaff.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStaff.ForeColor = System.Drawing.Color.White;
            this.lbStaff.Location = new System.Drawing.Point(10, 10);
            this.lbStaff.Name = "lbStaff";
            this.lbStaff.Size = new System.Drawing.Size(117, 22);
            this.lbStaff.TabIndex = 0;
            this.lbStaff.Text = "Tổng số khách";
            // 
            // pnlRevenue
            // 
            this.pnlRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.pnlRevenue.Controls.Add(this.lbRevenueValue);
            this.pnlRevenue.Controls.Add(this.lbRevenue);
            this.pnlRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRevenue.Location = new System.Drawing.Point(621, 3);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRevenue.Size = new System.Drawing.Size(200, 118);
            this.pnlRevenue.TabIndex = 3;
            // 
            // lbRevenueValue
            // 
            this.lbRevenueValue.AutoSize = true;
            this.lbRevenueValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRevenueValue.ForeColor = System.Drawing.Color.White;
            this.lbRevenueValue.Location = new System.Drawing.Point(8, 44);
            this.lbRevenueValue.Name = "lbRevenueValue";
            this.lbRevenueValue.Size = new System.Drawing.Size(31, 32);
            this.lbRevenueValue.TabIndex = 4;
            this.lbRevenueValue.Text = "0";
            // 
            // lbRevenue
            // 
            this.lbRevenue.AutoSize = true;
            this.lbRevenue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbRevenue.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRevenue.ForeColor = System.Drawing.Color.White;
            this.lbRevenue.Location = new System.Drawing.Point(10, 10);
            this.lbRevenue.Name = "lbRevenue";
            this.lbRevenue.Size = new System.Drawing.Size(129, 22);
            this.lbRevenue.TabIndex = 0;
            this.lbRevenue.Text = "Tổng doanh thu";
            // 
            // tableCharts
            // 
            this.tableCharts.ColumnCount = 2;
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableCharts.Controls.Add(this.pnlChartRevenue, 0, 0);
            this.tableCharts.Controls.Add(this.pnlChartRoomStatus, 1, 0);
            this.tableCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableCharts.Location = new System.Drawing.Point(3, 133);
            this.tableCharts.Name = "tableCharts";
            this.tableCharts.RowCount = 1;
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 205F));
            this.tableCharts.Size = new System.Drawing.Size(824, 205);
            this.tableCharts.TabIndex = 1;
            // 
            // pnlChartRevenue
            // 
            this.pnlChartRevenue.Controls.Add(this.chartRevenue);
            this.pnlChartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartRevenue.Location = new System.Drawing.Point(3, 3);
            this.pnlChartRevenue.Name = "pnlChartRevenue";
            this.pnlChartRevenue.Padding = new System.Windows.Forms.Padding(5);
            this.pnlChartRevenue.Size = new System.Drawing.Size(488, 199);
            this.pnlChartRevenue.TabIndex = 0;
            // 
            // chartRevenue
            // 
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            this.chartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(5, 5);
            this.chartRevenue.Name = "chartRevenue";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartRevenue.Series.Add(series1);
            this.chartRevenue.Size = new System.Drawing.Size(478, 189);
            this.chartRevenue.TabIndex = 0;
            this.chartRevenue.Text = "chart1";
            // 
            // pnlChartRoomStatus
            // 
            this.pnlChartRoomStatus.Controls.Add(this.chartRoomStatus);
            this.pnlChartRoomStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartRoomStatus.Location = new System.Drawing.Point(497, 3);
            this.pnlChartRoomStatus.Name = "pnlChartRoomStatus";
            this.pnlChartRoomStatus.Padding = new System.Windows.Forms.Padding(5);
            this.pnlChartRoomStatus.Size = new System.Drawing.Size(324, 199);
            this.pnlChartRoomStatus.TabIndex = 1;
            // 
            // chartRoomStatus
            // 
            chartArea2.Name = "ChartArea1";
            this.chartRoomStatus.ChartAreas.Add(chartArea2);
            this.chartRoomStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartRoomStatus.Legends.Add(legend2);
            this.chartRoomStatus.Location = new System.Drawing.Point(5, 5);
            this.chartRoomStatus.Name = "chartRoomStatus";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartRoomStatus.Series.Add(series2);
            this.chartRoomStatus.Size = new System.Drawing.Size(314, 189);
            this.chartRoomStatus.TabIndex = 0;
            this.chartRoomStatus.Text = "chart1";
            // 
            // tableBottom
            // 
            this.tableBottom.ColumnCount = 2;
            this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBottom.Controls.Add(this.pnlChartTopRooms, 0, 0);
            this.tableBottom.Controls.Add(this.pnlChartTopService, 1, 0);
            this.tableBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableBottom.Location = new System.Drawing.Point(3, 344);
            this.tableBottom.Name = "tableBottom";
            this.tableBottom.RowCount = 1;
            this.tableBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 181F));
            this.tableBottom.Size = new System.Drawing.Size(824, 206);
            this.tableBottom.TabIndex = 2;
            // 
            // pnlChartTopRooms
            // 
            this.pnlChartTopRooms.Controls.Add(this.chartTopRooms);
            this.pnlChartTopRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartTopRooms.Location = new System.Drawing.Point(3, 3);
            this.pnlChartTopRooms.Name = "pnlChartTopRooms";
            this.pnlChartTopRooms.Padding = new System.Windows.Forms.Padding(5);
            this.pnlChartTopRooms.Size = new System.Drawing.Size(406, 200);
            this.pnlChartTopRooms.TabIndex = 0;
            // 
            // chartTopRooms
            // 
            chartArea3.Name = "ChartArea1";
            this.chartTopRooms.ChartAreas.Add(chartArea3);
            this.chartTopRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            legend3.Name = "Legend1";
            this.chartTopRooms.Legends.Add(legend3);
            this.chartTopRooms.Location = new System.Drawing.Point(5, 5);
            this.chartTopRooms.Name = "chartTopRooms";
            series3.ChartArea = "ChartArea1";
            series3.IsVisibleInLegend = false;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartTopRooms.Series.Add(series3);
            this.chartTopRooms.Size = new System.Drawing.Size(396, 190);
            this.chartTopRooms.TabIndex = 0;
            this.chartTopRooms.Text = "chart1";
            // 
            // pnlChartTopService
            // 
            this.pnlChartTopService.Controls.Add(this.chartTopServices);
            this.pnlChartTopService.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartTopService.Location = new System.Drawing.Point(415, 3);
            this.pnlChartTopService.Name = "pnlChartTopService";
            this.pnlChartTopService.Padding = new System.Windows.Forms.Padding(5);
            this.pnlChartTopService.Size = new System.Drawing.Size(406, 200);
            this.pnlChartTopService.TabIndex = 1;
            // 
            // chartTopServices
            // 
            chartArea4.Name = "ChartArea1";
            this.chartTopServices.ChartAreas.Add(chartArea4);
            this.chartTopServices.Dock = System.Windows.Forms.DockStyle.Fill;
            legend4.Name = "Legend1";
            this.chartTopServices.Legends.Add(legend4);
            this.chartTopServices.Location = new System.Drawing.Point(5, 5);
            this.chartTopServices.Name = "chartTopServices";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartTopServices.Series.Add(series4);
            this.chartTopServices.Size = new System.Drawing.Size(396, 190);
            this.chartTopServices.TabIndex = 0;
            this.chartTopServices.Text = "chartTopServices";
            // 
            // timerMenu
            // 
            this.timerMenu.Tick += new System.EventHandler(this.timerMenu_Tick);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 553);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Name = "FormDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelLogout.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.tableDashboard.ResumeLayout(false);
            this.tableTopStats.ResumeLayout(false);
            this.pnlTotalRooms.ResumeLayout(false);
            this.pnlTotalRooms.PerformLayout();
            this.pnlUsingRooms.ResumeLayout(false);
            this.pnlUsingRooms.PerformLayout();
            this.pnlStaff.ResumeLayout(false);
            this.pnlStaff.PerformLayout();
            this.pnlRevenue.ResumeLayout(false);
            this.pnlRevenue.PerformLayout();
            this.tableCharts.ResumeLayout(false);
            this.pnlChartRevenue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.pnlChartRoomStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartRoomStatus)).EndInit();
            this.tableBottom.ResumeLayout(false);
            this.pnlChartTopRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopRooms)).EndInit();
            this.pnlChartTopService.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopServices)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        protected System.Windows.Forms.Panel panelMenu;
        protected System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnBill;
        private System.Windows.Forms.Button btnService;
        private System.Windows.Forms.Button btnRoomType;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.TableLayoutPanel tableDashboard;
        private System.Windows.Forms.TableLayoutPanel tableTopStats;
        private System.Windows.Forms.Panel pnlTotalRooms;
        private System.Windows.Forms.Panel pnlUsingRooms;
        private System.Windows.Forms.Panel pnlStaff;
        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lbTotalRooms;
        private System.Windows.Forms.Label lbTotalRoomsValue;
        private System.Windows.Forms.Label lbUsingRoom;
        private System.Windows.Forms.Label lbUsingRoomsValue;
        private System.Windows.Forms.Label lbStaff;
        private System.Windows.Forms.Label lbStaffValue;
        private System.Windows.Forms.Label lbRevenue;
        private System.Windows.Forms.Label lbRevenueValue;
        private System.Windows.Forms.TableLayoutPanel tableCharts;
        private System.Windows.Forms.Panel pnlChartRevenue;
        private System.Windows.Forms.Panel pnlChartRoomStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRoomStatus;
        private System.Windows.Forms.TableLayoutPanel tableBottom;
        private System.Windows.Forms.Panel pnlChartTopRooms;
        private System.Windows.Forms.Panel pnlChartTopService;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopRooms;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopServices;
        private System.Windows.Forms.Button btnImEX;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Timer timerMenu;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.Panel panelLogout;
        private System.Windows.Forms.Button btnLogout;
    }
}

