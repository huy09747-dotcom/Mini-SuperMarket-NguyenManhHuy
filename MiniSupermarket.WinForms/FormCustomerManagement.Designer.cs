namespace MiniSupermarket.WinForms;

partial class FormCustomerManagement
{
    private void InitializeComponent()
    {
        lblCustomerId = new Label();
        txtCustomerId = new TextBox();
        lblCustomerName = new Label();
        txtCustomerName = new TextBox();
        lblPhoneNumber = new Label();
        txtPhoneNumber = new TextBox();
        lblRewardPoints = new Label();
        txtRewardPoints = new TextBox();
        lblMembershipRank = new Label();
        cboMembershipRank = new ComboBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        txtKeyword = new TextBox();
        btnSearch = new Button();
        btnLoad = new Button();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        dgvCustomers = new DataGridView();
        CustomerId = new DataGridViewTextBoxColumn();
        CustomerName = new DataGridViewTextBoxColumn();
        PhoneNumber = new DataGridViewTextBoxColumn();
        Address = new DataGridViewTextBoxColumn();
        RewardPoints = new DataGridViewTextBoxColumn();
        MembershipRank = new DataGridViewTextBoxColumn();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();

        lblCustomerId.AutoSize = true;
        lblCustomerId.Location = new Point(20, 20);
        lblCustomerId.Name = "lblCustomerId";
        lblCustomerId.Text = "Mã";

        txtCustomerId.Location = new Point(20, 45);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.Size = new Size(76, 27);
        txtCustomerId.TabIndex = 0;
        txtCustomerId.ReadOnly = true;
        txtCustomerId.TabStop = false;

        lblCustomerName.AutoSize = true;
        lblCustomerName.Location = new Point(110, 20);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Text = "Họ và tên";

        txtCustomerName.Location = new Point(110, 45);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.Size = new Size(280, 27);
        txtCustomerName.TabIndex = 1;

        lblPhoneNumber.AutoSize = true;
        lblPhoneNumber.Location = new Point(404, 20);
        lblPhoneNumber.Name = "lblPhoneNumber";
        lblPhoneNumber.Text = "Số điện thoại";

        txtPhoneNumber.Location = new Point(404, 45);
        txtPhoneNumber.Name = "txtPhoneNumber";
        txtPhoneNumber.Size = new Size(180, 27);
        txtPhoneNumber.TabIndex = 2;

        lblRewardPoints.AutoSize = true;
        lblRewardPoints.Location = new Point(598, 20);
        lblRewardPoints.Name = "lblRewardPoints";
        lblRewardPoints.Text = "Điểm tích lũy";

        txtRewardPoints.Location = new Point(598, 45);
        txtRewardPoints.Name = "txtRewardPoints";
        txtRewardPoints.Size = new Size(120, 27);
        txtRewardPoints.TabIndex = 3;
        txtRewardPoints.Text = "0";

        lblMembershipRank.AutoSize = true;
        lblMembershipRank.Location = new Point(732, 20);
        lblMembershipRank.Name = "lblMembershipRank";
        lblMembershipRank.Text = "Hạng thẻ";

        cboMembershipRank.Location = new Point(732, 45);
        cboMembershipRank.Name = "cboMembershipRank";
        cboMembershipRank.Size = new Size(170, 27);
        cboMembershipRank.TabIndex = 4;
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });

        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(20, 89);
        lblAddress.Name = "lblAddress";
        lblAddress.Text = "Địa chỉ";

        txtAddress.Location = new Point(20, 114);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(952, 27);
        txtAddress.TabIndex = 5;
        txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        txtKeyword.Location = new Point(20, 165);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Tìm theo tên hoặc số điện thoại";
        txtKeyword.Size = new Size(274, 27);
        txtKeyword.TabIndex = 6;

        btnSearch.Location = new Point(302, 161);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(98, 34);
        btnSearch.TabIndex = 7;
        btnSearch.Text = "Tìm kiếm";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;

        btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLoad.Location = new Point(562, 161);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(98, 34);
        btnLoad.TabIndex = 8;
        btnLoad.Text = "Tải lại";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;

        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.Location = new Point(666, 161);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(98, 34);
        btnAdd.TabIndex = 9;
        btnAdd.Text = "Thêm";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnUpdate.Location = new Point(770, 161);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(98, 34);
        btnUpdate.TabIndex = 10;
        btnUpdate.Text = "Sửa";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.Location = new Point(874, 161);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(98, 34);
        btnDelete.TabIndex = 11;
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;

        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCustomers.AutoGenerateColumns = false;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { CustomerId, CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank });
        cellStyle.WrapMode = DataGridViewTriState.True;
        dgvCustomers.DefaultCellStyle = cellStyle;
        dgvCustomers.Location = new Point(20, 212);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(952, 348);
        dgvCustomers.TabIndex = 12;
        dgvCustomers.CellClick += dgvCustomers_CellClick;

        CustomerId.DataPropertyName = "CustomerId";
        CustomerId.FillWeight = 8F;
        CustomerId.HeaderText = "Mã";
        CustomerId.MinimumWidth = 50;
        CustomerId.Name = "CustomerId";

        CustomerName.DataPropertyName = "CustomerName";
        CustomerName.FillWeight = 23F;
        CustomerName.HeaderText = "Họ và tên";
        CustomerName.MinimumWidth = 135;
        CustomerName.Name = "CustomerName";

        PhoneNumber.DataPropertyName = "PhoneNumber";
        PhoneNumber.FillWeight = 15F;
        PhoneNumber.HeaderText = "Số điện thoại";
        PhoneNumber.MinimumWidth = 112;
        PhoneNumber.Name = "PhoneNumber";

        Address.DataPropertyName = "Address";
        Address.FillWeight = 30F;
        Address.HeaderText = "Địa chỉ";
        Address.MinimumWidth = 160;
        Address.Name = "Address";

        RewardPoints.DataPropertyName = "RewardPoints";
        RewardPoints.FillWeight = 10F;
        RewardPoints.HeaderText = "Điểm";
        RewardPoints.MinimumWidth = 65;
        RewardPoints.Name = "RewardPoints";

        MembershipRank.DataPropertyName = "MembershipRank";
        MembershipRank.FillWeight = 14F;
        MembershipRank.HeaderText = "Hạng thẻ";
        MembershipRank.MinimumWidth = 90;
        MembershipRank.Name = "MembershipRank";

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(992, 580);
        Controls.Add(lblCustomerId);
        Controls.Add(txtCustomerId);
        Controls.Add(lblCustomerName);
        Controls.Add(txtCustomerName);
        Controls.Add(lblPhoneNumber);
        Controls.Add(txtPhoneNumber);
        Controls.Add(lblRewardPoints);
        Controls.Add(txtRewardPoints);
        Controls.Add(lblMembershipRank);
        Controls.Add(cboMembershipRank);
        Controls.Add(lblAddress);
        Controls.Add(txtAddress);
        Controls.Add(txtKeyword);
        Controls.Add(btnSearch);
        Controls.Add(btnLoad);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(dgvCustomers);
        MinimumSize = new Size(940, 445);
        Name = "FormCustomerManagement";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý khách hàng";
        Load += FormCustomerManagement_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblCustomerId;
    private TextBox txtCustomerId;
    private Label lblCustomerName;
    private TextBox txtCustomerName;
    private Label lblPhoneNumber;
    private TextBox txtPhoneNumber;
    private Label lblRewardPoints;
    private TextBox txtRewardPoints;
    private Label lblMembershipRank;
    private ComboBox cboMembershipRank;
    private Label lblAddress;
    private TextBox txtAddress;
    private TextBox txtKeyword;
    private Button btnSearch;
    private Button btnLoad;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private DataGridView dgvCustomers;
    private DataGridViewTextBoxColumn CustomerId;
    private DataGridViewTextBoxColumn CustomerName;
    private DataGridViewTextBoxColumn PhoneNumber;
    private DataGridViewTextBoxColumn Address;
    private DataGridViewTextBoxColumn RewardPoints;
    private DataGridViewTextBoxColumn MembershipRank;
}
