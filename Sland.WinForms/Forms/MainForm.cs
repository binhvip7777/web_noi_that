using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Media.Imaging;
using Sland.WinForms.DataAccess;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.Forms;

public class MainForm : Form
{
	private sealed class InvoicePrintItem
	{
		public string ProductName { get; set; }

		public int Quantity { get; set; }

		public decimal UnitPrice { get; set; }

		public decimal LineTotal { get; set; }
	}

	private sealed class InvoicePrintData
	{
		public int OrderId { get; set; }

		public string Username { get; set; }

		public string CustomerName { get; set; }

		public string ReceiverName { get; set; }

		public string Phone { get; set; }

		public string Address { get; set; }

		public DateTime OrderDate { get; set; }

		public string PaymentMethod { get; set; }

		public string PaymentStatus { get; set; }

		public string OrderStatus { get; set; }

		public decimal Subtotal { get; set; }

		public decimal DiscountAmount { get; set; }

		public decimal FinalTotal { get; set; }

		public DataTable DetailTable { get; set; }

		public InvoicePrintItem[] Items { get; set; }
	}

	private readonly ProductRepository _productRepository = new ProductRepository();

	private readonly SupplierRepository _supplierRepository = new SupplierRepository();

	private readonly LookupRepository _lookupRepository = new LookupRepository();

	private readonly OrderRepository _orderRepository = new OrderRepository();

	private readonly UserRepository _userRepository = new UserRepository();

	private readonly UserAddressRepository _userAddressRepository = new UserAddressRepository();

	private readonly MessageRepository _messageRepository = new MessageRepository();

	private readonly ContactRepository _contactRepository = new ContactRepository();

	private readonly ReviewRepository _reviewRepository = new ReviewRepository();

	private readonly VoucherRepository _voucherRepository = new VoucherRepository();

	private readonly AffiliateRepository _affiliateRepository = new AffiliateRepository();

	private readonly DashboardRepository _dashboardRepository = new DashboardRepository();

	private readonly NavigationTabControl _mainTabs = new NavigationTabControl();

	private TabPage _tabProducts;

	private TabPage _tabSuppliers;

	private TabPage _tabCart;

	private TabPage _tabOrders;

	private TabPage _tabProfile;

	private TabPage _tabContactReview;

	private TabPage _tabAffiliate;

	private TabPage _tabMessages;

	private TabPage _tabAdmin;

	private TabPage _tabReports;

	private TabPage _tabVouchers;

	private TabPage _tabCustomers;

	private TabPage _tabEmployees;

	private TabPage _tabContactReviewsAdmin;

	private Panel _adminSidebar;

	private Button[] _adminNavButtons;

	private Panel _userSidebar;

	private Button[] _userNavButtons;

	private ComboBox _cboProductCategoryFilter;

	private ComboBox _cboProductCategoryEdit = null;

	private ComboBox _cboPriceRange;

	private ComboBox _cboSort;

	private TextBox _txtProductKeyword;

	private DataGridView _gridProducts;

	private FlowLayoutPanel _flowProducts;

	private PictureBox _picProductPreview = null;

	private Label _lblProductsEmpty;

	private Label _lblProductCount;

	private DataTable _productTable;

	private int _selectedProductId;

	private NumericUpDown _nudCartQuantity = null;

	private TextBox _txtProductId = null;

	private TextBox _txtProductName = null;

	private TextBox _txtProductDescription = null;

	private TextBox _txtProductPrice = null;

	private TextBox _txtProductOldPrice = null;

	private TextBox _txtProductImage = null;

	private TextBox _txtProductMaterial = null;

	private TextBox _txtProductDimensions = null;

	private TextBox _txtProductWarranty = null;

	private TextBox _txtProductQuantity = null;

	private Button _btnAddProductAdmin;

	private Button _btnEditProductAdmin;

	private Button _btnDeleteProductAdmin;

	private DataGridView _gridCart;

	private Label _lblCartSubtotal;

	private Label _lblCartDiscount;

	private Label _lblCartFinal;

	private TextBox _txtCheckoutFullName;

	private TextBox _txtCheckoutPhone;

	private TextBox _txtCheckoutAddress;

	private ComboBox _cboPaymentMethod;

	private TextBox _txtCheckoutVoucher;

	private Panel _paymentQrPanel;

	private PictureBox _picPaymentQr;

	private Label _lblPaymentQrTitle;

	private Label _lblPaymentQrNote;

	private decimal _appliedDiscount;

	private ComboBox _cboOrderStatus;

	private DataGridView _gridOrders;

	private DataGridView _gridOrderDetails;

	private PrintDocument _invoicePrintDocument;

	private PrintPreviewDialog _invoicePreviewDialog;

	private InvoicePrintData _invoiceData;

	private int _invoicePrintItemIndex;

	private TextBox _txtProfileFullName;

	private TextBox _txtProfilePhone;

	private DateTimePicker _dtpProfileBirthday;

	private ComboBox _cboProfileGender;

	private TextBox _txtCurrentPassword;

	private TextBox _txtNewPassword;

	private DataGridView _gridUserAddresses;

	private DataGridView _gridMessageUsers;

	private DataGridView _gridMessages;

	private TextBox _txtMessageContent;

	private int _selectedMessageUserId;

	private TextBox _txtContactFullName;

	private TextBox _txtContactPhone;

	private TextBox _txtContactMessage;

	private TextBox _txtReviewContent;

	private ComboBox _cboReviewRating;

	private TextBox _txtAffiliateBankName;

	private TextBox _txtAffiliateBankAccount;

	private TextBox _txtAffiliateBankOwner;

	private Label _lblAffiliateInfo;

	private Label _lblDashboardOrders;

	private Label _lblDashboardProducts;

	private Label _lblDashboardUsers;

	private Label _lblDashboardRevenue;

	private Label _lblDashboardPending;

	private Label _lblDashboardLowStock;

	private Label _lblDashboardContacts;

	private TextBox _txtUserId;

	private TextBox _txtUserUsername;

	private TextBox _txtUserEmail;

	private TextBox _txtUserPassword;

	private TextBox _txtUserFullName;

	private TextBox _txtUserPhone;

	private TextBox _txtUserSearch;

	private ComboBox _cboUserRole;

	private ComboBox _cboUserRoleFilter;

	private CheckBox _chkUserLocked;

	private DataGridView _gridUsers;

	private TextBox _txtVoucherId;

	private TextBox _txtVoucherCodeAdmin;

	private TextBox _txtVoucherValue;

	private TextBox _txtVoucherMinOrder;

	private TextBox _txtVoucherMaxUses;

	private TextBox _txtVoucherUsedCount;

	private ComboBox _cboVoucherType;

	private DateTimePicker _dtpVoucherExpires;

	private CheckBox _chkVoucherActive;

	private DataGridView _gridVouchers;

	private bool _isCreatingVoucher;

	private bool _suppressVoucherSelection;

	private DataGridView _gridAdminContacts;

	private DataGridView _gridAdminReviews;

	private DataGridView _gridAffiliates;

	private DataGridView _gridAdminCommissions;

	private DateTimePicker _dtpReportFrom;

	private DateTimePicker _dtpReportTo;

	private DataGridView _gridReports;

	private DataGridView _gridProductReports;

	private DataGridView _gridLowStockProducts;

	private Chart _chartRevenue;

	private Chart _chartProductSales;

	private Label _lblReportRevenue;

	private Label _lblReportOrders;

	private Label _lblReportAverage;

	private Label _lblReportBestProduct;

	private Label _lblReportStockRisk;

	private Label _lblReportInsight;

	private Label _lblReportEmpty;

	private Label _lblProductReportEmpty;

	private Label _lblLowStockEmpty;

	private NumericUpDown _nudLowStockThreshold;

	public MainForm()
	{
		Text = (SessionContext.Current.IsAdmin ? "SLAND Admin - Hệ Thống Quản Lý Nội Thất" : "SLAND Desktop");
		base.WindowState = FormWindowState.Maximized;
		BackColor = UiHelper.BackgroundColor;
		Font = UiHelper.NormalFont;
		InitializeShell();
		if (SessionContext.Current.IsAdmin)
		{
			InitializeProductsTab();
			InitializeSuppliersTab();
			InitializeOrdersTab();
			InitializeVouchersAdminTab();
			InitializeReportAdminTab();
			InitializeRoleUsersAdminTab("Khách hàng", "user", out _tabCustomers);
			InitializeRoleUsersAdminTab("Nhân viên", "admin", out _tabEmployees);
			InitializeContactReviewsAdminTab();
			InitializeMessagesTab();
			ConfigureAdminNavigation();
		}
		else
		{
			InitializeProductsTab();
			InitializeCartTab();
			InitializeOrdersTab();
			InitializeProfileTab();
			InitializeContactReviewTab();
			InitializeAffiliateTab();
			InitializeMessagesTab();
			ConfigureUserNavigation();
		}
		ApplyDashboardTheme();
		base.Load += MainForm_Load;
	}

	private void InitializeShell()
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 72,
			BackColor = Color.FromArgb(12, 17, 35),
			Padding = new Padding(24, 10, 24, 10)
		};
		string text = (string.IsNullOrWhiteSpace(SessionContext.Current.User.FullName) ? SessionContext.Current.User.Username : SessionContext.Current.User.FullName);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.Transparent,
			Padding = new Padding(0, 2, 0, 0)
		};
		Label value = new Label
		{
			Text = (SessionContext.Current.IsAdmin ? "SLAND Admin Dashboard" : "SLAND Desktop"),
			ForeColor = Color.White,
			AutoSize = true,
			Font = new Font("Segoe UI", 17f, FontStyle.Bold),
			Location = new Point(0, 0)
		};
		Label value2 = new Label
		{
			Text = "Vai trò: " + SessionContext.Current.User.Role.ToUpperInvariant() + " | " + text,
			ForeColor = UiHelper.MutedTextColor,
			AutoSize = true,
			Font = new Font("Segoe UI", 10f, FontStyle.Regular),
			Location = new Point(3, 36)
		};
		panel2.Controls.Add(value);
		panel2.Controls.Add(value2);
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Right,
			Width = 184,
			BackColor = Color.Transparent
		};
		Button button = new Button
		{
			Text = "Đăng xuất",
			Width = 132,
			Height = 38,
			Anchor = (AnchorStyles.Top | AnchorStyles.Right),
			Location = new Point(28, 8)
		};
		button.BackColor = UiHelper.DangerColor;
		button.ForeColor = Color.White;
		button.FlatStyle = FlatStyle.Flat;
		button.FlatAppearance.BorderSize = 0;
		button.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
		UiHelper.ApplyRoundedRegion(button, 8);
		button.Click += delegate
		{
			SessionContext.Current.Logout();
			Close();
		};
		panel3.Controls.Add(button);
		panel.Controls.Add(panel2);
		panel.Controls.Add(panel3);
		_mainTabs.Dock = DockStyle.Fill;
		_mainTabs.Padding = new Point(0, 0);
		if (SessionContext.Current.IsAdmin)
		{
			_mainTabs.HideTabs = true;
			_adminSidebar = new Panel
			{
				Dock = DockStyle.Left,
				Width = 240,
				BackColor = UiHelper.SidebarColor,
				Padding = new Padding(12, 14, 12, 14)
			};
			Panel panel4 = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = UiHelper.BackgroundColor
			};
			panel4.Controls.Add(_mainTabs);
			base.Controls.Add(panel4);
			base.Controls.Add(_adminSidebar);
		}
		else
		{
			_mainTabs.HideTabs = true;
			_userSidebar = new Panel
			{
				Dock = DockStyle.Left,
				Width = 210,
				BackColor = UiHelper.SidebarColor,
				Padding = new Padding(14, 18, 14, 18)
			};
			Panel panel5 = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = UiHelper.BackgroundColor
			};
			panel5.Controls.Add(_mainTabs);
			base.Controls.Add(panel5);
			base.Controls.Add(_userSidebar);
		}
		base.Controls.Add(panel);
	}

	private void InitializeProductsTab()
	{
		_tabProducts = new TabPage("Sản phẩm");
		_tabProducts.Padding = new Padding(10);
		_mainTabs.TabPages.Add(_tabProducts);
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 86,
			BackColor = Color.White,
			Padding = new Padding(12, 14, 12, 10)
		};
		Label label = new Label
		{
			Text = "Từ khóa",
			AutoSize = true,
			Left = 12,
			Top = 2,
			ForeColor = Color.DimGray
		};
		Label label2 = new Label
		{
			Text = "Danh mục",
			AutoSize = true,
			Left = 248,
			Top = 2,
			ForeColor = Color.DimGray
		};
		Label label3 = new Label
		{
			Text = "Khoảng giá",
			AutoSize = true,
			Left = 474,
			Top = 2,
			ForeColor = Color.DimGray
		};
		Label label4 = new Label
		{
			Text = "Sắp xếp",
			AutoSize = true,
			Left = 680,
			Top = 2,
			ForeColor = Color.DimGray
		};
		_txtProductKeyword = new TextBox
		{
			Location = new Point(12, 24),
			Width = 220
		};
		_cboProductCategoryFilter = new ComboBox
		{
			Location = new Point(248, 24),
			Width = 210,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboPriceRange = new ComboBox
		{
			Location = new Point(474, 24),
			Width = 190,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboSort = new ComboBox
		{
			Location = new Point(680, 24),
			Width = 210,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboPriceRange.Items.AddRange(new object[5] { "Tất cả mức giá", "Dưới 2 triệu", "Từ 2 - 5 triệu", "Từ 5 - 10 triệu", "Trên 10 triệu" });
		_cboSort.Items.AddRange(new object[4] { "Sắp xếp mặc định", "Giá: thấp đến cao", "Giá: cao đến thấp", "Tên: A - Z" });
		_cboPriceRange.SelectedIndex = 0;
		_cboSort.SelectedIndex = 0;
		Button button = UiHelper.CreateActionButton("Tìm kiếm");
		button.Location = new Point(908, 22);
		button.Click += delegate
		{
			LoadProducts();
		};
		panel.Controls.AddRange(new Control[9] { label, label2, label3, label4, _txtProductKeyword, _cboProductCategoryFilter, _cboPriceRange, _cboSort, button });
		if (!SessionContext.Current.IsAdmin)
		{
			_tabProducts.Controls.Add(panel);
		}
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.BackgroundColor
		};
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 48,
			BackColor = Color.White,
			Padding = new Padding(16, 12, 16, 8)
		};
		_lblProductCount = new Label
		{
			AutoSize = true,
			Font = new Font("Segoe UI", 10f, FontStyle.Bold),
			Text = "Tìm thấy 0 sản phẩm"
		};
		panel3.Controls.Add(_lblProductCount);
		if (!SessionContext.Current.IsAdmin)
		{
			Label value = new Label
			{
				AutoSize = true,
				Left = 240,
				Top = 14,
				ForeColor = Color.DimGray,
				Text = "Nhấp vào thẻ sản phẩm để xem chi tiết."
			};
			panel3.Controls.Add(value);
		}
		if (SessionContext.Current.IsAdmin)
		{
			_btnAddProductAdmin = UiHelper.CreateActionButton("Thêm sản phẩm");
			_btnAddProductAdmin.Size = new Size(135, 30);
			_btnAddProductAdmin.Location = new Point(240, 9);
			_btnAddProductAdmin.Click += BtnAddProductAdmin_Click;
			_btnEditProductAdmin = UiHelper.CreateActionButton("Sửa sản phẩm");
			_btnEditProductAdmin.Size = new Size(125, 30);
			_btnEditProductAdmin.Location = new Point(382, 9);
			_btnEditProductAdmin.Click += BtnEditProductAdmin_Click;
			_btnDeleteProductAdmin = UiHelper.CreateActionButton("Xóa sản phẩm");
			_btnDeleteProductAdmin.Size = new Size(125, 30);
			_btnDeleteProductAdmin.Location = new Point(514, 9);
			_btnDeleteProductAdmin.Click += BtnDeleteProductAdmin_Click;
			panel3.Controls.AddRange(new Control[3] { _btnAddProductAdmin, _btnEditProductAdmin, _btnDeleteProductAdmin });
		}
		Panel panel4 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.BackgroundColor
		};
		_flowProducts = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			WrapContents = true,
			FlowDirection = FlowDirection.LeftToRight,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(12, 8, 12, 8)
		};
		_flowProducts.SizeChanged += delegate
		{
			RefreshProductCardLayout();
		};
		_lblProductsEmpty = new Label
		{
			Dock = DockStyle.Fill,
			Text = "Không tìm thấy sản phẩm phù hợp. Hãy thử đổi bộ lọc hoặc từ khóa tìm kiếm.",
			TextAlign = ContentAlignment.MiddleCenter,
			Font = new Font("Segoe UI", 12f, FontStyle.Bold),
			ForeColor = Color.DimGray,
			Visible = false
		};
		_gridProducts = new DataGridView
		{
			Visible = false,
			Dock = DockStyle.Bottom,
			Height = 2
		};
		UiHelper.StyleGrid(_gridProducts);
		_gridProducts.SelectionChanged += GridProducts_SelectionChanged;
		panel4.Controls.Add(_flowProducts);
		panel4.Controls.Add(_lblProductsEmpty);
		panel4.Controls.Add(_gridProducts);
		panel2.Controls.Add(panel4);
		panel2.Controls.Add(panel3);
		_tabProducts.Controls.Add(panel2);
		if (SessionContext.Current.IsAdmin)
		{
			ClearProductEditor();
		}
	}

	private void InitializeCartTab()
	{
		_tabCart = new TabPage("Giỏ hàng & Đặt hàng");
		_tabCart.BackColor = UiHelper.BackgroundColor;
		_mainTabs.TabPages.Add(_tabCart);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(16, 14, 16, 14)
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Right,
			Width = 390,
			BackColor = Color.White,
			Padding = new Padding(20, 18, 20, 18)
		};
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Padding = new Padding(0, 0, 16, 0)
		};
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 54,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			Padding = new Padding(0, 0, 0, 8),
			BackColor = Color.White
		};
		Button button = UiHelper.CreateActionButton("Xóa dòng");
		button.Size = new Size(148, 40);
		button.Click += BtnRemoveCart_Click;
		Button button2 = UiHelper.CreateActionButton("Xóa hết");
		button2.Size = new Size(148, 40);
		button2.Click += delegate
		{
			SessionContext.Current.ClearCart();
			LoadCart();
		};
		flowLayoutPanel.Controls.Add(button);
		flowLayoutPanel.Controls.Add(button2);
		_gridCart = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridCart);
		panel3.Controls.Add(_gridCart);
		panel3.Controls.Add(flowLayoutPanel);
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			AutoSize = true,
			ColumnCount = 2,
			RowCount = 1,
			Padding = new Padding(0),
			Margin = new Padding(0)
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		_lblCartSubtotal = new Label
		{
			Dock = DockStyle.Top,
			Height = 30,
			Text = "Tạm tính: 0",
			Font = new Font("Segoe UI", 11f, FontStyle.Regular),
			ForeColor = UiHelper.TextColor,
			TextAlign = ContentAlignment.MiddleLeft
		};
		_lblCartDiscount = new Label
		{
			Dock = DockStyle.Top,
			Height = 30,
			Text = "Giảm giá: 0",
			Font = new Font("Segoe UI", 11f, FontStyle.Regular),
			ForeColor = UiHelper.TextColor,
			TextAlign = ContentAlignment.MiddleLeft
		};
		_lblCartFinal = new Label
		{
			Dock = DockStyle.Top,
			Height = 38,
			Text = "Thành tiền: 0",
			Font = new Font("Segoe UI", 14f, FontStyle.Bold),
			ForeColor = UiHelper.PrimaryColor,
			TextAlign = ContentAlignment.MiddleLeft,
			Padding = new Padding(0, 4, 0, 2)
		};
		Panel panel4 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 112,
			BackColor = Color.White
		};
		_lblCartSubtotal.Top = 2;
		_lblCartDiscount.Top = 32;
		_lblCartFinal.Top = 62;
		panel4.Controls.Add(_lblCartSubtotal);
		panel4.Controls.Add(_lblCartDiscount);
		panel4.Controls.Add(_lblCartFinal);
		_txtCheckoutFullName = new TextBox
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 0, 12),
			Height = 30
		};
		_txtCheckoutPhone = new TextBox
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 0, 12),
			Height = 30
		};
		_txtCheckoutAddress = new TextBox
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 0, 12),
			Height = 76,
			Multiline = true,
			ScrollBars = ScrollBars.Vertical
		};
		_cboPaymentMethod = new ComboBox
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 0, 12),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboPaymentMethod.DataSource = CreatePaymentMethodTable();
		_cboPaymentMethod.DisplayMember = "label";
		_cboPaymentMethod.ValueMember = "code";
		_cboPaymentMethod.SelectedIndexChanged += delegate
		{
			UpdateCartTotals();
		};
		_txtCheckoutVoucher = new TextBox
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 0, 12),
			Height = 30
		};
		AddCheckoutRow(tableLayoutPanel, "Họ tên", _txtCheckoutFullName, 0);
		AddCheckoutRow(tableLayoutPanel, "Điện thoại", _txtCheckoutPhone, 1);
		AddCheckoutRow(tableLayoutPanel, "Địa chỉ", _txtCheckoutAddress, 2);
		AddCheckoutRow(tableLayoutPanel, "Thanh toán", _cboPaymentMethod, 3);
		AddCheckoutRow(tableLayoutPanel, "Mã giảm giá", _txtCheckoutVoucher, 4);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 48,
			ColumnCount = 2,
			Padding = new Padding(0),
			Margin = new Padding(0, 4, 0, 0)
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		Button button3 = UiHelper.CreateActionButton("Áp dụng mã");
		Button button4 = UiHelper.CreateActionButton("Đặt hàng");
		button3.Dock = DockStyle.Fill;
		button4.Dock = DockStyle.Fill;
		button3.Margin = new Padding(0, 0, 8, 0);
		button4.Margin = new Padding(8, 0, 0, 0);
		button3.Click += BtnApplyVoucher_Click;
		button4.Click += BtnCheckout_Click;
		tableLayoutPanel2.Controls.Add(button3, 0, 0);
		tableLayoutPanel2.Controls.Add(button4, 1, 0);
		_paymentQrPanel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 308,
			Visible = false,
			BackColor = Color.White,
			BorderStyle = BorderStyle.FixedSingle,
			Margin = new Padding(0, 16, 0, 0)
		};
		_lblPaymentQrTitle = new Label
		{
			Left = 12,
			Top = 10,
			Width = 320,
			Height = 24,
			Font = new Font("Segoe UI", 10f, FontStyle.Bold),
			Text = "Quét mã thanh toán"
		};
		_picPaymentQr = new PictureBox
		{
			Left = 75,
			Top = 42,
			Width = 200,
			Height = 200,
			BackColor = Color.White,
			BorderStyle = BorderStyle.FixedSingle,
			SizeMode = PictureBoxSizeMode.Zoom,
			Cursor = Cursors.Hand
		};
		_picPaymentQr.Click += delegate
		{
			ShowLargePaymentQr();
		};
		_lblPaymentQrNote = new Label
		{
			Left = 12,
			Top = 252,
			Width = 320,
			Height = 40,
			ForeColor = Color.DimGray,
			TextAlign = ContentAlignment.TopCenter
		};
		_paymentQrPanel.Controls.AddRange(new Control[3] { _lblPaymentQrTitle, _picPaymentQr, _lblPaymentQrNote });
		Panel panel5 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = Color.White
		};
		panel5.Controls.Add(_paymentQrPanel);
		panel5.Controls.Add(tableLayoutPanel2);
		panel5.Controls.Add(tableLayoutPanel);
		panel5.Controls.Add(panel4);
		panel2.Controls.Add(panel5);
		panel.Controls.Add(panel3);
		panel.Controls.Add(panel2);
		_tabCart.Controls.Add(panel);
	}

	private void InitializeOrdersTab()
	{
		_tabOrders = new TabPage("Đơn hàng");
		_mainTabs.TabPages.Add(_tabOrders);
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 50
		};
		_cboOrderStatus = new ComboBox
		{
			Left = 10,
			Top = 12,
			Width = 180,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboOrderStatus.Items.Add("Tất cả");
		ComboBox.ObjectCollection items = _cboOrderStatus.Items;
		object[] all = OrderStatuses.All;
		items.AddRange(all);
		_cboOrderStatus.SelectedIndex = 0;
		Button button = UiHelper.CreateActionButton("Tải lại");
		button.Location = new Point(205, 9);
		button.Click += delegate
		{
			LoadOrders();
		};
		panel.Controls.Add(_cboOrderStatus);
		panel.Controls.Add(button);
		if (SessionContext.Current.IsAdmin)
		{
			Button button2 = UiHelper.CreateActionButton("Xác nhận đã thanh toán");
			button2.Width = 190;
			button2.Location = new Point(340, 9);
			button2.Click += BtnConfirmPayment_Click;
			panel.Controls.Add(button2);
			Button button3 = UiHelper.CreateActionButton("In hóa đơn");
			button3.Width = 130;
			button3.Location = new Point(540, 9);
			button3.Click += BtnPrintInvoice_Click;
			panel.Controls.Add(button3);
			Button button4 = UiHelper.CreateActionButton("Xử lý đơn");
			button4.Width = 130;
			button4.Location = new Point(680, 9);
			button4.Click += BtnAdvanceOrder_Click;
			panel.Controls.Add(button4);
			Button button5 = UiHelper.CreateActionButton("Xem chứng từ");
			button5.Width = 130;
			button5.Location = new Point(820, 9);
			button5.Click += BtnViewPaymentProof_Click;
			panel.Controls.Add(button5);
			Button button6 = UiHelper.CreateActionButton("Lịch sử");
			button6.Width = 120;
			button6.Location = new Point(960, 9);
			button6.Click += BtnViewOrderHistory_Click;
			panel.Controls.Add(button6);
			Button button7 = UiHelper.CreateActionButton("Hủy đơn");
			button7.Width = 120;
			button7.Location = new Point(1090, 9);
			button7.Click += BtnCancelOrder_Click;
			panel.Controls.Add(button7);
			Button button8 = UiHelper.CreateActionButton("Theo dõi");
			button8.Width = 120;
			button8.Location = new Point(1220, 9);
			button8.Click += BtnTrackOrder_Click;
			panel.Controls.Add(button8);
		}
		else
		{
			Button button9 = UiHelper.CreateActionButton("Thanh toán / Gửi xác nhận");
			button9.Width = 210;
			button9.Location = new Point(340, 9);
			button9.Click += BtnOrderPaymentAction_Click;
			panel.Controls.Add(button9);
			Button button10 = UiHelper.CreateActionButton("Lịch sử");
			button10.Width = 120;
			button10.Location = new Point(560, 9);
			button10.Click += BtnViewOrderHistory_Click;
			panel.Controls.Add(button10);
			Button button11 = UiHelper.CreateActionButton("Hủy đơn");
			button11.Width = 120;
			button11.Location = new Point(690, 9);
			button11.Click += BtnCancelOrder_Click;
			panel.Controls.Add(button11);
			Button button12 = UiHelper.CreateActionButton("Theo dõi");
			button12.Width = 120;
			button12.Location = new Point(820, 9);
			button12.Click += BtnTrackOrder_Click;
			panel.Controls.Add(button12);
		}
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Horizontal,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		_gridOrders = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		_gridOrderDetails = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridOrders);
		UiHelper.StyleGrid(_gridOrderDetails);
		_gridOrders.SelectionChanged += GridOrders_SelectionChanged;
		split.Panel1.Controls.Add(_gridOrders);
		split.Panel2.Controls.Add(_gridOrderDetails);
		split.Layout += delegate
		{
			AdjustOrdersSplit(split);
		};
		_tabOrders.Controls.Add(split);
		_tabOrders.Controls.Add(panel);
		AdjustOrdersSplit(split);
		InitializeInvoicePrinting();
	}

	private void InitializeInvoicePrinting()
	{
		if (_invoicePrintDocument == null)
		{
			_invoicePrintDocument = new PrintDocument();
			_invoicePrintDocument.DocumentName = "HoaDonSLAND";
			_invoicePrintDocument.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(40, 40, 40, 40);
			_invoicePrintDocument.PrintPage += printDocument_PrintPage;
			_invoicePreviewDialog = new PrintPreviewDialog();
			_invoicePreviewDialog.Document = _invoicePrintDocument;
			_invoicePreviewDialog.Width = 1100;
			_invoicePreviewDialog.Height = 800;
			_invoicePreviewDialog.StartPosition = FormStartPosition.CenterParent;
		}
	}

	private void AdjustOrdersSplit(SplitContainer split)
	{
		if (split == null)
		{
			return;
		}
		int num = split.ClientSize.Height - split.SplitterWidth;
		if (num > 0)
		{
			int num2 = 320;
			int num3 = ((_gridOrderDetails == null) ? 1 : Math.Max(1, _gridOrderDetails.Rows.Count));
			int num4 = ((_gridOrderDetails == null) ? 48 : _gridOrderDetails.ColumnHeadersHeight);
			int num5 = ((_gridOrderDetails == null) ? 42 : _gridOrderDetails.RowTemplate.Height);
			int val = num4 + num3 * num5 + 8;
			val = Math.Max(82, Math.Min(150, val));
			int num6 = Math.Max(0, num - val);
			int val2 = Math.Max(num2, num - val);
			if (num6 < num2)
			{
				SetSplitterDistanceSafe(split, Math.Max(1, num / 2));
			}
			else
			{
				SetSplitterDistanceSafe(split, Math.Min(val2, num6));
			}
		}
	}

	private static void AdjustRightEditorSplit(SplitContainer split, int desiredRightWidth)
	{
		if (split == null || split.Width <= 0)
		{
			return;
		}
		int num = split.ClientSize.Width - split.SplitterWidth;
		if (num <= 0)
		{
			return;
		}
		DisableSplitMinSizeConstraints(split);
		int num2 = 1;
		int num3 = num - 1;
		if (num3 >= num2)
		{
			int num4 = Math.Max(260, num2);
			int num5 = Math.Min(desiredRightWidth, num - num4);
			int val = num - num5;
			val = Math.Max(num2, Math.Min(val, num3));
			if (split.SplitterDistance != val)
			{
				SetSplitterDistanceSafe(split, val);
			}
		}
	}

	private static void SetSplitterDistanceSafe(SplitContainer split, int distance)
	{
		if (split == null || split.IsDisposed)
		{
			return;
		}
		int num = ((split.Orientation == Orientation.Vertical) ? (split.ClientSize.Width - split.SplitterWidth) : (split.ClientSize.Height - split.SplitterWidth));
		if (num <= 0)
		{
			return;
		}
		DisableSplitMinSizeConstraints(split);
		int num2 = 1;
		int num3 = num - 1;
		if (num3 < num2)
		{
			return;
		}
		int num4 = Math.Max(num2, Math.Min(distance, num3));
		if (split.SplitterDistance == num4)
		{
			return;
		}
		try
		{
			split.SplitterDistance = num4;
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentOutOfRangeException)
		{
		}
	}

	private static void DisableSplitMinSizeConstraints(SplitContainer split)
	{
		if (split != null && !split.IsDisposed)
		{
			if (split.Panel1MinSize != 0)
			{
				split.Panel1MinSize = 0;
			}
			if (split.Panel2MinSize != 0)
			{
				split.Panel2MinSize = 0;
			}
		}
	}

	private static void BeginInvokeWhenReady(Control control, MethodInvoker action)
	{
		if (control == null || control.IsDisposed || action == null)
		{
			return;
		}
		if (control.IsHandleCreated)
		{
			try
			{
				control.BeginInvoke(action);
				return;
			}
			catch (InvalidOperationException)
			{
				if (!control.IsDisposed)
				{
					action();
				}
				return;
			}
		}
		EventHandler handler = null;
		handler = delegate
		{
			control.HandleCreated -= handler;
			BeginInvokeWhenReady(control, action);
		};
		control.HandleCreated += handler;
	}

	private void InitializeProfileTab()
	{
		_tabProfile = new TabPage("Hồ sơ");
		_mainTabs.TabPages.Add(_tabProfile);
		_tabProfile.BackColor = UiHelper.BackgroundColor;
		SplitContainer shell = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 8,
			Panel1MinSize = 0,
			Panel2MinSize = 0,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(14)
		};
		DisableSplitMinSizeConstraints(shell);
		shell.SizeChanged += delegate
		{
			AdjustRightEditorSplit(shell, 760);
		};
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Padding = new Padding(18, 16, 18, 16)
		};
		int num = 14;
		panel.Controls.Add(new Label
		{
			Text = "Thông tin tài khoản",
			Font = UiHelper.HeaderFont,
			Left = 18,
			Top = num,
			AutoSize = true
		});
		num += 42;
		panel.Controls.Add(CreateEditorLabel("Họ tên", 18, num));
		_txtProfileFullName = CreateEditorTextBox(146, num, 230);
		panel.Controls.Add(_txtProfileFullName);
		num += 34;
		panel.Controls.Add(CreateEditorLabel("Điện thoại", 18, num));
		_txtProfilePhone = CreateEditorTextBox(146, num, 230);
		panel.Controls.Add(_txtProfilePhone);
		num += 34;
		panel.Controls.Add(CreateEditorLabel("Ngày sinh", 18, num));
		_dtpProfileBirthday = new DateTimePicker
		{
			Left = 146,
			Top = num,
			Width = 230,
			Format = DateTimePickerFormat.Short
		};
		panel.Controls.Add(_dtpProfileBirthday);
		num += 34;
		panel.Controls.Add(CreateEditorLabel("Giới tính", 18, num));
		_cboProfileGender = new ComboBox
		{
			Left = 146,
			Top = num,
			Width = 230,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboProfileGender.Items.AddRange(new object[4] { "", "Nam", "Nữ", "Khác" });
		panel.Controls.Add(_cboProfileGender);
		num += 40;
		Button button = UiHelper.CreateActionButton("Lưu thông tin");
		button.Location = new Point(146, num);
		button.Click += BtnSaveProfile_Click;
		panel.Controls.Add(button);
		num += 58;
		panel.Controls.Add(new Label
		{
			Text = "Đổi mật khẩu",
			Font = new Font("Segoe UI", 12f, FontStyle.Bold),
			Left = 18,
			Top = num,
			AutoSize = true
		});
		num += 36;
		panel.Controls.Add(CreateEditorLabel("Mật khẩu hiện tại", 18, num));
		_txtCurrentPassword = CreateEditorTextBox(146, num, 230);
		_txtCurrentPassword.UseSystemPasswordChar = true;
		panel.Controls.Add(_txtCurrentPassword);
		num += 34;
		panel.Controls.Add(CreateEditorLabel("Mật khẩu mới", 18, num));
		_txtNewPassword = CreateEditorTextBox(146, num, 230);
		_txtNewPassword.UseSystemPasswordChar = true;
		panel.Controls.Add(_txtNewPassword);
		num += 40;
		Button button2 = UiHelper.CreateActionButton("Đổi mật khẩu");
		button2.Location = new Point(146, num);
		button2.Click += BtnChangePassword_Click;
		panel.Controls.Add(button2);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Padding = new Padding(16, 12, 16, 16)
		};
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 44,
			BackColor = Color.White
		};
		panel3.Controls.Add(new Label
		{
			Text = "Địa chỉ giao hàng",
			Font = UiHelper.HeaderFont,
			Left = 0,
			Top = 8,
			AutoSize = true
		});
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 42,
			BackColor = Color.White,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			Padding = new Padding(0, 2, 0, 6)
		};
		Button button3 = UiHelper.CreateActionButton("Thêm");
		button3.Width = 86;
		button3.Click += delegate
		{
			ShowAddressEditor(null);
		};
		Button button4 = UiHelper.CreateActionButton("Sửa");
		button4.Width = 76;
		button4.Click += delegate
		{
			EditSelectedAddress();
		};
		Button button5 = UiHelper.CreateActionButton("Xóa");
		button5.Width = 76;
		button5.Click += delegate
		{
			DeleteSelectedAddress();
		};
		Button button6 = UiHelper.CreateActionButton("Đặt mặc định");
		button6.Width = 126;
		button6.Click += delegate
		{
			SetSelectedAddressDefault();
		};
		flowLayoutPanel.Controls.AddRange(new Control[4] { button3, button4, button5, button6 });
		_gridUserAddresses = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridUserAddresses);
		panel2.Controls.Add(_gridUserAddresses);
		panel2.Controls.Add(flowLayoutPanel);
		panel2.Controls.Add(panel3);
		shell.Panel1.Controls.Add(panel);
		shell.Panel2.Controls.Add(panel2);
		_tabProfile.Controls.Add(shell);
		BeginInvokeWhenReady(shell, delegate
		{
			AdjustRightEditorSplit(shell, 760);
		});
	}

	private void InitializeContactReviewTab()
	{
		_tabContactReview = new TabPage("Liên hệ & Đánh giá");
		_mainTabs.TabPages.Add(_tabContactReview);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 660
		};
		panel2.Controls.Add(new Label
		{
			Text = "Gửi liên hệ",
			Font = UiHelper.HeaderFont,
			Left = 20,
			Top = 20,
			AutoSize = true
		});
		panel2.Controls.Add(CreateEditorLabel("Họ tên", 20, 80));
		_txtContactFullName = CreateEditorTextBox(140, 80);
		panel2.Controls.Add(_txtContactFullName);
		panel2.Controls.Add(CreateEditorLabel("Điện thoại", 20, 120));
		_txtContactPhone = CreateEditorTextBox(140, 120);
		panel2.Controls.Add(_txtContactPhone);
		panel2.Controls.Add(CreateEditorLabel("Nội dung", 20, 160));
		_txtContactMessage = CreateEditorTextBox(140, 160, 280, multiLine: true);
		_txtContactMessage.Height = 120;
		panel2.Controls.Add(_txtContactMessage);
		Button button = UiHelper.CreateActionButton("Gửi liên hệ");
		button.Location = new Point(140, 300);
		button.Click += BtnSendContact_Click;
		panel2.Controls.Add(button);
		panel2.Controls.Add(new Label
		{
			Text = "Gửi đánh giá",
			Font = UiHelper.HeaderFont,
			Left = 20,
			Top = 370,
			AutoSize = true
		});
		panel2.Controls.Add(CreateEditorLabel("Xếp hạng", 20, 430));
		_cboReviewRating = new ComboBox
		{
			Left = 140,
			Top = 430,
			Width = 220,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboReviewRating.Items.AddRange(new object[5] { 1, 2, 3, 4, 5 });
		_cboReviewRating.SelectedIndex = 4;
		panel2.Controls.Add(_cboReviewRating);
		panel2.Controls.Add(CreateEditorLabel("Nội dung", 20, 470));
		_txtReviewContent = CreateEditorTextBox(140, 470, 360, multiLine: true);
		_txtReviewContent.Height = 120;
		panel2.Controls.Add(_txtReviewContent);
		Button button2 = UiHelper.CreateActionButton("Gửi đánh giá");
		button2.Location = new Point(140, 610);
		button2.Click += BtnSendReview_Click;
		panel2.Controls.Add(button2);
		panel.Controls.Add(panel2);
		_tabContactReview.Controls.Add(panel);
	}

	private void InitializeAffiliateTab()
	{
		_tabAffiliate = new TabPage("Affiliate");
		_mainTabs.TabPages.Add(_tabAffiliate);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill
		};
		_lblAffiliateInfo = new Label
		{
			Left = 20,
			Top = 20,
			Width = 360,
			Height = 100,
			Text = "Bạn chưa đăng ký affiliate. Điền thông tin ngân hàng để đăng ký."
		};
		panel2.Controls.Add(_lblAffiliateInfo);
		panel2.Controls.Add(CreateEditorLabel("Ngân hàng", 20, 140));
		_txtAffiliateBankName = CreateEditorTextBox(140, 140);
		panel2.Controls.Add(_txtAffiliateBankName);
		panel2.Controls.Add(CreateEditorLabel("Số tài khoản", 20, 180));
		_txtAffiliateBankAccount = CreateEditorTextBox(140, 180);
		panel2.Controls.Add(_txtAffiliateBankAccount);
		panel2.Controls.Add(CreateEditorLabel("Chủ tài khoản", 20, 220));
		_txtAffiliateBankOwner = CreateEditorTextBox(140, 220);
		panel2.Controls.Add(_txtAffiliateBankOwner);
		Button button = UiHelper.CreateActionButton("Đăng ký CTV");
		button.Location = new Point(140, 265);
		button.Click += BtnRegisterAffiliate_Click;
		panel2.Controls.Add(button);
		panel.Controls.Add(panel2);
		_tabAffiliate.Controls.Add(panel);
	}

	private void InitializeMessagesTab()
	{
		_tabMessages = new TabPage("Tin nhắn")
		{
			BackColor = UiHelper.BackgroundColor
		};
		_mainTabs.TabPages.Add(_tabMessages);
		SplitContainer shell = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 8,
			Panel1MinSize = 0,
			Panel2MinSize = 0,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(12)
		};
		if (SessionContext.Current.IsAdmin)
		{
			DisableSplitMinSizeConstraints(shell);
			shell.SizeChanged += delegate
			{
				if (SessionContext.Current.IsAdmin)
				{
					shell.FixedPanel = FixedPanel.Panel1;
					SetSplitterDistanceSafe(shell, 380);
				}
			};
			Panel panel = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = Color.White,
				Padding = new Padding(12)
			};
			Panel panel2 = new Panel
			{
				Dock = DockStyle.Top,
				Height = 42,
				BackColor = Color.White
			};
			panel2.Controls.Add(new Label
			{
				Text = "Khách hàng",
				Left = 0,
				Top = 9,
				AutoSize = true,
				Font = new Font("Segoe UI", 11f, FontStyle.Bold),
				ForeColor = UiHelper.TextColor
			});
			Button button = UiHelper.CreateActionButton("Tải lại");
			button.Width = 84;
			button.Location = new Point(160, 5);
			button.Click += delegate
			{
				LoadMessageUsers();
			};
			panel2.Controls.Add(button);
			_gridMessageUsers = new DataGridView
			{
				Dock = DockStyle.Fill
			};
			UiHelper.StyleGrid(_gridMessageUsers);
			_gridMessageUsers.SelectionChanged += GridMessageUsers_SelectionChanged;
			panel.Controls.Add(_gridMessageUsers);
			panel.Controls.Add(panel2);
			shell.Panel1.Controls.Add(panel);
		}
		else
		{
			shell.Panel1Collapsed = true;
		}
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Padding = new Padding(12)
		};
		Panel panel4 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 42,
			BackColor = Color.White
		};
		panel4.Controls.Add(new Label
		{
			Text = "Hội thoại",
			Left = 0,
			Top = 9,
			AutoSize = true,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = UiHelper.TextColor
		});
		Button button2 = UiHelper.CreateActionButton("Tải lại");
		button2.Width = 84;
		button2.Location = new Point(120, 5);
		button2.Click += delegate
		{
			LoadConversation();
		};
		panel4.Controls.Add(button2);
				Panel panel5 = new Panel
		{
			Dock = DockStyle.Bottom,
			Height = 76,
			BackColor = Color.White,
			Padding = new Padding(12, 10, 12, 12)
		};
		Button button3 = UiHelper.CreateActionButton("Gửi");
		button3.Dock = DockStyle.Right;
		button3.Width = 92;
		button3.Click += BtnSendMessage_Click;
		Panel spacer = new Panel
		{
			Dock = DockStyle.Right,
			Width = 12,
			BackColor = Color.Transparent
		};
		_txtMessageContent = new TextBox
		{
			Dock = DockStyle.Fill,
			Multiline = true,
			Height = 54,
			ScrollBars = ScrollBars.Vertical,
			Font = UiHelper.NormalFont
		};
		panel5.Controls.Add(_txtMessageContent);
		panel5.Controls.Add(spacer);
		panel5.Controls.Add(button3);
		_gridMessages = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridMessages);
		panel3.Controls.Add(_gridMessages);
		panel3.Controls.Add(panel5);
		panel3.Controls.Add(panel4);
		shell.Panel2.Controls.Add(panel3);
		_tabMessages.Controls.Add(shell);
		BeginInvokeWhenReady(shell, delegate
		{
			if (SessionContext.Current.IsAdmin)
			{
				shell.FixedPanel = FixedPanel.Panel1;
				SetSplitterDistanceSafe(shell, 380);
			}
		});
	}

	private void InitializeSuppliersTab()
	{
		_tabSuppliers = new TabPage("Nhà cung cấp");
		_mainTabs.TabPages.Add(_tabSuppliers);
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			FixedPanel = FixedPanel.Panel2,
			SplitterWidth = 6,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			AdjustRightEditorSplit(split, 440);
		};
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 50,
			BackColor = Color.White
		};
		TextBox txtSearch = new TextBox
		{
			Left = 12,
			Top = 13,
			Width = 220
		};
		Button button = UiHelper.CreateActionButton("Tải DS");
		button.Location = new Point(245, 9);
		panel.Controls.Add(txtSearch);
		panel.Controls.Add(button);
		DataGridView grid = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(grid);
		split.Panel1.Controls.Add(grid);
		split.Panel1.Controls.Add(panel);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = Color.White,
			Padding = new Padding(12, 10, 12, 10)
		};
		int num = 18;
		TextBox txtId = CreateEditorTextBox(130, num);
		txtId.ReadOnly = true;
		panel2.Controls.Add(CreateEditorLabel("Mã", 12, num));
		panel2.Controls.Add(txtId);
		num += 35;
		TextBox txtName = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Tên NCC", 12, num));
		panel2.Controls.Add(txtName);
		num += 35;
		TextBox txtPhone = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Điện thoại", 12, num));
		panel2.Controls.Add(txtPhone);
		num += 35;
		TextBox txtEmail = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Thư điện tử", 12, num));
		panel2.Controls.Add(txtEmail);
		num += 35;
		TextBox txtAddress = CreateEditorTextBox(130, num, 260, multiLine: true);
		panel2.Controls.Add(CreateEditorLabel("Địa chỉ", 12, num));
		panel2.Controls.Add(txtAddress);
		num += 70;
		TextBox txtNote = CreateEditorTextBox(130, num, 260, multiLine: true);
		panel2.Controls.Add(CreateEditorLabel("Ghi chú", 12, num));
		panel2.Controls.Add(txtNote);
		num += 70;
		CheckBox chkActive = new CheckBox
		{
			Left = 130,
			Top = num,
			Width = 180,
			Text = "Đang hợp tác",
			Checked = true
		};
		panel2.Controls.Add(chkActive);
		num += 42;
		Action clear = delegate
		{
			txtId.Clear();
			txtName.Clear();
			txtPhone.Clear();
			txtEmail.Clear();
			txtAddress.Clear();
			txtNote.Clear();
			chkActive.Checked = true;
		};
		Action load = delegate
		{
			grid.DataSource = _supplierRepository.GetSuppliers(txtSearch.Text);
			LocalizeSupplierGrid(grid);
		};
		grid.SelectionChanged += delegate
		{
			if (grid.CurrentRow != null)
			{
				txtId.Text = Convert.ToString(grid.CurrentRow.Cells["id"].Value);
				txtName.Text = Convert.ToString(grid.CurrentRow.Cells["name"].Value);
				txtPhone.Text = Convert.ToString(grid.CurrentRow.Cells["phone"].Value);
				txtEmail.Text = Convert.ToString(grid.CurrentRow.Cells["email"].Value);
				txtAddress.Text = Convert.ToString(grid.CurrentRow.Cells["address"].Value);
				txtNote.Text = Convert.ToString(grid.CurrentRow.Cells["note"].Value);
				chkActive.Checked = Convert.ToBoolean(grid.CurrentRow.Cells["is_active"].Value);
			}
		};
		button.Click += delegate
		{
			load();
		};
		Button button2 = UiHelper.CreateActionButton("Mới");
		button2.Location = new Point(12, num);
		button2.Click += delegate
		{
			clear();
		};
		Button button3 = UiHelper.CreateActionButton("Lưu");
		button3.Location = new Point(142, num);
		button3.Click += delegate
		{
			try
			{
				_supplierRepository.Save((!string.IsNullOrWhiteSpace(txtId.Text)) ? Convert.ToInt32(txtId.Text) : 0, txtName.Text, txtPhone.Text, txtEmail.Text, txtAddress.Text, txtNote.Text, chkActive.Checked);
				MessageHelper.Info("Lưu nhà cung cấp thành công.");
				load();
			}
			catch (Exception ex)
			{
				MessageHelper.Error(ex.Message);
			}
		};
		Button button4 = UiHelper.CreateActionButton("Xóa");
		button4.Location = new Point(12, num + 45);
		button4.Click += delegate
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(txtId.Text) && MessageHelper.Confirm("Bạn có chắc muốn xóa nhà cung cấp này?") == DialogResult.Yes)
				{
					_supplierRepository.Delete(Convert.ToInt32(txtId.Text));
					MessageHelper.Info("Xóa nhà cung cấp thành công.");
					clear();
					load();
				}
			}
			catch (Exception ex)
			{
				MessageHelper.Error(ex.Message);
			}
		};
		panel2.Controls.Add(button2);
		panel2.Controls.Add(button3);
		panel2.Controls.Add(button4);
		split.Panel2.Controls.Add(panel2);
		_tabSuppliers.Controls.Add(split);
		AdjustRightEditorSplit(split, 440);
		load();
	}

	private void InitializeReportAdminTab()
	{
		_tabReports = new TabPage("Thống kê - Báo cáo");
		InitializeReportPage(_tabReports);
		_mainTabs.TabPages.Add(_tabReports);
	}

	private void InitializeVouchersAdminTab()
	{
		_tabVouchers = new TabPage("Voucher");
		InitializeVouchersAdminPage(_tabVouchers);
		_mainTabs.TabPages.Add(_tabVouchers);
	}

	private void InitializeRoleUsersAdminTab(string title, string role, out TabPage page)
	{
		page = new TabPage(title);
		_mainTabs.TabPages.Add(page);
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			AdjustRightEditorSplit(split, 360);
		};
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 50,
			BackColor = Color.White
		};
		TextBox txtSearch = new TextBox
		{
			Left = 12,
			Top = 13,
			Width = 220
		};
		Button button = UiHelper.CreateActionButton("Tải DS");
		button.Location = new Point(245, 9);
		panel.Controls.Add(txtSearch);
		panel.Controls.Add(button);
		DataGridView grid = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(grid);
		split.Panel1.Controls.Add(grid);
		split.Panel1.Controls.Add(panel);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = Color.White
		};
		int num = 18;
		TextBox txtId = CreateEditorTextBox(130, num);
		txtId.ReadOnly = true;
		panel2.Controls.Add(CreateEditorLabel("Mã", 12, num));
		panel2.Controls.Add(txtId);
		num += 35;
		TextBox txtUsername = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Tên đăng nhập", 12, num));
		panel2.Controls.Add(txtUsername);
		num += 35;
		TextBox txtEmail = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Thư điện tử", 12, num));
		panel2.Controls.Add(txtEmail);
		num += 35;
		TextBox txtPassword = CreateEditorTextBox(130, num);
		txtPassword.UseSystemPasswordChar = true;
		panel2.Controls.Add(CreateEditorLabel("Mật khẩu mới", 12, num));
		panel2.Controls.Add(txtPassword);
		num += 35;
		TextBox txtFullName = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Họ tên", 12, num));
		panel2.Controls.Add(txtFullName);
		num += 35;
		TextBox txtPhone = CreateEditorTextBox(130, num);
		panel2.Controls.Add(CreateEditorLabel("Điện thoại", 12, num));
		panel2.Controls.Add(txtPhone);
		num += 35;
		CheckBox chkLocked = new CheckBox
		{
			Left = 130,
			Top = num,
			Width = 180,
			Text = "Khóa tài khoản"
		};
		panel2.Controls.Add(chkLocked);
		num += 42;
		Action clear = delegate
		{
			txtId.Clear();
			txtUsername.Clear();
			txtEmail.Clear();
			txtPassword.Clear();
			txtFullName.Clear();
			txtPhone.Clear();
			chkLocked.Checked = false;
		};
		Action load = delegate
		{
			grid.DataSource = _userRepository.GetUsers(txtSearch.Text, role);
			LocalizeRoleUserGrid(grid);
		};
		grid.SelectionChanged += delegate
		{
			if (grid.CurrentRow != null)
			{
				txtId.Text = Convert.ToString(grid.CurrentRow.Cells["id"].Value);
				txtUsername.Text = Convert.ToString(grid.CurrentRow.Cells["username"].Value);
				txtEmail.Text = Convert.ToString(grid.CurrentRow.Cells["email"].Value);
				txtFullName.Text = Convert.ToString(grid.CurrentRow.Cells["full_name"].Value);
				txtPhone.Text = Convert.ToString(grid.CurrentRow.Cells["phone"].Value);
				chkLocked.Checked = Convert.ToBoolean(grid.CurrentRow.Cells["is_locked"].Value);
				txtPassword.Clear();
			}
		};
		grid.CellFormatting += RoleUserGrid_CellFormatting;
		button.Click += delegate
		{
			load();
		};
		Button button2 = UiHelper.CreateActionButton("Mới");
		button2.Location = new Point(12, num);
		button2.Click += delegate
		{
			clear();
		};
		Button button3 = UiHelper.CreateActionButton("Lưu");
		button3.Location = new Point(142, num);
		button3.Click += delegate
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtId.Text) && string.IsNullOrWhiteSpace(txtPassword.Text))
				{
					MessageHelper.Error("Tài khoản mới cần có mật khẩu.");
				}
				else
				{
					UserModel userModel = new UserModel
					{
						Id = ((!string.IsNullOrWhiteSpace(txtId.Text)) ? Convert.ToInt32(txtId.Text) : 0),
						Username = txtUsername.Text,
						Email = txtEmail.Text,
						Password = txtPassword.Text,
						Role = role,
						IsLocked = chkLocked.Checked,
						FullName = txtFullName.Text,
						Phone = txtPhone.Text
					};
					_userRepository.Save(userModel);
					MessageHelper.Info((userModel.Id == 0) ? "Thêm tài khoản thành công." : "Cập nhật tài khoản thành công.");
					load();
					LoadDashboard();
				}
			}
			catch (Exception ex)
			{
				MessageHelper.Error(ex.Message);
			}
		};
		panel2.Controls.Add(button2);
		panel2.Controls.Add(button3);
		split.Panel2.Controls.Add(panel2);
		page.Controls.Add(split);
		AdjustRightEditorSplit(split, 360);
		load();
	}

	private void ConfigureAdminNavigation()
	{
		if (_adminSidebar != null)
		{
			_adminSidebar.Controls.Clear();
			Panel panel = new Panel
			{
				Left = 0,
				Top = 0,
				Width = _adminSidebar.ClientSize.Width - 24,
				Height = 96,
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				BackColor = UiHelper.SidebarColor
			};
			Label label = new Label
			{
				Left = 4,
				Top = 4,
				Width = 46,
				Height = 46,
				Text = "S",
				TextAlign = ContentAlignment.MiddleCenter,
				BackColor = UiHelper.PrimaryColor,
				ForeColor = Color.FromArgb(18, 24, 44),
				Font = new Font("Segoe UI", 22f, FontStyle.Bold)
			};
			UiHelper.ApplyRoundedRegion(label, 10);
			Label value = new Label
			{
				Left = 62,
				Top = 8,
				Width = 160,
				Height = 24,
				Text = "SLAND",
				ForeColor = Color.White,
				Font = new Font("Segoe UI", 14f, FontStyle.Bold)
			};
			Label value2 = new Label
			{
				Left = 62,
				Top = 34,
				Width = 170,
				Height = 22,
				Text = "Admin Dashboard",
				ForeColor = UiHelper.MutedTextColor,
				Font = new Font("Segoe UI", 9f, FontStyle.Regular)
			};
			Label label2 = new Label
			{
				Left = 62,
				Top = 58,
				Width = 62,
				Height = 22,
				Text = "ADMIN",
				TextAlign = ContentAlignment.MiddleCenter,
				BackColor = Color.FromArgb(79, 60, 30),
				ForeColor = UiHelper.PrimaryColor,
				Font = new Font("Segoe UI", 8f, FontStyle.Bold)
			};
			UiHelper.ApplyRoundedRegion(label2, 10);
			panel.Controls.Add(label);
			panel.Controls.Add(value);
			panel.Controls.Add(value2);
			panel.Controls.Add(label2);
			_adminSidebar.Controls.Add(panel);
			int num = 112;
			Button button = CreateAdminNavButton("▣  Sản phẩm", _tabProducts, "Sản phẩm", num);
			num += 50;
			Button button2 = CreateAdminNavButton("◇  Danh mục / NCC", _tabSuppliers, "Nhà cung cấp", num);
			num += 50;
			Button button3 = CreateAdminNavButton("▦  Đơn hàng", _tabOrders, "Đơn hàng", num);
			num += 50;
			Button button4 = CreateAdminNavButton("♟  Khách hàng", _tabCustomers, "Khách hàng", num);
			num += 50;
			Button button5 = CreateAdminNavButton("♜  Nhân viên", _tabEmployees, "Nhân viên", num);
			num += 50;
			Button button6 = CreateAdminNavButton("▤  Voucher", _tabVouchers, "Voucher", num);
			num += 50;
			Button button7 = CreateAdminNavButton("★  Đánh giá / Liên hệ", _tabContactReviewsAdmin, "Liên hệ & Đánh giá", num);
			num += 50;
			Button button8 = CreateAdminNavButton("✉  Tin nhắn", _tabMessages, "Tin nhắn", num);
			num += 50;
			Button button9 = CreateAdminNavButton("▥  Báo cáo", _tabReports, "Thống kê - Báo cáo", num);
			_adminNavButtons = new Button[9] { button, button2, button3, button6, button9, button4, button5, button7, button8 };
			ShowAdminTab(_tabProducts, button, "Sản phẩm");
		}
	}

	private void AddAdminSectionLabel(string text, int top)
	{
		_adminSidebar.Controls.Add(new Label
		{
			Left = 10,
			Top = top,
			Width = 164,
			Height = 20,
			Text = text,
			ForeColor = UiHelper.MutedTextColor,
			Font = new Font("Segoe UI", 9f, FontStyle.Bold)
		});
	}

	private Button CreateAdminNavButton(string text, TabPage page, string title, int top)
	{
		Button button = new Button
		{
			Left = 0,
			Top = top,
			Width = _adminSidebar.ClientSize.Width - 24,
			Height = 42,
			Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
			Text = "  " + text,
			TextAlign = ContentAlignment.MiddleLeft,
			FlatStyle = FlatStyle.Flat,
			BackColor = UiHelper.SidebarColor,
			ForeColor = UiHelper.MutedTextColor,
			Font = new Font("Segoe UI", 10f, FontStyle.Regular),
			Tag = page
		};
		button.FlatAppearance.BorderSize = 0;
		button.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHoverColor;
		button.FlatAppearance.MouseDownBackColor = UiHelper.SidebarHoverColor;
		UiHelper.ApplyRoundedRegion(button, 8);
		button.Click += delegate
		{
			ShowAdminTab(page, button, title);
		};
		_adminSidebar.Controls.Add(button);
		return button;
	}

	private void ShowAdminTab(TabPage page, Button activeButton, string title)
	{
		if (page == null)
		{
			return;
		}
		_mainTabs.SelectedTab = page;
		if (_adminNavButtons != null)
		{
			Button[] adminNavButtons = _adminNavButtons;
			foreach (Button button in adminNavButtons)
			{
				bool flag = button == activeButton;
				button.BackColor = (flag ? UiHelper.SidebarActiveColor : UiHelper.SidebarColor);
				button.ForeColor = (flag ? Color.White : UiHelper.MutedTextColor);
				button.Font = new Font("Segoe UI", 10f, flag ? FontStyle.Bold : FontStyle.Regular);
			}
		}
	}

	private void ConfigureUserNavigation()
	{
		if (_userSidebar == null)
		{
			return;
		}
		_userSidebar.Controls.Clear();
		Panel panel = new Panel
		{
			Left = 0,
			Top = 0,
			Width = _userSidebar.ClientSize.Width - 28,
			Height = 104,
			Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
			BackColor = UiHelper.SidebarColor
		};
		Label label = new Label
		{
			Left = 4,
			Top = 4,
			Width = 46,
			Height = 46,
			Text = "S",
			TextAlign = ContentAlignment.MiddleCenter,
			BackColor = UiHelper.PrimaryColor,
			ForeColor = Color.FromArgb(18, 24, 44),
			Font = new Font("Segoe UI", 22f, FontStyle.Bold)
		};
		UiHelper.ApplyRoundedRegion(label, 10);
		Label value = new Label
		{
			Left = 62,
			Top = 8,
			Width = 130,
			Height = 24,
			Text = "SLAND",
			ForeColor = Color.White,
			Font = new Font("Segoe UI", 14f, FontStyle.Bold)
		};
		Label value2 = new Label
		{
			Left = 62,
			Top = 34,
			Width = 130,
			Height = 22,
			Text = "Khách hàng",
			ForeColor = UiHelper.MutedTextColor,
			Font = new Font("Segoe UI", 9f, FontStyle.Regular)
		};
		panel.Controls.Add(label);
		panel.Controls.Add(value);
		panel.Controls.Add(value2);
		_userSidebar.Controls.Add(panel);
		var array = new[]
		{
			new
			{
				Text = "Tài khoản",
				Icon = "◦",
				Page = _tabProfile
			},
			new
			{
				Text = "Bán hàng",
				Icon = "▦",
				Page = _tabCart
			},
			new
			{
				Text = "Sản phẩm",
				Icon = "▣",
				Page = _tabProducts
			},
			new
			{
				Text = "Đơn hàng",
				Icon = "▤",
				Page = _tabOrders
			},
			new
			{
				Text = "Liên hệ",
				Icon = "✉",
				Page = _tabContactReview
			},
			new
			{
				Text = "Tin nhắn",
				Icon = "□",
				Page = _tabMessages
			},
			new
			{
				Text = "Affiliate",
				Icon = "◇",
				Page = _tabAffiliate
			}
		};
		Button[] array2 = new Button[array.Length];
		int num = 116;
		for (int i = 0; i < array.Length; i++)
		{
			var anon = array[i];
			Button button = new Button
			{
				Left = 0,
				Top = num,
				Width = _userSidebar.ClientSize.Width - 28,
				Height = 38,
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				Text = "  " + anon.Icon + "   " + anon.Text,
				TextAlign = ContentAlignment.MiddleLeft,
				FlatStyle = FlatStyle.Flat,
				BackColor = UiHelper.SidebarColor,
				ForeColor = UiHelper.MutedTextColor,
				Font = new Font("Segoe UI", 10f, FontStyle.Regular),
				Tag = anon.Page,
				Cursor = Cursors.Hand
			};
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHoverColor;
			button.FlatAppearance.MouseDownBackColor = UiHelper.SidebarHoverColor;
			UiHelper.ApplyRoundedRegion(button, 8);
			TabPage page = anon.Page;
			button.Click += delegate
			{
				ShowUserTab(page, button);
			};
			_userSidebar.Controls.Add(button);
			array2[i] = button;
			num += 50;
		}
		_userNavButtons = array2;
		ShowUserTab(_tabProducts, array2[2]);
	}

	private void ShowUserTab(TabPage page, Button activeButton)
	{
		if (page == null)
		{
			return;
		}
		_mainTabs.SelectedTab = page;
		if (_userNavButtons != null)
		{
			Button[] userNavButtons = _userNavButtons;
			foreach (Button button in userNavButtons)
			{
				bool flag = button == activeButton;
				button.BackColor = (flag ? UiHelper.SidebarActiveColor : UiHelper.SidebarColor);
				button.ForeColor = (flag ? Color.White : UiHelper.MutedTextColor);
				button.Font = new Font("Segoe UI", 10f, flag ? FontStyle.Bold : FontStyle.Regular);
			}
		}
	}

	private void InitializeAdminTab()
	{
		if (SessionContext.Current.IsAdmin)
		{
			_tabAdmin = new TabPage("Quản trị");
			TabControl tabControl = new TabControl
			{
				Dock = DockStyle.Fill
			};
			TabPage tabPage = new TabPage("Dashboard");
			_lblDashboardOrders = CreateSummaryLabel(20, 25, "Đơn hàng: 0");
			_lblDashboardProducts = CreateSummaryLabel(20, 65, "Sản phẩm: 0");
			_lblDashboardUsers = CreateSummaryLabel(20, 105, "Người dùng: 0");
			_lblDashboardRevenue = CreateSummaryLabel(20, 145, "Doanh thu: 0");
			_lblDashboardPending = CreateSummaryLabel(20, 185, "Đơn chờ xử lý: 0");
			_lblDashboardLowStock = CreateSummaryLabel(20, 225, "Hàng sắp hết: 0");
			_lblDashboardContacts = CreateSummaryLabel(20, 265, "Liên hệ mới: 0");
			tabPage.Controls.AddRange(new Control[7] { _lblDashboardOrders, _lblDashboardProducts, _lblDashboardUsers, _lblDashboardRevenue, _lblDashboardPending, _lblDashboardLowStock, _lblDashboardContacts });
			TabPage tabPage2 = new TabPage("Người dùng");
			InitializeUsersAdminPage(tabPage2);
			TabPage tabPage3 = new TabPage("Voucher");
			InitializeVouchersAdminPage(tabPage3);
			TabPage tabPage4 = new TabPage("Liên hệ");
			InitializeContactsAdminPage(tabPage4);
			TabPage tabPage5 = new TabPage("Đánh giá");
			InitializeReviewsAdminPage(tabPage5);
			TabPage tabPage6 = new TabPage("Affiliate");
			InitializeAffiliatesAdminPage(tabPage6);
			TabPage tabPage7 = new TabPage("Báo cáo");
			InitializeReportPage(tabPage7);
			tabControl.TabPages.AddRange(new TabPage[7] { tabPage, tabPage2, tabPage3, tabPage4, tabPage5, tabPage6, tabPage7 });
			_tabAdmin.Controls.Add(tabControl);
			_mainTabs.TabPages.Add(_tabAdmin);
		}
	}

	private void InitializeUsersAdminPage(TabPage page)
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 48
		};
		_txtUserSearch = new TextBox
		{
			Left = 10,
			Top = 12,
			Width = 180
		};
		_cboUserRoleFilter = new ComboBox
		{
			Left = 200,
			Top = 12,
			Width = 120,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboUserRoleFilter.Items.AddRange(new object[3] { "Tất cả", "user", "admin" });
		_cboUserRoleFilter.SelectedIndex = 0;
		Button button = UiHelper.CreateActionButton("Tải DS");
		button.Location = new Point(330, 8);
		button.Click += delegate
		{
			LoadUsers();
		};
		panel.Controls.AddRange(new Control[3] { _txtUserSearch, _cboUserRoleFilter, button });
		page.Controls.Add(panel);
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			AdjustRightEditorSplit(split, 360);
		};
		_gridUsers = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridUsers);
		_gridUsers.SelectionChanged += GridUsers_SelectionChanged;
		split.Panel1.Controls.Add(_gridUsers);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill
		};
		int num = 15;
		panel2.Controls.Add(CreateEditorLabel("ID", 10, num));
		_txtUserId = CreateEditorTextBox(120, num);
		_txtUserId.ReadOnly = true;
		panel2.Controls.Add(_txtUserId);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Username", 10, num));
		_txtUserUsername = CreateEditorTextBox(120, num);
		panel2.Controls.Add(_txtUserUsername);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Email", 10, num));
		_txtUserEmail = CreateEditorTextBox(120, num);
		panel2.Controls.Add(_txtUserEmail);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Mật khẩu mới", 10, num));
		_txtUserPassword = CreateEditorTextBox(120, num);
		_txtUserPassword.UseSystemPasswordChar = true;
		panel2.Controls.Add(_txtUserPassword);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Vai trò", 10, num));
		_cboUserRole = new ComboBox
		{
			Left = 120,
			Top = num,
			Width = 180,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboUserRole.Items.AddRange(new object[2] { "user", "admin" });
		_cboUserRole.SelectedIndex = 0;
		panel2.Controls.Add(_cboUserRole);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Họ tên", 10, num));
		_txtUserFullName = CreateEditorTextBox(120, num);
		panel2.Controls.Add(_txtUserFullName);
		num += 35;
		panel2.Controls.Add(CreateEditorLabel("Điện thoại", 10, num));
		_txtUserPhone = CreateEditorTextBox(120, num);
		panel2.Controls.Add(_txtUserPhone);
		num += 35;
		_chkUserLocked = new CheckBox
		{
			Left = 120,
			Top = num,
			Text = "Khóa tài khoản"
		};
		panel2.Controls.Add(_chkUserLocked);
		num += 40;
		Button button2 = UiHelper.CreateActionButton("Mới");
		button2.Location = new Point(10, num);
		button2.Click += delegate
		{
			ClearUserEditor();
		};
		Button button3 = UiHelper.CreateActionButton("Lưu");
		button3.Location = new Point(140, num);
		button3.Click += BtnSaveUser_Click;
		panel2.Controls.Add(button2);
		panel2.Controls.Add(button3);
		split.Panel2.Controls.Add(panel2);
		page.Controls.Add(split);
	}

	private void InitializeVouchersAdminPage(TabPage page)
	{
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			FixedPanel = FixedPanel.Panel2,
			SplitterWidth = 6,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			AdjustRightEditorSplit(split, 420);
		};
		_gridVouchers = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridVouchers);
		_gridVouchers.SelectionChanged += GridVouchers_SelectionChanged;
		split.Panel1.Controls.Add(_gridVouchers);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = Color.White,
			Padding = new Padding(12, 10, 12, 10)
		};
		int num = 20;
		panel.Controls.Add(CreateEditorLabel("Mã", 10, num));
		_txtVoucherId = CreateEditorTextBox(130, num);
		_txtVoucherId.ReadOnly = true;
		panel.Controls.Add(_txtVoucherId);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Mã giảm giá", 10, num));
		_txtVoucherCodeAdmin = CreateEditorTextBox(130, num);
		panel.Controls.Add(_txtVoucherCodeAdmin);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Loại giảm", 10, num));
		_cboVoucherType = new ComboBox
		{
			Left = 130,
			Top = num,
			Width = 180,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_cboVoucherType.Items.AddRange(new object[2] { "fixed", "percent" });
		_cboVoucherType.SelectedIndex = 0;
		panel.Controls.Add(_cboVoucherType);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Giá trị", 10, num));
		_txtVoucherValue = CreateEditorTextBox(130, num);
		panel.Controls.Add(_txtVoucherValue);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Đơn tối thiểu", 10, num));
		_txtVoucherMinOrder = CreateEditorTextBox(130, num);
		panel.Controls.Add(_txtVoucherMinOrder);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Lượt tối đa", 10, num));
		_txtVoucherMaxUses = CreateEditorTextBox(130, num);
		panel.Controls.Add(_txtVoucherMaxUses);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Đã dùng", 10, num));
		_txtVoucherUsedCount = CreateEditorTextBox(130, num);
		panel.Controls.Add(_txtVoucherUsedCount);
		num += 35;
		panel.Controls.Add(CreateEditorLabel("Ngày hết hạn", 10, num));
		_dtpVoucherExpires = new DateTimePicker
		{
			Left = 130,
			Top = num,
			Width = 180,
			Format = DateTimePickerFormat.Short
		};
		panel.Controls.Add(_dtpVoucherExpires);
		num += 35;
		_chkVoucherActive = new CheckBox
		{
			Left = 130,
			Top = num,
			Text = "Đang hoạt động",
			Checked = true
		};
		panel.Controls.Add(_chkVoucherActive);
		num += 40;
		Button button = UiHelper.CreateActionButton("Thêm");
		button.Location = new Point(10, num);
		button.Click += delegate
		{
			ClearVoucherEditor(startCreate: true);
		};
		Button button2 = UiHelper.CreateActionButton("Lưu");
		button2.Location = new Point(140, num);
		button2.Click += BtnSaveVoucher_Click;
		panel.Controls.Add(button);
		panel.Controls.Add(button2);
		split.Panel2.Controls.Add(panel);
		page.Controls.Add(split);
		AdjustRightEditorSplit(split, 360);
		AdjustRightEditorSplit(split, 420);
	}

	private void InitializeContactsAdminPage(TabPage page)
	{
		_gridAdminContacts = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridAdminContacts);
		Button button = UiHelper.CreateActionButton("Đánh dấu xong");
		button.Location = new Point(10, 8);
		button.Click += BtnMarkContactDone_Click;
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 50
		};
		panel.Controls.Add(button);
		page.Controls.Add(_gridAdminContacts);
		page.Controls.Add(panel);
	}

	private void InitializeReviewsAdminPage(TabPage page)
	{
		_gridAdminReviews = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridAdminReviews);
		page.Controls.Add(_gridAdminReviews);
	}

	private void InitializeContactReviewsAdminTab()
	{
		_tabContactReviewsAdmin = new TabPage("Liên hệ & Đánh giá")
		{
			BackColor = UiHelper.BackgroundColor
		};
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Horizontal,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			int num = split.Height - split.SplitterWidth;
			if (num > 1)
			{
				int val = num - 1;
				int distance = Math.Min(420, val);
				SetSplitterDistanceSafe(split, distance);
			}
		};
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 54,
			BackColor = Color.White,
			Padding = new Padding(10)
		};
		Label value = new Label
		{
			Left = 12,
			Top = 16,
			Width = 260,
			Height = 24,
			Text = "Liên hệ khách hàng",
			Font = new Font("Segoe UI", 10f, FontStyle.Bold)
		};
		Button button = UiHelper.CreateActionButton("Đánh dấu đã xử lý");
		button.Location = new Point(280, 10);
		button.Width = 150;
		button.Click += BtnMarkContactDone_Click;
		panel2.Controls.Add(value);
		panel2.Controls.Add(button);
		_gridAdminContacts = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridAdminContacts);
		panel.Controls.Add(_gridAdminContacts);
		panel.Controls.Add(panel2);
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White
		};
		Panel panel4 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 46,
			BackColor = Color.White,
			Padding = new Padding(10)
		};
		Label value2 = new Label
		{
			Left = 12,
			Top = 12,
			Width = 260,
			Height = 24,
			Text = "Đánh giá khách hàng",
			Font = new Font("Segoe UI", 10f, FontStyle.Bold)
		};
		panel4.Controls.Add(value2);
		_gridAdminReviews = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridAdminReviews);
		panel3.Controls.Add(_gridAdminReviews);
		panel3.Controls.Add(panel4);
		split.Panel1.Controls.Add(panel);
		split.Panel2.Controls.Add(panel3);
		_tabContactReviewsAdmin.Controls.Add(split);
		_mainTabs.TabPages.Add(_tabContactReviewsAdmin);
	}

	private void InitializeAffiliatesAdminPage(TabPage page)
	{
		SplitContainer split = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Horizontal,
			Panel1MinSize = 0,
			Panel2MinSize = 0
		};
		split.SizeChanged += delegate
		{
			SetSplitterDistanceSafe(split, 250);
		};
		_gridAffiliates = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		_gridAdminCommissions = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridAffiliates);
		UiHelper.StyleGrid(_gridAdminCommissions);
		split.Panel1.Controls.Add(_gridAffiliates);
		split.Panel2.Controls.Add(_gridAdminCommissions);
		page.Controls.Add(split);
		SetSplitterDistanceSafe(split, 250);
	}

	private void InitializeReportPage(TabPage page)
	{
		page.BackColor = UiHelper.BackgroundColor;
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 66,
			BackColor = UiHelper.SurfaceColor,
			Padding = new Padding(14, 10, 14, 10)
		};
		panel.Controls.Add(new Label
		{
			Left = 14,
			Top = 8,
			Width = 140,
			Height = 18,
			Text = "Từ ngày",
			ForeColor = UiHelper.MutedTextColor,
			Font = UiHelper.SmallFont
		});
		panel.Controls.Add(new Label
		{
			Left = 176,
			Top = 8,
			Width = 140,
			Height = 18,
			Text = "Đến ngày",
			ForeColor = UiHelper.MutedTextColor,
			Font = UiHelper.SmallFont
		});
		_dtpReportFrom = new DateTimePicker
		{
			Left = 14,
			Top = 28,
			Width = 140,
			Format = DateTimePickerFormat.Short,
			Value = DateTime.Today.AddDays(-30.0)
		};
		_dtpReportTo = new DateTimePicker
		{
			Left = 176,
			Top = 28,
			Width = 140,
			Format = DateTimePickerFormat.Short,
			Value = DateTime.Today
		};
		Button button = UiHelper.CreateActionButton("Phân tích");
		button.Location = new Point(336, 24);
		button.Width = 126;
		button.Click += delegate
		{
			LoadReport();
		};
		panel.Controls.Add(_dtpReportFrom);
		panel.Controls.Add(_dtpReportTo);
		panel.Controls.Add(button);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 118,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(12, 12, 12, 14)
		};
		_lblReportRevenue = CreateReportSummaryLabel("Doanh thu\n0 đ", 12);
		_lblReportOrders = CreateReportSummaryLabel("Đơn hàng\n0", 260);
		_lblReportAverage = CreateReportSummaryLabel("Trung bình/đơn\n0 đ", 508);
		_lblReportBestProduct = CreateReportSummaryLabel("Sản phẩm dẫn đầu\n-", 756);
		_lblReportStockRisk = CreateReportSummaryLabel("Rủi ro tồn kho\nĐang cập nhật", 1004);
		panel2.Controls.AddRange(new Control[5] { _lblReportRevenue, _lblReportOrders, _lblReportAverage, _lblReportBestProduct, _lblReportStockRisk });
		Panel panel3 = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(12, 10, 12, 12)
		};
		Panel panel4 = CreateReportSectionPanel(360, "Xu hướng doanh thu và đơn hàng");
		_chartRevenue = new Chart
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.SurfaceColor
		};
		ChartArea chartArea = new ChartArea("RevenueArea");
		StyleReportChartArea(chartArea);
		chartArea.AxisY.Title = "Doanh thu";
		chartArea.AxisY2.Enabled = AxisEnabled.True;
		chartArea.AxisY2.Title = "Đơn hàng";
		chartArea.AxisY2.MajorGrid.Enabled = false;
		_chartRevenue.ChartAreas.Add(chartArea);
		_chartRevenue.Legends.Add(CreateReportLegend("Default"));
		_chartRevenue.Series.Add(new Series("Doanh thu")
		{
			ChartType = SeriesChartType.SplineArea,
			ChartArea = "RevenueArea",
			Color = Color.FromArgb(88, 44, 205, 159),
			BorderColor = UiHelper.AccentColor,
			BorderWidth = 3,
			XValueType = ChartValueType.Date,
			YValueType = ChartValueType.Double,
			Legend = "Default"
		});
		_chartRevenue.Series.Add(new Series("Đơn hàng")
		{
			ChartType = SeriesChartType.Line,
			ChartArea = "RevenueArea",
			Color = Color.FromArgb(255, 184, 46),
			BorderWidth = 3,
			MarkerStyle = MarkerStyle.Circle,
			MarkerSize = 7,
			YAxisType = AxisType.Secondary,
			XValueType = ChartValueType.Date,
			YValueType = ChartValueType.Int32,
			Legend = "Default"
		});
		_lblReportEmpty = new Label
		{
			Dock = DockStyle.Fill,
			Text = "Không có dữ liệu trong khoảng thời gian đã chọn.",
			TextAlign = ContentAlignment.MiddleCenter,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = UiHelper.MutedTextColor,
			BackColor = UiHelper.SurfaceColor,
			Visible = false
		};
		panel4.Controls.Add(_chartRevenue);
		panel4.Controls.Add(_lblReportEmpty);
		Panel panelInsight = CreateReportSectionPanel(180, "Nhận định nhanh");
		_lblReportInsight = new Label
		{
			Dock = DockStyle.Fill,
			Text = "Chưa có dữ liệu phân tích.",
			TextAlign = ContentAlignment.TopLeft,
			Font = new Font("Segoe UI", 10f, FontStyle.Regular),
			ForeColor = UiHelper.TextColor,
			BackColor = UiHelper.SurfaceColor,
			Padding = new Padding(2, 4, 2, 2)
		};
		panelInsight.Controls.Add(_lblReportInsight);
		Panel panel5 = CreateReportSectionPanel(360, "Top sản phẩm tạo doanh thu");
		_chartProductSales = new Chart
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.SurfaceColor
		};
		ChartArea chartArea2 = new ChartArea("ProductRevenueArea");
		StyleReportChartArea(chartArea2);
		chartArea2.AxisY.MajorGrid.Enabled = false;
		chartArea2.AxisY.Interval = 1.0;
		chartArea2.AxisX.Title = "Doanh thu";
		chartArea2.AxisX.LabelStyle.Format = "N0";
		chartArea2.AxisX.MajorGrid.LineColor = Color.FromArgb(42, 54, 92);
		_chartProductSales.ChartAreas.Add(chartArea2);
		_chartProductSales.Legends.Add(CreateReportLegend("ProductLegend"));
		_chartProductSales.Series.Add(new Series("Doanh số sản phẩm")
		{
			ChartType = SeriesChartType.Bar,
			ChartArea = "ProductRevenueArea",
			Color = Color.FromArgb(255, 184, 46),
			BorderColor = Color.FromArgb(255, 205, 92),
			BorderWidth = 1,
			IsValueShownAsLabel = false,
			Legend = "ProductLegend"
		});
		_lblProductReportEmpty = new Label
		{
			Dock = DockStyle.Fill,
			Text = "Không có dữ liệu doanh số theo sản phẩm trong khoảng thời gian đã chọn.",
			TextAlign = ContentAlignment.MiddleCenter,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = UiHelper.MutedTextColor,
			BackColor = UiHelper.SurfaceColor,
			Visible = false
		};
		panel5.Controls.Add(_chartProductSales);
		panel5.Controls.Add(_lblProductReportEmpty);
		_gridReports = new DataGridView
		{
			Dock = DockStyle.Top,
			Height = 148
		};
		UiHelper.StyleGrid(_gridReports);
		_gridProductReports = new DataGridView
		{
			Dock = DockStyle.Top,
			Height = 210
		};
		UiHelper.StyleGrid(_gridProductReports);
		Panel panel6 = CreateReportSectionPanel(260, "Cảnh báo tồn kho thấp");
		Panel panel7 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 44,
			BackColor = UiHelper.SurfaceColor
		};
		Label label = new Label
		{
			Left = 0,
			Top = 10,
			Width = 260,
			Height = 26,
			Text = "Ngưỡng cảnh báo vận hành",
			Font = new Font("Segoe UI", 10f, FontStyle.Bold),
			ForeColor = UiHelper.MutedTextColor
		};
		Label label2 = new Label
		{
			Left = 278,
			Top = 12,
			Width = 92,
			Height = 22,
			Text = "Tồn tối đa",
			ForeColor = UiHelper.TextColor
		};
		_nudLowStockThreshold = new NumericUpDown
		{
			Left = 374,
			Top = 9,
			Width = 72,
			Minimum = 0m,
			Maximum = 9999m,
			Value = 5m
		};
		Button button2 = UiHelper.CreateActionButton("Lọc tồn kho");
		button2.Location = new Point(462, 5);
		button2.Width = 120;
		button2.Click += delegate
		{
			LoadLowStockProducts();
		};
		panel7.Controls.AddRange(new Control[4] { label, label2, _nudLowStockThreshold, button2 });
		_gridLowStockProducts = new DataGridView
		{
			Dock = DockStyle.Fill
		};
		UiHelper.StyleGrid(_gridLowStockProducts);
		_lblLowStockEmpty = new Label
		{
			Dock = DockStyle.Fill,
			Text = "Không có sản phẩm nào dưới ngưỡng tồn kho đã chọn.",
			TextAlign = ContentAlignment.MiddleCenter,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = UiHelper.MutedTextColor,
			BackColor = UiHelper.SurfaceColor,
			Visible = false
		};
		panel6.Controls.Add(_gridLowStockProducts);
		panel6.Controls.Add(_lblLowStockEmpty);
		panel6.Controls.Add(panel7);
		panel3.Controls.Add(panel6);
		panel3.Controls.Add(_gridProductReports);
		panel3.Controls.Add(panel5);
		panel3.Controls.Add(_gridReports);
		panel3.Controls.Add(panelInsight);
		panel3.Controls.Add(panel4);
		page.Controls.Add(panel3);
		page.Controls.Add(panel2);
		page.Controls.Add(panel);
	}

	private void MainForm_Load(object sender, EventArgs e)
	{
		LoadCategories();
		LoadProducts();
		LoadOrders();
		if (SessionContext.Current.IsAdmin)
		{
			LoadVouchers();
			LoadAdminContacts();
			LoadAdminReviews();
			LoadReport();
			LoadLowStockProducts();
			LoadMessageUsers();
		}
		else
		{
			FillCheckoutFromSession();
			LoadCart();
			LoadProfile();
			LoadUserAddresses();
			LoadAffiliateInfo();
			LoadConversation();
		}
	}

	private void LoadCategories()
	{
		DataTable categories = _lookupRepository.GetCategories();
		DataTable dataTable = categories.Copy();
		DataRow dataRow = dataTable.NewRow();
		dataRow["id"] = 0;
		dataRow["name"] = "Tất cả";
		dataTable.Rows.InsertAt(dataRow, 0);
		_cboProductCategoryFilter.DataSource = dataTable;
		_cboProductCategoryFilter.DisplayMember = "name";
		_cboProductCategoryFilter.ValueMember = "id";
		if (_cboProductCategoryEdit != null)
		{
			_cboProductCategoryEdit.DataSource = categories;
			_cboProductCategoryEdit.DisplayMember = "name";
			_cboProductCategoryEdit.ValueMember = "id";
		}
	}

	private void LoadProducts()
	{
		string text = _txtProductKeyword.Text.Trim();
		int? categoryId = ((Convert.ToInt32(_cboProductCategoryFilter.SelectedValue) == 0) ? ((int?)null) : new int?(Convert.ToInt32(_cboProductCategoryFilter.SelectedValue)));
		string selectedPriceRangeCode = GetSelectedPriceRangeCode();
		string selectedSortCode = GetSelectedSortCode();
		DataTable products = _productRepository.GetProducts(text, categoryId, selectedPriceRangeCode, selectedSortCode);
		if (!string.IsNullOrWhiteSpace(text) && products.Rows.Count == 0 && (categoryId.HasValue || selectedPriceRangeCode != "Tất cả"))
		{
			products = _productRepository.GetProducts(text, null, "Tất cả", selectedSortCode);
		}
		_productTable = products;
		_gridProducts.DataSource = products;
		PopulateProductCards(products);
		_lblProductsEmpty.Visible = products.Rows.Count == 0;
		_flowProducts.Visible = products.Rows.Count > 0;
		_lblProductCount.Text = $"Tìm thấy {products.Rows.Count} sản phẩm";
		ToggleAdminProductControls();
		int num = _selectedProductId;
		if (products.Rows.Count == 0)
		{
			_selectedProductId = 0;
			if (_txtProductId != null)
			{
				ClearProductEditor();
			}
		}
		else if (SessionContext.Current.IsAdmin)
		{
			if (num <= 0 || products.Select("id = " + num).Length == 0)
			{
				num = Convert.ToInt32(products.Rows[0]["id"]);
			}
			SelectProductById(num);
		}
		else if (_txtProductId == null)
		{
			_selectedProductId = ((num > 0 && products.Select("id = " + num).Length != 0) ? num : 0);
			HighlightSelectedProductCard();
		}
		else
		{
			if (num <= 0 || products.Select("id = " + num).Length == 0)
			{
				num = Convert.ToInt32(products.Rows[0]["id"]);
			}
			SelectProductById(num);
		}
	}

	private string GetSelectedPriceRangeCode()
	{
		return _cboPriceRange.SelectedIndex switch
		{
			1 => "duoi-2-trieu",
			2 => "2-den-5-trieu",
			3 => "5-den-10-trieu",
			4 => "tren-10-trieu",
			_ => "Tất cả",
		};
	}

	private string GetSelectedSortCode()
	{
		return _cboSort.SelectedIndex switch
		{
			1 => "price_asc",
			2 => "price_desc",
			3 => "name_asc",
			_ => string.Empty,
		};
	}

	private void PopulateProductCards(DataTable table)
	{
		if (_flowProducts == null)
		{
			return;
		}
		_flowProducts.SuspendLayout();
		foreach (Control control in _flowProducts.Controls)
		{
			control.Dispose();
		}
		_flowProducts.Controls.Clear();
		foreach (DataRow row in table.Rows)
		{
			_flowProducts.Controls.Add(CreateProductCard(row));
		}
		RefreshProductCardLayout();
		_flowProducts.ResumeLayout();
		HighlightSelectedProductCard();
	}

	private Control CreateProductCard(DataRow row)
	{
		Panel panel = new Panel
		{
			Width = GetProductCardWidth(),
			Height = 370,
			Margin = new Padding(9, 0, 9, 18),
			BackColor = Color.White,
			BorderStyle = BorderStyle.FixedSingle,
			Cursor = Cursors.Hand,
			Tag = row
		};
		PictureBox pictureBox = new PictureBox
		{
			Left = 0,
			Top = 0,
			Width = panel.Width,
			Height = 190,
			SizeMode = PictureBoxSizeMode.Zoom,
			BackColor = Color.FromArgb(248, 248, 248),
			Image = TryLoadProductImage(Convert.ToString(row["image_url"])),
			Cursor = Cursors.Hand,
			Tag = row
		};
		pictureBox.Click += ProductCard_Click;
		Label label = new Label
		{
			Left = 14,
			Top = 204,
			Width = panel.Width - 28,
			Height = 34,
			Font = new Font("Segoe UI", 10f, FontStyle.Bold),
			Text = Convert.ToString(row["name"]),
			Cursor = Cursors.Hand,
			Tag = row,
			AutoEllipsis = true
		};
		label.Click += ProductCard_Click;
		Label label2 = new Label
		{
			Left = 14,
			Top = 246,
			Width = panel.Width - 28,
			Height = 22,
			ForeColor = Color.DimGray,
			Text = Convert.ToString(row["category_name"]),
			Cursor = Cursors.Hand,
			Tag = row
		};
		label2.Click += ProductCard_Click;
		Label value = new Label
		{
			Left = 14,
			Top = 274,
			Width = panel.Width - 28,
			Height = 28,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = Color.FromArgb(211, 47, 47),
			Text = string.Format("{0:N0} đ", row["price"])
		};
		decimal num = ((row["old_price"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["old_price"]));
		Label value2 = new Label
		{
			Left = 14,
			Top = 302,
			Width = panel.Width - 28,
			Height = 20,
			Font = new Font("Segoe UI", 9f, FontStyle.Strikeout),
			ForeColor = Color.Gray,
			Visible = (num > 0m),
			Text = ((num > 0m) ? $"{num:N0} đ" : string.Empty)
		};
		Button button = UiHelper.CreateActionButton("Thêm vào giỏ");
		button.Width = 126;
		button.Height = 36;
		button.Left = Math.Max(14, panel.Width - button.Width - 14);
		button.Top = 330;
		button.Visible = !SessionContext.Current.IsAdmin;
		button.Click += delegate
		{
			AddProductToCart(row, 1);
		};
		panel.Click += ProductCard_Click;
		panel.Controls.Add(pictureBox);
		panel.Controls.Add(label);
		panel.Controls.Add(label2);
		panel.Controls.Add(value);
		panel.Controls.Add(value2);
		panel.Controls.Add(button);
		return panel;
	}

	private int GetProductCardWidth()
	{
		if (_flowProducts == null)
		{
			return 270;
		}
		int num = _flowProducts.ClientSize.Width - _flowProducts.Padding.Left - _flowProducts.Padding.Right - SystemInformation.VerticalScrollBarWidth - 6;
		if (num <= 0)
		{
			return 270;
		}
		int num2 = (SessionContext.Current.IsAdmin ? 220 : 250);
		int val = (SessionContext.Current.IsAdmin ? int.MaxValue : 340);
		int num3 = Math.Max(1, num / (num2 + 18));
		int val2 = num / num3 - 18;
		val2 = Math.Max(num2, val2);
		return Math.Min(val, val2);
	}

	private void RefreshProductCardLayout()
	{
		if (_flowProducts == null || _flowProducts.Controls.Count == 0)
		{
			return;
		}
		int productCardWidth = GetProductCardWidth();
		foreach (Control control3 in _flowProducts.Controls)
		{
			if (!(control3 is Panel panel))
			{
				continue;
			}
			panel.Width = productCardWidth;
			panel.Margin = new Padding(9, 0, 9, 18);
			foreach (Control control4 in panel.Controls)
			{
				if (control4 is PictureBox pictureBox)
				{
					pictureBox.Width = panel.Width;
				}
				else if (control4 is Button button)
				{
					button.Left = Math.Max(14, panel.Width - button.Width - 14);
				}
				else if (control4 is Label { Left: 14 } label)
				{
					label.Width = panel.Width - 28;
				}
			}
		}
	}

	private void ProductCard_Click(object sender, EventArgs e)
	{
		DataRow productRowFromControl = GetProductRowFromControl(sender as Control);
		if (productRowFromControl != null)
		{
			SelectProductRow(productRowFromControl, openDetails: true);
		}
	}

	private DataRow GetProductRowFromControl(Control control)
	{
		while (control != null)
		{
			if (control.Tag is DataRow result)
			{
				return result;
			}
			control = control.Parent;
		}
		return null;
	}

	private void SelectProductById(int productId)
	{
		if (_productTable != null && _productTable.Rows.Count != 0)
		{
			DataRow[] array = _productTable.Select("id = " + productId);
			if (array.Length != 0)
			{
				SelectProductRow(array[0]);
			}
		}
	}

	private void SelectProductRow(DataRow row, bool openDetails = false)
	{
		if (row == null)
		{
			return;
		}
		_selectedProductId = Convert.ToInt32(row["id"]);
		if (SessionContext.Current.IsAdmin)
		{
			FillProductEditor(row);
			HighlightSelectedProductCard();
			UpdateAdminProductControls();
			return;
		}
		if (_txtProductId == null)
		{
			if (openDetails)
			{
				ShowProductDetails(row);
			}
		}
		else
		{
			FillProductEditor(row);
		}
		HighlightSelectedProductCard();
	}

	private void FillProductEditor(DataRow row)
	{
		if (row != null && _txtProductId != null)
		{
			_txtProductId.Text = Convert.ToString(row["id"]);
			_txtProductName.Text = Convert.ToString(row["name"]);
			_txtProductDescription.Text = Convert.ToString(row["description"]);
			_txtProductPrice.Text = Convert.ToString(row["price"]);
			_txtProductOldPrice.Text = Convert.ToString(row["old_price"]);
			_txtProductImage.Text = Convert.ToString(row["image_url"]);
			_txtProductMaterial.Text = Convert.ToString(row["material"]);
			_txtProductDimensions.Text = Convert.ToString(row["dimensions"]);
			_txtProductWarranty.Text = Convert.ToString(row["warranty"]);
			_txtProductQuantity.Text = Convert.ToString(row["quantity"]);
			if (_cboProductCategoryEdit != null && _cboProductCategoryEdit.Items.Count > 0 && row["category_id"] != DBNull.Value)
			{
				_cboProductCategoryEdit.SelectedValue = Convert.ToInt32(row["category_id"]);
			}
			LoadProductImagePreview(_txtProductImage.Text);
		}
	}

	private DataRow GetSelectedProductRow()
	{
		if (_productTable == null || _selectedProductId <= 0)
		{
			return null;
		}
		DataRow[] array = _productTable.Select("id = " + _selectedProductId);
		return (array.Length != 0) ? array[0] : null;
	}

	private void ShowProductDetails(DataRow row)
	{
		Form detailForm = new Form();
		try
		{
			detailForm.Text = "Chi tiết sản phẩm";
			detailForm.StartPosition = FormStartPosition.CenterParent;
			detailForm.FormBorderStyle = FormBorderStyle.FixedDialog;
			detailForm.MaximizeBox = false;
			detailForm.MinimizeBox = false;
			detailForm.ClientSize = new Size(760, 520);
			detailForm.BackColor = Color.White;
			detailForm.Font = UiHelper.NormalFont;
			Panel panel = new Panel
			{
				Left = 20,
				Top = 20,
				Width = 720,
				Height = 240
			};
			PictureBox value = new PictureBox
			{
				Left = 0,
				Top = 0,
				Width = 300,
				Height = 230,
				BorderStyle = BorderStyle.FixedSingle,
				SizeMode = PictureBoxSizeMode.Zoom,
				BackColor = Color.WhiteSmoke,
				Image = TryLoadProductImage(Convert.ToString(row["image_url"]))
			};
			panel.Controls.Add(value);
			Panel panel2 = new Panel
			{
				Left = 330,
				Top = 0,
				Width = 380,
				Height = 230
			};
			int num = 0;
			panel2.Controls.Add(new Label
			{
				Left = 0,
				Top = num,
				Width = 370,
				Height = 36,
				Text = Convert.ToString(row["name"]),
				Font = new Font("Segoe UI", 13f, FontStyle.Bold)
			});
			num += 46;
			panel2.Controls.Add(CreateDetailLabel("Mã", Convert.ToString(row["id"]), num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Danh mục", Convert.ToString(row["category_name"]), num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Giá", string.Format("{0:N0} đ", row["price"]), num));
			num += 30;
			decimal num2 = ((row["old_price"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["old_price"]));
			panel2.Controls.Add(CreateDetailLabel("Giá cũ", (num2 > 0m) ? $"{num2:N0} đ" : "-", num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Chất liệu", Convert.ToString(row["material"]), num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Kích thước", Convert.ToString(row["dimensions"]), num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Bảo hành", Convert.ToString(row["warranty"]), num));
			num += 30;
			panel2.Controls.Add(CreateDetailLabel("Số lượng", Convert.ToString(row["quantity"]), num));
			panel.Controls.Add(panel2);
			detailForm.Controls.Add(panel);
			detailForm.Controls.Add(new Label
			{
				Left = 20,
				Top = 272,
				AutoSize = true,
				Text = "Mô tả",
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			});
			TextBox value2 = new TextBox
			{
				Left = 20,
				Top = 296,
				Width = 720,
				Height = 136,
				Multiline = true,
				ReadOnly = true,
				ScrollBars = ScrollBars.Vertical,
				BackColor = Color.White,
				Text = Convert.ToString(row["description"])
			};
			detailForm.Controls.Add(value2);
			if (!SessionContext.Current.IsAdmin)
			{
				detailForm.Controls.Add(new Label
				{
					Left = 20,
					Top = 452,
					AutoSize = true,
					Text = "Số lượng mua",
					Font = new Font("Segoe UI", 9f, FontStyle.Bold)
				});
				NumericUpDown nudQuantity = new NumericUpDown
				{
					Left = 122,
					Top = 448,
					Width = 90,
					Minimum = 1m,
					Maximum = 999m,
					Value = 1m
				};
				detailForm.Controls.Add(nudQuantity);
				Button button = UiHelper.CreateActionButton("Thêm vào giỏ");
				button.Left = 456;
				button.Top = 446;
				button.Click += delegate
				{
					AddProductToCart(row, Convert.ToInt32(nudQuantity.Value));
					detailForm.Close();
				};
				detailForm.Controls.Add(button);
			}
			Button button2 = UiHelper.CreateActionButton("Đóng");
			button2.Left = 620;
			button2.Top = 446;
			button2.Click += delegate
			{
				detailForm.Close();
			};
			detailForm.Controls.Add(button2);
			detailForm.ShowDialog(this);
		}
		finally
		{
			if (detailForm != null)
			{
				((IDisposable)detailForm).Dispose();
			}
		}
	}

	private void BtnAddProductAdmin_Click(object sender, EventArgs e)
	{
		ShowAdminProductEditor();
	}

	private void BtnEditProductAdmin_Click(object sender, EventArgs e)
	{
		DataRow selectedProductRow = GetSelectedProductRow();
		if (selectedProductRow == null)
		{
			MessageHelper.Error("Hãy chọn sản phẩm cần sửa.");
		}
		else
		{
			ShowAdminProductEditor(selectedProductRow);
		}
	}

	private void BtnDeleteProductAdmin_Click(object sender, EventArgs e)
	{
		DataRow selectedProductRow = GetSelectedProductRow();
		if (selectedProductRow == null)
		{
			MessageHelper.Error("Hãy chọn sản phẩm cần xóa.");
		}
		else if (MessageHelper.Confirm("Bạn có chắc muốn xóa sản phẩm này?") == DialogResult.Yes)
		{
			try
			{
				_productRepository.Delete(Convert.ToInt32(selectedProductRow["id"]));
				_selectedProductId = 0;
				LoadProducts();
				MessageHelper.Info("Xóa sản phẩm thành công.");
			}
			catch (Exception ex)
			{
				MessageHelper.Error(ex.Message);
			}
		}
	}

	private void ShowAdminProductEditor(DataRow row = null)
	{
		Form editorForm = new Form();
		try
		{
			editorForm.Text = ((row == null) ? "Thêm sản phẩm" : "Sửa sản phẩm");
			editorForm.StartPosition = FormStartPosition.CenterParent;
			editorForm.FormBorderStyle = FormBorderStyle.FixedDialog;
			editorForm.MaximizeBox = false;
			editorForm.MinimizeBox = false;
			editorForm.ClientSize = new Size(560, 560);
			editorForm.BackColor = Color.White;
			editorForm.Font = UiHelper.NormalFont;
			Panel panel = new Panel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(22, 20, 22, 18),
				BackColor = Color.White
			};
			editorForm.Controls.Add(panel);
			Label value = new Label
			{
				AutoSize = true,
				Text = ((row == null) ? "Thêm sản phẩm mới" : "Cập nhật sản phẩm"),
				Font = new Font("Segoe UI", 13f, FontStyle.Bold),
				Left = 22,
				Top = 16
			};
			panel.Controls.Add(value);
			DataTable categories = _lookupRepository.GetCategories();
			int num = 22;
			int num2 = 150;
			int num3 = 360;
			int num4 = 64;
			TextBox txtName = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Tên sản phẩm", num, num4));
			panel.Controls.Add(txtName);
			num4 += 38;
			TextBox txtPrice = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Giá", num, num4));
			panel.Controls.Add(txtPrice);
			num4 += 38;
			TextBox txtOldPrice = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Giá cũ", num, num4));
			panel.Controls.Add(txtOldPrice);
			num4 += 38;
			ComboBox cboCategory = new ComboBox
			{
				Left = num2,
				Top = num4,
				Width = num3,
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			cboCategory.DataSource = categories;
			cboCategory.DisplayMember = "name";
			cboCategory.ValueMember = "id";
			panel.Controls.Add(CreateEditorLabel("Danh mục", num, num4));
			panel.Controls.Add(cboCategory);
			num4 += 38;
			TextBox txtQuantity = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Số lượng", num, num4));
			panel.Controls.Add(txtQuantity);
			num4 += 38;
			TextBox txtImage = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Ảnh", num, num4));
			panel.Controls.Add(txtImage);
			num4 += 38;
			TextBox txtMaterial = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Chất liệu", num, num4));
			panel.Controls.Add(txtMaterial);
			num4 += 38;
			TextBox txtDimensions = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Kích thước", num, num4));
			panel.Controls.Add(txtDimensions);
			num4 += 38;
			TextBox txtWarranty = CreateEditorTextBox(num2, num4, num3);
			panel.Controls.Add(CreateEditorLabel("Bảo hành", num, num4));
			panel.Controls.Add(txtWarranty);
			num4 += 38;
			TextBox txtDescription = CreateEditorTextBox(num2, num4, num3, multiLine: true);
			txtDescription.Height = 82;
			panel.Controls.Add(CreateEditorLabel("Mô tả", num, num4));
			panel.Controls.Add(txtDescription);
			num4 += 100;
			if (row != null)
			{
				txtName.Text = Convert.ToString(row["name"]);
				txtPrice.Text = Convert.ToDecimal(row["price"]).ToString("0.##");
				txtOldPrice.Text = ((row["old_price"] == DBNull.Value) ? string.Empty : Convert.ToDecimal(row["old_price"]).ToString("0.##"));
				txtQuantity.Text = Convert.ToString(row["quantity"]);
				txtImage.Text = Convert.ToString(row["image_url"]);
				txtMaterial.Text = Convert.ToString(row["material"]);
				txtDimensions.Text = Convert.ToString(row["dimensions"]);
				txtWarranty.Text = Convert.ToString(row["warranty"]);
				txtDescription.Text = Convert.ToString(row["description"]);
				if (row["category_id"] != DBNull.Value)
				{
					cboCategory.SelectedValue = Convert.ToInt32(row["category_id"]);
				}
			}
			else
			{
				txtQuantity.Text = "1";
				txtOldPrice.Text = string.Empty;
			}
			Button button = UiHelper.CreateActionButton((row == null) ? "Thêm sản phẩm" : "Lưu thay đổi");
			button.Location = new Point(num2, num4 + 6);
			button.Size = new Size(140, 36);
			button.Click += delegate
			{
				decimal result = default(decimal);
				decimal result2;
				if (string.IsNullOrWhiteSpace(txtName.Text))
				{
					MessageHelper.Error("Tên sản phẩm không được để trống.");
				}
				else if (!decimal.TryParse(txtPrice.Text.Trim(), out result2) || result2 < 0m)
				{
					MessageHelper.Error("Giá sản phẩm không hợp lệ.");
				}
				else if (!string.IsNullOrWhiteSpace(txtOldPrice.Text) && (!decimal.TryParse(txtOldPrice.Text.Trim(), out result) || result < 0m))
				{
					MessageHelper.Error("Giá cũ không hợp lệ.");
				}
				else
				{
					if (string.IsNullOrWhiteSpace(txtOldPrice.Text))
					{
						result = default(decimal);
					}
					if (int.TryParse(txtQuantity.Text.Trim(), out var result3) && result3 >= 0)
					{
						try
						{
							ProductModel productModel = new ProductModel
							{
								Id = ((row != null) ? Convert.ToInt32(row["id"]) : 0),
								Name = txtName.Text.Trim(),
								Description = txtDescription.Text.Trim(),
								Price = result2,
								OldPrice = result,
								ImageUrl = txtImage.Text.Trim(),
								CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
								Material = txtMaterial.Text.Trim(),
								Dimensions = txtDimensions.Text.Trim(),
								Warranty = txtWarranty.Text.Trim(),
								Quantity = result3
							};
							_productRepository.Save(productModel);
							if (productModel.Id > 0)
							{
								_selectedProductId = productModel.Id;
							}
							LoadProducts();
							LoadLowStockProducts();
							LoadDashboard();
							MessageHelper.Info((productModel.Id == 0) ? "Thêm sản phẩm thành công." : "Cập nhật sản phẩm thành công.");
							editorForm.Close();
							return;
						}
						catch (Exception ex)
						{
							MessageHelper.Error(ex.Message);
							return;
						}
					}
					MessageHelper.Error("Số lượng không hợp lệ.");
				}
			};
			Button button2 = UiHelper.CreateActionButton("Hủy");
			button2.Location = new Point(num2 + 152, num4 + 6);
			button2.Size = new Size(92, 36);
			button2.Click += delegate
			{
				editorForm.Close();
			};
			panel.Controls.Add(button);
			panel.Controls.Add(button2);
			editorForm.ShowDialog(this);
		}
		finally
		{
			if (editorForm != null)
			{
				((IDisposable)editorForm).Dispose();
			}
		}
	}

	private void HighlightSelectedProductCard()
	{
		if (_flowProducts == null)
		{
			return;
		}
		foreach (Control control in _flowProducts.Controls)
		{
			if (control is Panel panel)
			{
				bool flag = panel.Tag is DataRow dataRow && Convert.ToInt32(dataRow["id"]) == _selectedProductId;
				panel.BackColor = (flag ? Color.FromArgb(232, 245, 233) : Color.White);
				panel.BorderStyle = ((!flag) ? BorderStyle.FixedSingle : BorderStyle.Fixed3D);
			}
		}
		UpdateAdminProductControls();
	}

	private void ToggleAdminProductControls()
	{
		UpdateAdminProductControls();
	}

	private void UpdateAdminProductControls()
	{
		if (_btnEditProductAdmin != null && _btnDeleteProductAdmin != null)
		{
			bool enabled = GetSelectedProductRow() != null;
			_btnEditProductAdmin.Enabled = enabled;
			_btnDeleteProductAdmin.Enabled = enabled;
		}
	}

	private void FillCheckoutFromSession()
	{
		UserSession user = SessionContext.Current.User;
		_txtCheckoutFullName.Text = user.FullName;
		_txtCheckoutPhone.Text = user.Phone;
		DataRow defaultAddress = _userAddressRepository.GetDefaultAddress(user.Id);
		if (defaultAddress != null)
		{
			_txtCheckoutFullName.Text = DbHelper.ToText(defaultAddress["full_name"]);
			_txtCheckoutPhone.Text = DbHelper.ToText(defaultAddress["phone"]);
			_txtCheckoutAddress.Text = FormatFullAddress(defaultAddress);
		}
	}

	private void LoadCart()
	{
		_gridCart.DataSource = BuildCartDisplayTable(SessionContext.Current.CartTable);
		LocalizeCartGrid(_gridCart);
		UpdateCartTotals();
	}

	private void UpdateCartTotals()
	{
		decimal cartSubtotal = SessionContext.Current.GetCartSubtotal();
		decimal paymentMethodDiscount = GetPaymentMethodDiscount(cartSubtotal);
		decimal num = _appliedDiscount + paymentMethodDiscount;
		decimal num2 = cartSubtotal - num;
		if (num2 < 0m)
		{
			num2 = default(decimal);
		}
		_lblCartSubtotal.Text = $"Tạm tính: {cartSubtotal:N0} đ";
		_lblCartDiscount.Text = ((paymentMethodDiscount > 0m) ? $"Giảm giá: {num:N0} đ (gồm 5% thanh toán)" : $"Giảm giá: {num:N0} đ");
		_lblCartFinal.Text = $"Thành tiền: {num2:N0} đ";
		UpdatePaymentQrPanel();
	}

	private decimal GetPaymentMethodDiscount(decimal subtotal)
	{
		if (_cboPaymentMethod == null)
		{
			return 0m;
		}
		string text = Convert.ToString(_cboPaymentMethod.SelectedValue);
		if (text != "bank_transfer" && text != "momo")
		{
			return 0m;
		}
		decimal num = subtotal - _appliedDiscount;
		if (num < 0m)
		{
			num = default(decimal);
		}
		return Math.Round(num * 5m / 100m, 0);
	}

	private decimal GetTotalCheckoutDiscount()
	{
		decimal cartSubtotal = SessionContext.Current.GetCartSubtotal();
		return _appliedDiscount + GetPaymentMethodDiscount(cartSubtotal);
	}

	private decimal GetFinalCheckoutTotal()
	{
		decimal num = SessionContext.Current.GetCartSubtotal() - GetTotalCheckoutDiscount();
		return (num < 0m) ? 0m : num;
	}

	private void UpdatePaymentQrPanel()
	{
		if (_paymentQrPanel != null && _cboPaymentMethod != null)
		{
			string text = Convert.ToString(_cboPaymentMethod.SelectedValue);
			bool flag = text == "bank_transfer" || text == "momo";
			_paymentQrPanel.Visible = flag;
			if (flag)
			{
				decimal finalCheckoutTotal = GetFinalCheckoutTotal();
				string text2 = ((text == "momo") ? "Ví MoMo" : "Chuyển khoản ngân hàng");
				string imagePath = ((text == "momo") ? ResolveImageRootPath("stk_momo.jpg") : ResolveImageRootPath("stk_mb.jpg"));
				_lblPaymentQrTitle.Text = "Quét mã " + text2;
				_lblPaymentQrNote.Text = $"Số tiền: {finalCheckoutTotal:N0} đ\nNội dung: {SessionContext.Current.User.Username}";
				Image image = _picPaymentQr.Image;
				_picPaymentQr.Image = LoadPaymentQrImage(imagePath, 200, 200);
				image?.Dispose();
			}
		}
	}

	private static Image LoadPaymentQrImage(string imagePath, int width, int height)
	{
		if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
		{
			return CreatePlaceholderImage(width, height, "Không tìm thấy\nmã QR");
		}
		try
		{
			using FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using Image original = Image.FromStream(stream);
			return new Bitmap(original);
		}
		catch
		{
			return CreatePlaceholderImage(width, height, "Ảnh QR lỗi");
		}
	}

	private void ShowLargePaymentQr()
	{
		if (_picPaymentQr == null || _picPaymentQr.Image == null || !_paymentQrPanel.Visible)
		{
			return;
		}
		Form qrForm = new Form();
		try
		{
			qrForm.Text = _lblPaymentQrTitle.Text;
			qrForm.StartPosition = FormStartPosition.CenterParent;
			qrForm.FormBorderStyle = FormBorderStyle.FixedDialog;
			qrForm.MaximizeBox = false;
			qrForm.MinimizeBox = false;
			qrForm.ClientSize = new Size(560, 660);
			qrForm.BackColor = Color.White;
			qrForm.Font = UiHelper.NormalFont;
			Label value = new Label
			{
				Left = 20,
				Top = 18,
				Width = 520,
				Height = 30,
				Text = _lblPaymentQrTitle.Text,
				TextAlign = ContentAlignment.MiddleCenter,
				Font = new Font("Segoe UI", 13f, FontStyle.Bold)
			};
			PictureBox value2 = new PictureBox
			{
				Left = 50,
				Top = 62,
				Width = 460,
				Height = 460,
				BackColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				SizeMode = PictureBoxSizeMode.Zoom,
				Image = new Bitmap(_picPaymentQr.Image)
			};
			Label value3 = new Label
			{
				Left = 40,
				Top = 540,
				Width = 480,
				Height = 52,
				Text = _lblPaymentQrNote.Text,
				TextAlign = ContentAlignment.MiddleCenter,
				ForeColor = Color.DimGray
			};
			Button button = UiHelper.CreateActionButton("Đóng");
			button.Left = 220;
			button.Top = 606;
			button.Click += delegate
			{
				qrForm.Close();
			};
			qrForm.Controls.Add(value);
			qrForm.Controls.Add(value2);
			qrForm.Controls.Add(value3);
			qrForm.Controls.Add(button);
			qrForm.ShowDialog(this);
		}
		finally
		{
			if (qrForm != null)
			{
				((IDisposable)qrForm).Dispose();
			}
		}
	}

	private static Image CreatePaymentQrImage(string content, int size)
	{
		int num = 29;
		int num2 = 3;
		int num3 = num + num2 * 2;
		int num4 = Math.Max(4, size / num3);
		int num5 = num3 * num4;
		Bitmap bitmap = new Bitmap(num5, num5);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.White);
			DrawQrFinder(graphics, num2, num2, num4);
			DrawQrFinder(graphics, num2 + num - 7, num2, num4);
			DrawQrFinder(graphics, num2, num2 + num - 7, num4);
			int num6 = 17;
			string text = content ?? string.Empty;
			foreach (char c in text)
			{
				num6 = num6 * 31 + c;
			}
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					if (!IsInsideFinder(k, j, 0, 0) && !IsInsideFinder(k, j, num - 7, 0) && !IsInsideFinder(k, j, 0, num - 7))
					{
						int num7 = num6 + j * 97 + k * 57 + j * k * 13;
						if ((num7 & 7) == 0 || num7 % 11 == 0 || (j + k + num6) % 9 == 0)
						{
							graphics.FillRectangle(Brushes.Black, (k + num2) * num4, (j + num2) * num4, num4, num4);
						}
					}
				}
			}
		}
		return bitmap;
	}

	private static void DrawQrFinder(Graphics graphics, int x, int y, int cellSize)
	{
		graphics.FillRectangle(Brushes.Black, x * cellSize, y * cellSize, 7 * cellSize, 7 * cellSize);
		graphics.FillRectangle(Brushes.White, (x + 1) * cellSize, (y + 1) * cellSize, 5 * cellSize, 5 * cellSize);
		graphics.FillRectangle(Brushes.Black, (x + 2) * cellSize, (y + 2) * cellSize, 3 * cellSize, 3 * cellSize);
	}

	private static bool IsInsideFinder(int col, int row, int finderX, int finderY)
	{
		return col >= finderX && col < finderX + 7 && row >= finderY && row < finderY + 7;
	}

	private void LoadOrders()
	{
		_gridOrders.DataSource = _orderRepository.GetOrders(SessionContext.Current.User.Id, SessionContext.Current.IsAdmin, Convert.ToString(_cboOrderStatus.SelectedItem));
		LocalizeOrdersGrid(_gridOrders);
		if (_gridOrders.Rows.Count > 0)
		{
			LoadOrderDetailsFromSelection();
		}
	}

	private void LoadOrderDetailsFromSelection()
	{
		if (_gridOrders.CurrentRow != null)
		{
			int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["id"].Value);
			_gridOrderDetails.DataSource = _orderRepository.GetOrderDetails(orderId);
			LocalizeOrderDetailsGrid(_gridOrderDetails);
			SplitContainer split = ((_gridOrderDetails.Parent == null) ? null : (_gridOrderDetails.Parent.Parent as SplitContainer));
			AdjustOrdersSplit(split);
		}
	}

	private int GetSelectedOrderId()
	{
		if (_gridOrders == null || _gridOrders.CurrentRow == null)
		{
			return 0;
		}
		return Convert.ToInt32(_gridOrders.CurrentRow.Cells["id"].Value);
	}

	private void ShowOrderHistory(int orderId)
	{
		DataTable orderStatusHistory = _orderRepository.GetOrderStatusHistory(orderId, SessionContext.Current.User.Id, SessionContext.Current.IsAdmin);
		using Form form = new Form();
		form.Text = "Lịch sử đơn hàng #" + orderId;
		form.StartPosition = FormStartPosition.CenterParent;
		form.ClientSize = new Size(760, 420);
		form.BackColor = UiHelper.BackgroundColor;
		DataGridView dataGridView = new DataGridView
		{
			Dock = DockStyle.Fill,
			DataSource = orderStatusHistory
		};
		UiHelper.StyleGrid(dataGridView);
		LocalizeOrderHistoryGrid(dataGridView);
		form.Controls.Add(dataGridView);
		form.ShowDialog(this);
	}

	private void ShowOrderTracking(int orderId)
	{
		DataGridViewRow currentRow = _gridOrders.CurrentRow;
		DataTable orderDetails = _orderRepository.GetOrderDetails(orderId);
		DataTable orderStatusHistory = _orderRepository.GetOrderStatusHistory(orderId, SessionContext.Current.User.Id, SessionContext.Current.IsAdmin);
		using Form form = new Form();
		form.Text = "Theo dõi đơn hàng #" + orderId;
		form.StartPosition = FormStartPosition.CenterParent;
		form.ClientSize = new Size(980, 680);
		form.MinimumSize = new Size(900, 600);
		form.BackColor = UiHelper.BackgroundColor;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 3,
			Padding = new Padding(16),
			BackColor = UiHelper.BackgroundColor
		};
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 178f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
		Panel control = CreateOrderTrackingSummary(currentRow);
		DataGridView dataGridView = new DataGridView
		{
			Dock = DockStyle.Fill,
			DataSource = orderDetails
		};
		UiHelper.StyleGrid(dataGridView);
		LocalizeOrderDetailsGrid(dataGridView);
		DataGridView dataGridView2 = new DataGridView
		{
			Dock = DockStyle.Fill,
			DataSource = orderStatusHistory
		};
		UiHelper.StyleGrid(dataGridView2);
		LocalizeOrderHistoryGrid(dataGridView2);
		tableLayoutPanel.Controls.Add(control, 0, 0);
		tableLayoutPanel.Controls.Add(CreateTrackingSection("Sản phẩm trong đơn", dataGridView), 0, 1);
		tableLayoutPanel.Controls.Add(CreateTrackingSection("Lịch sử xử lý", dataGridView2), 0, 2);
		form.Controls.Add(tableLayoutPanel);
		form.ShowDialog(this);
	}

	private Panel CreateOrderTrackingSummary(DataGridViewRow orderRow)
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.White,
			Padding = new Padding(16)
		};
		string text = Convert.ToString(orderRow.Cells["id"].Value);
		string text2 = SafeText(Convert.ToString(orderRow.Cells["status"].Value));
		string text3 = SafeText(Convert.ToString(orderRow.Cells["payment_status"].Value));
		string text4 = FormatPaymentMethod(Convert.ToString(orderRow.Cells["payment_method"].Value));
		decimal value = ((orderRow.Cells["total_money"].Value == DBNull.Value) ? 0m : Convert.ToDecimal(orderRow.Cells["total_money"].Value));
		string value2 = FormatDateCell(orderRow.Cells["created_at"].Value, "dd/MM/yyyy HH:mm");
		string value3 = FormatDateCell(orderRow.Cells["estimated_delivery"].Value, "dd/MM/yyyy");
		Label value4 = new Label
		{
			Text = "Đơn hàng #" + text + " - " + text2,
			Dock = DockStyle.Top,
			Height = 34,
			Font = new Font("Segoe UI", 14f, FontStyle.Bold),
			ForeColor = Color.FromArgb(18, 24, 44)
		};
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 4,
			Padding = new Padding(0, 6, 0, 0)
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		for (int i = 0; i < 4; i++)
		{
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
		}
		AddTrackingInfo(tableLayoutPanel, "Người nhận", SafeText(Convert.ToString(orderRow.Cells["fullname"].Value)), 0, 0);
		AddTrackingInfo(tableLayoutPanel, "Điện thoại", SafeText(Convert.ToString(orderRow.Cells["phone"].Value)), 1, 0);
		AddTrackingInfo(tableLayoutPanel, "Thanh toán", text4 + " - " + text3, 0, 1);
		AddTrackingInfo(tableLayoutPanel, "Tổng tiền", FormatCurrency(value), 1, 1);
		AddTrackingInfo(tableLayoutPanel, "Ngày tạo", value2, 0, 2);
		AddTrackingInfo(tableLayoutPanel, "Dự kiến giao", value3, 1, 2);
		AddTrackingInfo(tableLayoutPanel, "Địa chỉ", SafeText(Convert.ToString(orderRow.Cells["address"].Value)), 0, 3, 2);
		panel.Controls.Add(tableLayoutPanel);
		panel.Controls.Add(value4);
		return panel;
	}

	private static Panel CreateTrackingSection(string title, Control content)
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = UiHelper.BackgroundColor,
			Padding = new Padding(0, 12, 0, 0)
		};
		Label value = new Label
		{
			Text = title,
			Dock = DockStyle.Top,
			Height = 28,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			ForeColor = UiHelper.TextColor
		};
		panel.Controls.Add(content);
		panel.Controls.Add(value);
		return panel;
	}

	private static void AddTrackingInfo(TableLayoutPanel grid, string label, string value, int column, int row, int columnSpan = 1)
	{
		Label control = new Label
		{
			Text = label + ": " + value,
			Dock = DockStyle.Fill,
			AutoEllipsis = true,
			Font = UiHelper.NormalFont,
			ForeColor = Color.FromArgb(30, 41, 59),
			TextAlign = ContentAlignment.MiddleLeft
		};
		grid.Controls.Add(control, column, row);
		if (columnSpan > 1)
		{
			grid.SetColumnSpan(control, columnSpan);
		}
	}

	private static string FormatDateCell(object value, string format)
	{
		if (value == null || value == DBNull.Value)
		{
			return "-";
		}
		return Convert.ToDateTime(value).ToString(format);
	}

	private static string FormatFullAddress(DataRow row)
	{
		if (row == null)
		{
			return string.Empty;
		}
		return string.Join(", ", DbHelper.ToText(row["address_line"]), DbHelper.ToText(row["ward"]), DbHelper.ToText(row["district"]), DbHelper.ToText(row["province"])).Trim(' ', ',');
	}

	private InvoicePrintData LoadInvoiceData()
	{
		if (_gridOrders == null || _gridOrders.CurrentRow == null)
		{
			MessageHelper.Error("Vui lòng chọn đơn hàng để in hóa đơn!");
			return null;
		}
		DataGridViewRow currentRow = _gridOrders.CurrentRow;
		int orderId = Convert.ToInt32(currentRow.Cells["id"].Value);
		DataTable dataTable = _gridOrderDetails.DataSource as DataTable;
		if (dataTable == null || dataTable.Rows.Count == 0)
		{
			dataTable = _orderRepository.GetOrderDetails(orderId);
		}
		if (dataTable == null || dataTable.Rows.Count == 0)
		{
			MessageHelper.Error("Đơn hàng không có chi tiết để in hóa đơn!");
			return null;
		}
		InvoicePrintItem[] array = new InvoicePrintItem[dataTable.Rows.Count];
		decimal num = default(decimal);
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.Rows[i];
			decimal num2 = ((dataRow["line_total"] == DBNull.Value) ? 0m : Convert.ToDecimal(dataRow["line_total"]));
			num += num2;
			array[i] = new InvoicePrintItem
			{
				ProductName = Convert.ToString(dataRow["product_name"]),
				Quantity = ((dataRow["quantity"] != DBNull.Value) ? Convert.ToInt32(dataRow["quantity"]) : 0),
				UnitPrice = ((dataRow["price"] == DBNull.Value) ? 0m : Convert.ToDecimal(dataRow["price"])),
				LineTotal = num2
			};
		}
		decimal num3 = ((currentRow.Cells["discount_amount"].Value == DBNull.Value) ? 0m : Convert.ToDecimal(currentRow.Cells["discount_amount"].Value));
		decimal num4 = ((currentRow.Cells["total_money"].Value == DBNull.Value) ? 0m : Convert.ToDecimal(currentRow.Cells["total_money"].Value));
		if (num <= 0m)
		{
			num = num4 + num3;
		}
		return new InvoicePrintData
		{
			OrderId = orderId,
			Username = Convert.ToString(currentRow.Cells["username"].Value),
			CustomerName = Convert.ToString(currentRow.Cells["username"].Value),
			ReceiverName = Convert.ToString(currentRow.Cells["fullname"].Value),
			Phone = Convert.ToString(currentRow.Cells["phone"].Value),
			Address = Convert.ToString(currentRow.Cells["address"].Value),
			OrderDate = ((currentRow.Cells["created_at"].Value == DBNull.Value) ? DateTime.Now : Convert.ToDateTime(currentRow.Cells["created_at"].Value)),
			PaymentMethod = Convert.ToString(currentRow.Cells["payment_method"].Value),
			PaymentStatus = Convert.ToString(currentRow.Cells["payment_status"].Value),
			OrderStatus = Convert.ToString(currentRow.Cells["status"].Value),
			DiscountAmount = num3,
			FinalTotal = num4,
			Subtotal = num,
			DetailTable = dataTable,
			Items = array
		};
	}

	private void PrintInvoice()
	{
		_invoiceData = LoadInvoiceData();
		if (_invoiceData != null)
		{
			_invoicePrintItemIndex = 0;
			_invoicePreviewDialog.Document = _invoicePrintDocument;
			_invoicePreviewDialog.ShowDialog(this);
		}
	}

	private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
	{
		if (_invoiceData == null)
		{
			e.HasMorePages = false;
			return;
		}
		Graphics g = e.Graphics;
		Rectangle marginBounds = e.MarginBounds;
		int y = marginBounds.Top;
		using (Font font = new Font("Segoe UI", 18f, FontStyle.Bold))
		{
			Font sectionFont = new Font("Segoe UI", 10f, FontStyle.Bold);
			try
			{
				using Font font2 = new Font("Segoe UI", 10f, FontStyle.Regular);
				using Font font3 = new Font("Segoe UI", 9f, FontStyle.Regular);
				SolidBrush tableHeaderBrush = new SolidBrush(Color.FromArgb(235, 240, 245));
				try
				{
					Pen linePen = new Pen(Color.Gray);
					try
					{
						string s = "HÓA ĐƠN BÁN HÀNG";
						SizeF sizeF = g.MeasureString(s, font);
						g.DrawString(s, font, Brushes.Black, (float)marginBounds.Left + ((float)marginBounds.Width - sizeF.Width) / 2f, y);
						y += 38;
						g.DrawString("SLAND Desktop", sectionFont, Brushes.Black, marginBounds.Left, y);
						y += 22;
						g.DrawString("Địa chỉ: SLAND Showroom", font2, Brushes.Black, marginBounds.Left, y);
						y += 18;
						g.DrawString("Hotline: Liên hệ cửa hàng", font2, Brushes.Black, marginBounds.Left, y);
						y += 26;
						g.DrawString("Thông tin khách hàng", sectionFont, Brushes.Black, marginBounds.Left, y);
						y += 22;
						g.DrawString("Mã đơn: " + _invoiceData.OrderId, font2, Brushes.Black, marginBounds.Left, y);
						g.DrawString("Ngày đặt: " + _invoiceData.OrderDate.ToString("dd/MM/yyyy HH:mm"), font2, Brushes.Black, marginBounds.Left + 360, y);
						y += 18;
						g.DrawString("Tên đăng nhập: " + SafeText(_invoiceData.Username), font2, Brushes.Black, marginBounds.Left, y);
						g.DrawString("Thanh toán: " + FormatPaymentMethod(_invoiceData.PaymentMethod), font2, Brushes.Black, marginBounds.Left + 360, y);
						y += 18;
						g.DrawString("Người nhận: " + SafeText(_invoiceData.ReceiverName), font2, Brushes.Black, marginBounds.Left, y);
						g.DrawString("TT thanh toán: " + SafeText(_invoiceData.PaymentStatus), font2, Brushes.Black, marginBounds.Left + 360, y);
						y += 18;
						g.DrawString("Điện thoại: " + SafeText(_invoiceData.Phone), font2, Brushes.Black, marginBounds.Left, y);
						g.DrawString("Trạng thái đơn: " + SafeText(_invoiceData.OrderStatus), font2, Brushes.Black, marginBounds.Left + 360, y);
						y += 18;
						g.DrawString("Địa chỉ: " + SafeText(_invoiceData.Address), font2, Brushes.Black, new RectangleF(marginBounds.Left, y, marginBounds.Width, 36f));
						y += 36;
						int colStt = 45;
						int colName = 300;
						int colQty = 80;
						int colPrice = 130;
						int colTotal = marginBounds.Width - colStt - colName - colQty - colPrice;
						int rowHeight = 26;
						int tableLeft = marginBounds.Left;
						int tableWidth = marginBounds.Width;
						Action action = delegate
						{
							Rectangle rect = new Rectangle(tableLeft, y, tableWidth, rowHeight);
							g.FillRectangle(tableHeaderBrush, rect);
							g.DrawRectangle(linePen, rect);
							DrawTableCell(g, "STT", sectionFont, tableLeft, y, colStt, rowHeight, StringAlignment.Center);
							DrawTableCell(g, "Tên sản phẩm", sectionFont, tableLeft + colStt, y, colName, rowHeight, StringAlignment.Near);
							DrawTableCell(g, "Số lượng", sectionFont, tableLeft + colStt + colName, y, colQty, rowHeight, StringAlignment.Center);
							DrawTableCell(g, "Đơn giá", sectionFont, tableLeft + colStt + colName + colQty, y, colPrice, rowHeight, StringAlignment.Far);
							DrawTableCell(g, "Thành tiền", sectionFont, tableLeft + colStt + colName + colQty + colPrice, y, colTotal, rowHeight, StringAlignment.Far);
							y += rowHeight;
						};
						action();
						while (_invoicePrintItemIndex < _invoiceData.Items.Length)
						{
							if (y + rowHeight + 120 > marginBounds.Bottom)
							{
								e.HasMorePages = true;
								return;
							}
							InvoicePrintItem invoicePrintItem = _invoiceData.Items[_invoicePrintItemIndex];
							g.DrawRectangle(linePen, tableLeft, y, tableWidth, rowHeight);
							DrawTableCell(g, (_invoicePrintItemIndex + 1).ToString(), font2, tableLeft, y, colStt, rowHeight, StringAlignment.Center);
							DrawTableCell(g, SafeText(invoicePrintItem.ProductName), font2, tableLeft + colStt, y, colName, rowHeight, StringAlignment.Near);
							DrawTableCell(g, invoicePrintItem.Quantity.ToString(), font2, tableLeft + colStt + colName, y, colQty, rowHeight, StringAlignment.Center);
							DrawTableCell(g, FormatCurrency(invoicePrintItem.UnitPrice), font2, tableLeft + colStt + colName + colQty, y, colPrice, rowHeight, StringAlignment.Far);
							DrawTableCell(g, FormatCurrency(invoicePrintItem.LineTotal), font2, tableLeft + colStt + colName + colQty + colPrice, y, colTotal, rowHeight, StringAlignment.Far);
							y += rowHeight;
							_invoicePrintItemIndex++;
						}
						y += 16;
						int num = 140;
						int num2 = 160;
						int num3 = marginBounds.Right - num2;
						int num4 = num3 - num - 12;
						int num5 = 22;
						DrawTableCell(g, "Tổng tiền:", sectionFont, num4, y, num, num5, StringAlignment.Near);
						DrawTableCell(g, FormatCurrency(_invoiceData.Subtotal), sectionFont, num3, y, num2, num5, StringAlignment.Far);
						y += num5;
						DrawTableCell(g, "Giảm giá:", sectionFont, num4, y, num, num5, StringAlignment.Near);
						DrawTableCell(g, FormatCurrency(_invoiceData.DiscountAmount), sectionFont, num3, y, num2, num5, StringAlignment.Far);
						y += num5;
						DrawTableCell(g, "Tổng thanh toán:", sectionFont, num4, y, num, num5, StringAlignment.Near);
						DrawTableCell(g, FormatCurrency(_invoiceData.FinalTotal), sectionFont, num3, y, num2, num5, StringAlignment.Far);
						y += 32;
						g.DrawString("Ngày in hóa đơn: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), font3, Brushes.Black, marginBounds.Left, y);
						y += 50;
						g.DrawString("Chữ ký khách hàng", sectionFont, Brushes.Black, marginBounds.Left + 40, y);
						g.DrawString("Chữ ký nhân viên", sectionFont, Brushes.Black, marginBounds.Right - 180, y);
					}
					finally
					{
						if (linePen != null)
						{
							((IDisposable)linePen).Dispose();
						}
					}
				}
				finally
				{
					if (tableHeaderBrush != null)
					{
						((IDisposable)tableHeaderBrush).Dispose();
					}
				}
			}
			finally
			{
				if (sectionFont != null)
				{
					((IDisposable)sectionFont).Dispose();
				}
			}
		}
		e.HasMorePages = false;
		_invoicePrintItemIndex = 0;
	}

	private void LoadProfile()
	{
		DataTable dataTable = DbHelper.GetDataTable("SELECT TOP 1 full_name, phone, birthday, gender FROM users WHERE id = @id", new SqlParameter("@id", SessionContext.Current.User.Id));
		if (dataTable.Rows.Count != 0)
		{
			DataRow dataRow = dataTable.Rows[0];
			_txtProfileFullName.Text = DbHelper.ToText(dataRow["full_name"]);
			_txtProfilePhone.Text = DbHelper.ToText(dataRow["phone"]);
			if (dataRow["birthday"] != DBNull.Value)
			{
				_dtpProfileBirthday.Value = Convert.ToDateTime(dataRow["birthday"]);
			}
			_cboProfileGender.Text = DbHelper.ToText(dataRow["gender"]);
		}
	}

	private void LoadUserAddresses()
	{
		if (_gridUserAddresses != null && !_gridUserAddresses.IsDisposed)
		{
			_gridUserAddresses.DataSource = _userAddressRepository.GetAddresses(SessionContext.Current.User.Id);
			LocalizeUserAddressGrid(_gridUserAddresses);
			StretchGridColumns(_gridUserAddresses);
		}
	}

	private void LoadMessageUsers()
	{
		if (SessionContext.Current.IsAdmin && _gridMessageUsers != null && !_gridMessageUsers.IsDisposed)
		{
			_gridMessageUsers.DataSource = _messageRepository.GetAdminConversations(SessionContext.Current.User.Id);
			LocalizeMessageUsersGrid(_gridMessageUsers);
			StretchGridColumns(_gridMessageUsers);
			if (_gridMessageUsers.Rows.Count > 0)
			{
				GridMessageUsers_SelectionChanged(_gridMessageUsers, EventArgs.Empty);
			}
		}
	}

	private void LoadConversation()
	{
		if (_gridMessages == null || _gridMessages.IsDisposed)
		{
			return;
		}
		int conversationUserId = GetConversationUserId();
		if (conversationUserId <= 0)
		{
			_gridMessages.DataSource = null;
			return;
		}
		_gridMessages.DataSource = _messageRepository.GetConversation(SessionContext.Current.User.Id, conversationUserId);
		LocalizeMessagesGrid(_gridMessages);
		StretchGridColumns(_gridMessages);
		if (_gridMessages.Rows.Count > 0)
		{
			_gridMessages.FirstDisplayedScrollingRowIndex = _gridMessages.Rows.Count - 1;
		}
	}

	private void LoadAffiliateInfo()
	{
		DataRow affiliateByUserId = _affiliateRepository.GetAffiliateByUserId(SessionContext.Current.User.Id);
		if (affiliateByUserId == null)
		{
			_lblAffiliateInfo.Text = "Bạn chưa đăng ký affiliate. Điền thông tin ngân hàng để đăng ký.";
			return;
		}
		int num = Convert.ToInt32(affiliateByUserId["id"]);
		_lblAffiliateInfo.Text = string.Format("Mã giới thiệu: {0}\nTrạng thái: {1}\nSố dư: {2:N0}", affiliateByUserId["ref_code"], affiliateByUserId["status"], affiliateByUserId["balance"]);
	}

	private void LoadDashboard()
	{
		if (_lblDashboardOrders != null)
		{
			DashboardSummary summary = _dashboardRepository.GetSummary();
			_lblDashboardOrders.Text = "Đơn hàng: " + summary.OrdersCount;
			_lblDashboardProducts.Text = "Sản phẩm: " + summary.ProductsCount;
			_lblDashboardUsers.Text = "Người dùng: " + summary.UsersCount;
			_lblDashboardRevenue.Text = $"Doanh thu: {summary.RevenueTotal:N0}";
			_lblDashboardPending.Text = "Đơn chờ xử lý: " + summary.PendingOrders;
			_lblDashboardLowStock.Text = "Hàng sắp hết: " + summary.LowStockProducts;
			_lblDashboardContacts.Text = "Liên hệ mới: " + summary.NewContacts;
		}
	}

	private void LoadLowStockProducts()
	{
		if (_gridLowStockProducts != null && !_gridLowStockProducts.IsDisposed)
		{
			int threshold = ((_nudLowStockThreshold == null) ? 5 : Convert.ToInt32(_nudLowStockThreshold.Value));
			DataTable lowStockProducts = _productRepository.GetLowStockProducts(threshold);
			_gridLowStockProducts.DataSource = lowStockProducts;
			UpdateStockRiskSummary(lowStockProducts, threshold);
			LocalizeLowStockGrid(_gridLowStockProducts);
			StretchGridColumns(_gridLowStockProducts);
			if (_lblLowStockEmpty != null)
			{
				_lblLowStockEmpty.Visible = lowStockProducts.Rows.Count == 0;
				_gridLowStockProducts.Visible = lowStockProducts.Rows.Count > 0;
			}
		}
	}

	private void LoadUsers()
	{
		_gridUsers.DataSource = _userRepository.GetUsers(_txtUserSearch.Text, Convert.ToString(_cboUserRoleFilter.SelectedItem));
	}

	private void LoadVouchers(string selectedCode = null)
	{
		if (_gridVouchers == null || _gridVouchers.IsDisposed)
		{
			return;
		}
		_suppressVoucherSelection = true;
		_gridVouchers.DataSource = _voucherRepository.GetVouchers();
		BeginInvokeWhenReady(_gridVouchers, delegate
		{
			if (_gridVouchers != null && !_gridVouchers.IsDisposed)
			{
				LocalizeVoucherGrid(_gridVouchers);
				_suppressVoucherSelection = false;
				SelectVoucherByCode(selectedCode);
				if (string.IsNullOrWhiteSpace(selectedCode) && _gridVouchers.CurrentRow != null)
				{
					GridVouchers_SelectionChanged(_gridVouchers, EventArgs.Empty);
				}
			}
		});
	}

	private void LoadAdminContacts()
	{
		if (_gridAdminContacts == null || _gridAdminContacts.IsDisposed)
		{
			return;
		}
		DataTable contacts = _contactRepository.GetContacts();
		foreach (DataRow row in contacts.Rows)
		{
			string a = Convert.ToString(row["status"]);
			if (string.Equals(a, "new", StringComparison.OrdinalIgnoreCase))
			{
				row["status"] = "Mới";
			}
			else if (string.Equals(a, "done", StringComparison.OrdinalIgnoreCase))
			{
				row["status"] = "Đã xử lý";
			}
		}
		_gridAdminContacts.DataSource = contacts;
		LocalizeContactGrid(_gridAdminContacts);
		StretchGridColumns(_gridAdminContacts);
	}

	private void LoadAdminReviews()
	{
		if (_gridAdminReviews != null && !_gridAdminReviews.IsDisposed)
		{
			_gridAdminReviews.DataSource = _reviewRepository.GetReviews();
			LocalizeReviewGrid(_gridAdminReviews);
			StretchGridColumns(_gridAdminReviews);
		}
	}

	private void LoadAdminAffiliates()
	{
		_gridAffiliates.DataSource = _affiliateRepository.GetAffiliates();
		_gridAdminCommissions.DataSource = _affiliateRepository.GetCommissions();
	}

	private void LocalizeContactGrid(DataGridView grid)
	{
		if (grid != null)
		{
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "full_name", "Họ tên");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "message", "Nội dung liên hệ");
			SetGridHeader(grid, "created_at", "Ngày gửi");
			SetGridHeader(grid, "status", "Trạng thái");
			SetGridColumnWidth(grid, "id", 70);
			SetGridColumnWidth(grid, "full_name", 180);
			SetGridColumnWidth(grid, "phone", 130);
			SetGridColumnWidth(grid, "message", 520);
			SetGridColumnWidth(grid, "created_at", 150);
			SetGridColumnWidth(grid, "status", 120);
			SetGridColumnFormat(grid, "created_at", "dd/MM/yyyy HH:mm");
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}
	}

	private void LocalizeReviewGrid(DataGridView grid)
	{
		if (grid != null)
		{
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "username", "Tên đăng nhập");
			SetGridHeader(grid, "full_name", "Họ tên");
			SetGridHeader(grid, "content", "Nội dung đánh giá");
			SetGridHeader(grid, "rating", "Xếp hạng");
			SetGridHeader(grid, "created_at", "Ngày gửi");
			SetGridColumnWidth(grid, "id", 70);
			SetGridColumnWidth(grid, "username", 150);
			SetGridColumnWidth(grid, "full_name", 180);
			SetGridColumnWidth(grid, "content", 560);
			SetGridColumnWidth(grid, "rating", 90);
			SetGridColumnWidth(grid, "created_at", 150);
			SetGridColumnFormat(grid, "created_at", "dd/MM/yyyy HH:mm");
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}
	}

	private void LocalizeVoucherGrid(DataGridView grid)
	{
		if (grid != null)
		{
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "code", "Mã giảm giá");
			SetGridHeader(grid, "discount_type", "Loại giảm");
			SetGridHeader(grid, "discount_value", "Giá trị");
			SetGridHeader(grid, "min_order", "Đơn tối thiểu");
			SetGridHeader(grid, "max_uses", "Lượt tối đa");
			SetGridHeader(grid, "used_count", "Đã dùng");
			SetGridHeader(grid, "expires_at", "Ngày hết hạn");
			SetGridHeader(grid, "is_active", "Kích hoạt");
			SetGridHeader(grid, "created_at", "Ngày tạo");
			SetGridColumnWidth(grid, "id", 60);
			SetGridColumnWidth(grid, "code", 150);
			SetGridColumnWidth(grid, "discount_type", 110);
			SetGridColumnWidth(grid, "discount_value", 110);
			SetGridColumnWidth(grid, "min_order", 120);
			SetGridColumnWidth(grid, "max_uses", 95);
			SetGridColumnWidth(grid, "used_count", 90);
			SetGridColumnWidth(grid, "expires_at", 110);
			SetGridColumnWidth(grid, "is_active", 85);
			SetGridColumnWidth(grid, "created_at", 125);
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
		}
	}

	private void LoadReport()
	{
		DateTime value = _dtpReportFrom.Value;
		DateTime value2 = _dtpReportTo.Value;
		if (value2.Date < value.Date)
		{
			MessageHelper.Error("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
			return;
		}
		DataTable revenueReport = _dashboardRepository.GetRevenueReport(value, value2);
		DataTable productSalesReport = _dashboardRepository.GetProductSalesReport(value, value2);
		int periodDays = Math.Max(1, (value2.Date - value.Date).Days + 1);
		DateTime previousTo = value.Date.AddDays(-1.0);
		DateTime previousFrom = previousTo.AddDays(1 - periodDays);
		DataTable previousRevenueReport = _dashboardRepository.GetRevenueReport(previousFrom, previousTo);
		_gridReports.DataSource = revenueReport;
		_gridProductReports.DataSource = productSalesReport;
		LocalizeReportGrid(_gridReports);
		LocalizeProductReportGrid(_gridProductReports);
		StretchGridColumns(_gridReports);
		StretchGridColumns(_gridProductReports);
		UpdateExecutiveReportSummary(revenueReport, previousRevenueReport, productSalesReport, value.Date, value2.Date);
		UpdateReportChart(revenueReport);
		UpdateProductReportChart(productSalesReport);
	}

	private void UpdateReportChart(DataTable table)
	{
		if (_chartRevenue == null)
		{
			return;
		}
		Series series = _chartRevenue.Series["Doanh thu"];
		Series series2 = _chartRevenue.Series["Đơn hàng"];
		series.Points.Clear();
		series2.Points.Clear();
		foreach (DataRow row in table.Rows)
		{
			DateTime dateTime = Convert.ToDateTime(row["report_date"]);
			int num3 = Convert.ToInt32(row["total_orders"]);
			decimal num4 = ((row["revenue"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["revenue"]));
			series.Points.AddXY(dateTime, (double)num4);
			series2.Points.AddXY(dateTime, num3);
		}
		bool flag = table.Rows.Count > 0;
		_chartRevenue.Visible = flag;
		_lblReportEmpty.Visible = !flag;
		if (flag)
		{
			ChartArea chartArea = _chartRevenue.ChartAreas["RevenueArea"];
			chartArea.AxisX.LabelStyle.Format = "dd/MM";
			chartArea.AxisX.Interval = 1.0;
			chartArea.RecalculateAxesScale();
		}
	}

	private void UpdateProductReportChart(DataTable table)
	{
		if (_chartProductSales == null)
		{
			return;
		}
		Series series = _chartProductSales.Series["Doanh số sản phẩm"];
		series.Points.Clear();
		foreach (DataRow row in table.Rows)
		{
			string text = DbHelper.ToText(row["product_name"]);
			if (text.Length > 30)
			{
				text = text.Substring(0, 30) + "...";
			}
			decimal num = ((row["total_revenue"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["total_revenue"]));
			int num2 = DbHelper.ToInt(row["total_quantity"]);
			int index = series.Points.AddXY(text, (double)num);
			series.Points[index].ToolTip = string.Format("{0}\nDoanh thu: {1:N0} đ\nSố lượng: {2}", DbHelper.ToText(row["product_name"]), num, num2);
			series.Points[index].Label = string.Empty;
			series.Points[index].AxisLabel = text;
		}
		bool flag = table.Rows.Count > 0;
		_chartProductSales.Visible = flag;
		_lblProductReportEmpty.Visible = !flag;
		if (flag)
		{
			ChartArea chartArea = _chartProductSales.ChartAreas["ProductRevenueArea"];
			chartArea.AxisY.Interval = 1.0;
			chartArea.AxisX.Minimum = 0.0;
			chartArea.AxisX.LabelStyle.Format = "N0";
			chartArea.RecalculateAxesScale();
		}
	}

	private void UpdateExecutiveReportSummary(DataTable currentTable, DataTable previousTable, DataTable productTable, DateTime fromDate, DateTime toDate)
	{
		decimal currentRevenue = SumDecimal(currentTable, "revenue");
		int currentOrders = SumInt(currentTable, "total_orders");
		decimal previousRevenue = SumDecimal(previousTable, "revenue");
		int previousOrders = SumInt(previousTable, "total_orders");
		decimal averageOrder = (currentOrders == 0) ? 0m : (currentRevenue / currentOrders);
		_lblReportRevenue.Text = string.Format("Doanh thu\n{0:N0} đ\n{1}", currentRevenue, FormatDelta(currentRevenue, previousRevenue));
		_lblReportOrders.Text = string.Format("Đơn hàng\n{0:N0}\n{1}", currentOrders, FormatDelta(currentOrders, previousOrders));
		_lblReportAverage.Text = string.Format("Trung bình/đơn\n{0:N0} đ\n{1}", averageOrder, (currentOrders == 0) ? "Chưa có đơn" : "Giá trị AOV");
		string bestProduct = "-";
		decimal bestRevenue = 0m;
		if (productTable.Rows.Count > 0)
		{
			bestProduct = DbHelper.ToText(productTable.Rows[0]["product_name"]);
			bestRevenue = ((productTable.Rows[0]["total_revenue"] == DBNull.Value) ? 0m : Convert.ToDecimal(productTable.Rows[0]["total_revenue"]));
		}
		_lblReportBestProduct.Text = string.Format("Sản phẩm dẫn đầu\n{0}\n{1:N0} đ", Shorten(bestProduct, 22), bestRevenue);
		UpdateReportInsights(currentTable, productTable, currentRevenue, currentOrders, previousRevenue, fromDate, toDate);
	}

	private void UpdateReportInsights(DataTable currentTable, DataTable productTable, decimal currentRevenue, int currentOrders, decimal previousRevenue, DateTime fromDate, DateTime toDate)
	{
		if (_lblReportInsight == null)
		{
			return;
		}
		if (currentTable.Rows.Count == 0)
		{
			_lblReportInsight.Text = "• Chưa có doanh thu trong kỳ đã chọn.\n• Hãy mở rộng khoảng thời gian hoặc kiểm tra trạng thái đơn hàng.\n• Báo cáo sẽ tự cập nhật khi có đơn phát sinh.";
			return;
		}
		DataRow bestRow = null;
		decimal bestDayRevenue = 0m;
		foreach (DataRow row in currentTable.Rows)
		{
			decimal revenue = ((row["revenue"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["revenue"]));
			if (bestRow == null || revenue > bestDayRevenue)
			{
				bestRow = row;
				bestDayRevenue = revenue;
			}
		}
		DateTime bestDate = Convert.ToDateTime(bestRow["report_date"]);
		int days = Math.Max(1, (toDate.Date - fromDate.Date).Days + 1);
		decimal dailyAverage = currentRevenue / days;
		decimal productContribution = 0m;
		string bestProductName = "-";
		if (productTable.Rows.Count > 0 && currentRevenue > 0m)
		{
			bestProductName = DbHelper.ToText(productTable.Rows[0]["product_name"]);
			decimal productRevenue = ((productTable.Rows[0]["total_revenue"] == DBNull.Value) ? 0m : Convert.ToDecimal(productTable.Rows[0]["total_revenue"]));
			productContribution = productRevenue / currentRevenue;
		}
		_lblReportInsight.Text = string.Format("• Kỳ {0:dd/MM/yyyy} - {1:dd/MM/yyyy}: {2:N0} đ từ {3:N0} đơn, trung bình {4:N0} đ/ngày.\n", fromDate, toDate, currentRevenue, currentOrders, dailyAverage) + string.Format("• Ngày nổi bật: {0:dd/MM/yyyy} đạt {1:N0} đ, là điểm doanh thu cao nhất trong kỳ.\n", bestDate, bestDayRevenue) + string.Format("• Sản phẩm dẫn đầu: {0}, đóng góp khoảng {1:P1} doanh thu.\n", Shorten(bestProductName, 42), productContribution) + string.Format("• So với kỳ trước: {0}.", FormatDeltaSentence(currentRevenue, previousRevenue));
	}

	private void UpdateStockRiskSummary(DataTable table, int threshold)
	{
		if (_lblReportStockRisk == null)
		{
			return;
		}
		int count = (table == null) ? 0 : table.Rows.Count;
		int zeroStock = 0;
		if (table != null)
		{
			foreach (DataRow row in table.Rows)
			{
				if (DbHelper.ToInt(row["quantity"]) <= 0)
				{
					zeroStock++;
				}
			}
		}
		string risk = (zeroStock > 0) ? "Cao" : ((count >= 5) ? "Trung bình" : ((count > 0) ? "Theo dõi" : "Ổn định"));
		_lblReportStockRisk.Text = string.Format("Rủi ro tồn kho\n{0}\n{1} SP <= {2}", risk, count, threshold);
	}

	private static decimal SumDecimal(DataTable table, string columnName)
	{
		if (table == null || !table.Columns.Contains(columnName))
		{
			return 0m;
		}
		decimal total = 0m;
		foreach (DataRow row in table.Rows)
		{
			total += (row[columnName] == DBNull.Value) ? 0m : Convert.ToDecimal(row[columnName]);
		}
		return total;
	}

	private static int SumInt(DataTable table, string columnName)
	{
		if (table == null || !table.Columns.Contains(columnName))
		{
			return 0;
		}
		int total = 0;
		foreach (DataRow row in table.Rows)
		{
			total += (row[columnName] == DBNull.Value) ? 0 : Convert.ToInt32(row[columnName]);
		}
		return total;
	}

	private static string FormatDelta(decimal current, decimal previous)
	{
		if (previous == 0m)
		{
			return (current == 0m) ? "Không đổi" : "Kỳ trước: 0";
		}
		decimal delta = (current - previous) / previous;
		string sign = (delta >= 0m) ? "+" : "";
		return string.Format("{0}{1:P1} so với kỳ trước", sign, delta);
	}

	private static string FormatDeltaSentence(decimal current, decimal previous)
	{
		if (previous == 0m)
		{
			return (current == 0m) ? "chưa có biến động doanh thu" : "kỳ trước chưa ghi nhận doanh thu";
		}
		decimal delta = (current - previous) / previous;
		return (delta >= 0m) ? string.Format("tăng {0:P1}", delta) : string.Format("giảm {0:P1}", Math.Abs(delta));
	}

	private static string Shorten(string text, int maxLength)
	{
		if (string.IsNullOrWhiteSpace(text) || text.Length <= maxLength)
		{
			return string.IsNullOrWhiteSpace(text) ? "-" : text;
		}
		return text.Substring(0, Math.Max(0, maxLength - 3)) + "...";
	}

	private void LocalizeRoleUserGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			grid.ScrollBars = ScrollBars.Both;
			grid.ColumnHeadersHeight = 62;
			grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "username", "Tên đăng nhập");
			SetGridHeader(grid, "email", "Thư điện tử");
			SetGridHeader(grid, "role", "Vai trò");
			SetGridHeader(grid, "is_locked", "Trạng thái khóa");
			SetGridHeader(grid, "full_name", "Họ tên");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "birthday", "Ngày sinh");
			SetGridHeader(grid, "gender", "Giới tính");
			SetGridHeader(grid, "avatar", "Ảnh đại diện");
			SetGridHeader(grid, "referred_by", "Người giới thiệu");
			SetGridHeader(grid, "created_at", "Ngày tạo");
			if (grid.Columns.Contains("birthday"))
			{
				grid.Columns["birthday"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
			if (grid.Columns.Contains("created_at"))
			{
				grid.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			}
			SetGridColumnWidth(grid, "id", 70);
			SetGridColumnWidth(grid, "username", 145);
			SetGridColumnWidth(grid, "email", 180);
			SetGridColumnWidth(grid, "role", 95);
			SetGridColumnWidth(grid, "is_locked", 120);
			SetGridColumnWidth(grid, "full_name", 170);
			SetGridColumnWidth(grid, "phone", 125);
			SetGridColumnWidth(grid, "birthday", 120);
			SetGridColumnWidth(grid, "gender", 100);
			SetGridColumnWidth(grid, "avatar", 135);
			SetGridColumnWidth(grid, "referred_by", 145);
			SetGridColumnWidth(grid, "created_at", 145);
		}
	}

	private void LocalizeSupplierGrid(DataGridView grid)
	{
		if (grid != null)
		{
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "name", "Tên nhà cung cấp");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "email", "Thư điện tử");
			SetGridHeader(grid, "address", "Địa chỉ");
			SetGridHeader(grid, "note", "Ghi chú");
			SetGridHeader(grid, "is_active", "Đang hợp tác");
			SetGridHeader(grid, "created_at", "Ngày tạo");
			SetGridHeader(grid, "updated_at", "Ngày cập nhật");
			if (grid.Columns.Contains("created_at"))
			{
				grid.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			}
			if (grid.Columns.Contains("updated_at"))
			{
				grid.Columns["updated_at"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			}
		}
	}

	private void LocalizeReportGrid(DataGridView grid)
	{
		if (grid != null)
		{
			SetGridHeader(grid, "report_date", "Ngày báo cáo");
			SetGridHeader(grid, "total_orders", "Tổng đơn hàng");
			SetGridHeader(grid, "revenue", "Doanh thu");
			if (grid.Columns.Contains("report_date"))
			{
				grid.Columns["report_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
			if (grid.Columns.Contains("revenue"))
			{
				grid.Columns["revenue"].DefaultCellStyle.Format = "N0";
			}
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}
	}

	private void LocalizeProductReportGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			SetGridHeader(grid, "product_id", "Mã SP");
			SetGridHeader(grid, "product_name", "Tên sản phẩm");
			SetGridHeader(grid, "total_quantity", "Số lượng bán");
			SetGridHeader(grid, "total_revenue", "Doanh thu");
			SetGridHeader(grid, "total_orders", "Số đơn");
			SetGridColumnWidth(grid, "product_id", 90);
			SetGridColumnWidth(grid, "product_name", 420);
			SetGridColumnWidth(grid, "total_quantity", 140);
			SetGridColumnWidth(grid, "total_revenue", 180);
			SetGridColumnWidth(grid, "total_orders", 120);
			SetGridColumnFormat(grid, "total_revenue", "N0");
		}
	}

	private void LocalizeLowStockGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "id", "Mã SP");
			SetGridHeader(grid, "name", "Tên sản phẩm");
			SetGridHeader(grid, "category_name", "Danh mục");
			SetGridHeader(grid, "quantity", "Tồn kho");
			SetGridHeader(grid, "price", "Giá");
			SetGridHeader(grid, "material", "Chất liệu");
			SetGridHeader(grid, "dimensions", "Kích thước");
			SetGridHeader(grid, "warranty", "Bảo hành");
			SetGridColumnWidth(grid, "id", 80);
			SetGridColumnWidth(grid, "name", 260);
			SetGridColumnWidth(grid, "category_name", 150);
			SetGridColumnWidth(grid, "quantity", 90);
			SetGridColumnWidth(grid, "price", 120);
			SetGridColumnWidth(grid, "material", 150);
			SetGridColumnWidth(grid, "dimensions", 140);
			SetGridColumnWidth(grid, "warranty", 130);
			SetGridColumnFormat(grid, "price", "N0");
		}
	}

	private void LocalizeUserAddressGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "full_name", "Người nhận");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "province", "Tỉnh/TP");
			SetGridHeader(grid, "district", "Quận/Huyện");
			SetGridHeader(grid, "ward", "Phường/Xã");
			SetGridHeader(grid, "address_line", "Địa chỉ");
			SetGridHeader(grid, "is_default", "Mặc định");
			SetGridHeader(grid, "created_at", "Ngày tạo");
			SetGridColumnVisible(grid, "id", visible: false);
			SetGridColumnVisible(grid, "user_id", visible: false);
			SetGridColumnVisible(grid, "created_at", visible: false);
			SetGridColumnWidth(grid, "full_name", 150);
			SetGridColumnWidth(grid, "phone", 110);
			SetGridColumnWidth(grid, "province", 130);
			SetGridColumnWidth(grid, "district", 130);
			SetGridColumnWidth(grid, "ward", 130);
			SetGridColumnWidth(grid, "address_line", 260);
			SetGridColumnWidth(grid, "is_default", 90);
		}
	}

	private void LocalizeMessageUsersGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "user_id", "Mã KH");
			SetGridHeader(grid, "username", "Tài khoản");
			SetGridHeader(grid, "full_name", "Họ tên");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "last_message_at", "Tin mới nhất");
			SetGridHeader(grid, "total_messages", "Số tin");
			SetGridColumnVisible(grid, "user_id", visible: false);
			SetGridColumnVisible(grid, "username", visible: false);
			SetGridColumnVisible(grid, "phone", visible: false);
			SetGridColumnWidth(grid, "full_name", 160);
			SetGridColumnWidth(grid, "last_message_at", 140);
			SetGridColumnWidth(grid, "total_messages", 70);
			SetGridColumnFormat(grid, "last_message_at", "dd/MM/yyyy HH:mm");
		}
	}

	private void LocalizeMessagesGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "id", "Mã");
			SetGridHeader(grid, "sender_username", "Người gửi");
			SetGridHeader(grid, "sender_full_name", "Người gửi");
			SetGridHeader(grid, "message", "Nội dung");
			SetGridHeader(grid, "created_at", "Thời gian");
			SetGridColumnVisible(grid, "id", visible: false);
			SetGridColumnVisible(grid, "sender_id", visible: false);
			SetGridColumnVisible(grid, "receiver_id", visible: false);
			SetGridColumnVisible(grid, "receiver_username", visible: false);
			SetGridColumnVisible(grid, "receiver_full_name", visible: false);
			SetGridColumnVisible(grid, "sender_username", visible: false);
			SetGridColumnWidth(grid, "sender_username", 120);
			SetGridColumnWidth(grid, "sender_full_name", 160);
			SetGridColumnWidth(grid, "message", 520);
			SetGridColumnWidth(grid, "created_at", 150);
			SetGridColumnFormat(grid, "created_at", "dd/MM/yyyy HH:mm");
		}
	}

	private void LocalizeOrdersGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			grid.ScrollBars = ScrollBars.Both;
			SetGridHeader(grid, "id", "Mã đơn");
			SetGridHeader(grid, "user_id", "Mã KH");
			SetGridHeader(grid, "username", "Tên đăng nhập");
			SetGridHeader(grid, "fullname", "Người nhận");
			SetGridHeader(grid, "phone", "Điện thoại");
			SetGridHeader(grid, "address", "Địa chỉ");
			SetGridHeader(grid, "payment_method", "Thanh toán");
			SetGridHeader(grid, "payment_status", "TT thanh toán");
			SetGridHeader(grid, "paid_at", "Ngày thanh toán");
			SetGridHeader(grid, "payment_note", "Ghi chú thanh toán");
			SetGridHeader(grid, "payment_proof_image", "Chứng từ");
			SetGridHeader(grid, "voucher_code", "Mã giảm giá");
			SetGridHeader(grid, "discount_amount", "Tiền giảm");
			SetGridHeader(grid, "total_money", "Tổng tiền");
			SetGridHeader(grid, "status", "Trạng thái đơn");
			SetGridHeader(grid, "momo_order_id", "Mã MoMo");
			SetGridHeader(grid, "created_at", "Ngày tạo");
			SetGridHeader(grid, "estimated_delivery", "Dự kiến giao");
			SetGridHeader(grid, "delivery_note", "Ghi chú giao");
			SetGridHeader(grid, "ref_code", "Mã giới thiệu");
			SetGridColumnVisible(grid, "user_id", visible: false);
			SetGridColumnVisible(grid, "payment_note", visible: false);
			SetGridColumnVisible(grid, "payment_proof_image", visible: false);
			SetGridColumnVisible(grid, "voucher_code", visible: false);
			SetGridColumnVisible(grid, "momo_order_id", visible: false);
			SetGridColumnVisible(grid, "delivery_note", visible: false);
			SetGridColumnVisible(grid, "ref_code", visible: false);
			SetGridColumnWidth(grid, "id", 80);
			SetGridColumnWidth(grid, "username", 120);
			SetGridColumnWidth(grid, "fullname", 150);
			SetGridColumnWidth(grid, "phone", 110);
			SetGridColumnWidth(grid, "address", 190);
			SetGridColumnWidth(grid, "payment_method", 90);
			SetGridColumnWidth(grid, "payment_status", 140);
			SetGridColumnWidth(grid, "paid_at", 140);
			SetGridColumnWidth(grid, "discount_amount", 95);
			SetGridColumnWidth(grid, "total_money", 120);
			SetGridColumnWidth(grid, "status", 120);
			SetGridColumnWidth(grid, "created_at", 140);
			SetGridColumnWidth(grid, "estimated_delivery", 120);
			SetGridColumnFormat(grid, "paid_at", "dd/MM/yyyy HH:mm");
			SetGridColumnFormat(grid, "created_at", "dd/MM/yyyy HH:mm");
			SetGridColumnFormat(grid, "estimated_delivery", "dd/MM/yyyy");
			SetGridColumnFormat(grid, "discount_amount", "N0");
			SetGridColumnFormat(grid, "total_money", "N0");
			if (grid.Columns.Contains("id"))
			{
				grid.Columns["id"].Frozen = true;
			}
			if (grid.Columns.Contains("username"))
			{
				grid.Columns["username"].Frozen = true;
			}
		}
	}

	private void LocalizeOrderDetailsGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "id", "Mã dòng");
			SetGridHeader(grid, "order_id", "Mã đơn");
			SetGridHeader(grid, "product_id", "Mã SP");
			SetGridHeader(grid, "product_name", "Tên sản phẩm");
			SetGridHeader(grid, "price", "Đơn giá");
			SetGridHeader(grid, "quantity", "Số lượng");
			SetGridHeader(grid, "line_total", "Thành tiền");
			SetGridColumnWidth(grid, "id", 80);
			SetGridColumnWidth(grid, "order_id", 80);
			SetGridColumnWidth(grid, "product_id", 80);
			SetGridColumnWidth(grid, "product_name", 260);
			SetGridColumnWidth(grid, "price", 120);
			SetGridColumnWidth(grid, "quantity", 90);
			SetGridColumnWidth(grid, "line_total", 130);
			SetGridColumnFillWeight(grid, "id", 9f);
			SetGridColumnFillWeight(grid, "order_id", 9f);
			SetGridColumnFillWeight(grid, "product_id", 9f);
			SetGridColumnFillWeight(grid, "product_name", 32f);
			SetGridColumnFillWeight(grid, "price", 14f);
			SetGridColumnFillWeight(grid, "quantity", 10f);
			SetGridColumnFillWeight(grid, "line_total", 17f);
			SetGridColumnFormat(grid, "price", "N0");
			SetGridColumnFormat(grid, "line_total", "N0");
		}
	}

	private void LocalizeOrderHistoryGrid(DataGridView grid)
	{
		if (grid != null)
		{
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			SetGridHeader(grid, "id", "Mã dòng");
			SetGridHeader(grid, "order_id", "Mã đơn");
			SetGridHeader(grid, "status", "Trạng thái");
			SetGridHeader(grid, "note", "Ghi chú");
			SetGridHeader(grid, "created_at", "Thời gian");
			SetGridColumnVisible(grid, "id", visible: false);
			SetGridColumnVisible(grid, "order_id", visible: false);
			SetGridColumnWidth(grid, "status", 150);
			SetGridColumnWidth(grid, "note", 430);
			SetGridColumnWidth(grid, "created_at", 150);
			SetGridColumnFormat(grid, "created_at", "dd/MM/yyyy HH:mm");
		}
	}

	private void LocalizeCartGrid(DataGridView grid)
	{
		if (grid == null)
		{
			return;
		}
		grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
		grid.RowTemplate.Height = 72;
		SetGridHeader(grid, "ProductImage", "Ảnh");
		SetGridHeader(grid, "ProductId", "Mã SP");
		SetGridHeader(grid, "ProductName", "Tên sản phẩm");
		SetGridHeader(grid, "Price", "Đơn giá");
		SetGridHeader(grid, "Quantity", "Số lượng");
		SetGridHeader(grid, "LineTotal", "Thành tiền");
		SetGridColumnWidth(grid, "ProductImage", 90);
		SetGridColumnWidth(grid, "ProductId", 90);
		SetGridColumnWidth(grid, "ProductName", 280);
		SetGridColumnWidth(grid, "Price", 140);
		SetGridColumnWidth(grid, "Quantity", 90);
		SetGridColumnWidth(grid, "LineTotal", 150);
		if (grid.Columns.Contains("ProductImage") && grid.Columns["ProductImage"] is DataGridViewImageColumn dataGridViewImageColumn)
		{
			dataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
		}
		foreach (DataGridViewRow item in (IEnumerable)grid.Rows)
		{
			item.Height = 72;
		}
		SetGridColumnFormat(grid, "Price", "N0");
		SetGridColumnFormat(grid, "LineTotal", "N0");
	}

	private void RoleUserGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
	{
		if (sender is DataGridView dataGridView && e.RowIndex >= 0 && e.ColumnIndex >= 0)
		{
			string name = dataGridView.Columns[e.ColumnIndex].Name;
			if (name == "role" && e.Value != null)
			{
				string text = Convert.ToString(e.Value);
				e.Value = ((text == "admin") ? "Nhân viên" : ((text == "user") ? "Khách hàng" : text));
				e.FormattingApplied = true;
			}
		}
	}

	private static DataGridViewColumn FindGridColumn(DataGridView grid, string columnName)
	{
		if (grid == null || string.IsNullOrWhiteSpace(columnName))
		{
			return null;
		}
		foreach (DataGridViewColumn column in grid.Columns)
		{
			if (string.Equals(column.Name, columnName, StringComparison.OrdinalIgnoreCase) || string.Equals(column.DataPropertyName, columnName, StringComparison.OrdinalIgnoreCase))
			{
				return column;
			}
		}
		return null;
	}

	private static void SetGridHeader(DataGridView grid, string columnName, string headerText)
	{
		DataGridViewColumn dataGridViewColumn = FindGridColumn(grid, columnName);
		if (dataGridViewColumn != null)
		{
			dataGridViewColumn.HeaderText = headerText;
		}
	}

	private static void SetGridColumnWidth(DataGridView grid, string columnName, int width)
	{
		if (grid == null || grid.IsDisposed || string.IsNullOrWhiteSpace(columnName) || width < 0)
		{
			return;
		}
		DataGridViewColumn dataGridViewColumn = FindGridColumn(grid, columnName);
		if (dataGridViewColumn == null || dataGridViewColumn.Index < 0 || dataGridViewColumn.Index >= grid.Columns.Count || dataGridViewColumn.DataGridView != grid)
		{
			return;
		}
		try
		{
			if (dataGridViewColumn.AutoSizeMode != DataGridViewAutoSizeColumnMode.None)
			{
				dataGridViewColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			}
			dataGridViewColumn.Width = width;
		}
		catch (InvalidOperationException)
		{
		}
	}

	private static void SetGridColumnFillWeight(DataGridView grid, string columnName, float fillWeight)
	{
		DataGridViewColumn dataGridViewColumn = FindGridColumn(grid, columnName);
		if (dataGridViewColumn != null)
		{
			dataGridViewColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dataGridViewColumn.FillWeight = fillWeight;
		}
	}

	private static void SetGridColumnVisible(DataGridView grid, string columnName, bool visible)
	{
		DataGridViewColumn dataGridViewColumn = FindGridColumn(grid, columnName);
		if (dataGridViewColumn != null)
		{
			dataGridViewColumn.Visible = visible;
		}
	}

	private static void SetGridColumnFormat(DataGridView grid, string columnName, string format)
	{
		DataGridViewColumn dataGridViewColumn = FindGridColumn(grid, columnName);
		if (dataGridViewColumn != null)
		{
			dataGridViewColumn.DefaultCellStyle.Format = format;
		}
	}

	private static void StretchGridColumns(DataGridView grid)
	{
		if (grid == null || grid.IsDisposed)
		{
			return;
		}
		grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		grid.ScrollBars = ScrollBars.Vertical;
		foreach (DataGridViewColumn column in grid.Columns)
		{
			if (column.Visible)
			{
				column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				column.FillWeight = Math.Max(60, column.Width);
				column.MinimumWidth = Math.Min(Math.Max(60, column.Width / 2), 160);
			}
		}
	}

	private static DataTable CreatePaymentMethodTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("code", typeof(string));
		dataTable.Columns.Add("label", typeof(string));
		dataTable.Rows.Add("cod", "Thanh toán khi nhận hàng");
		dataTable.Rows.Add("bank_transfer", "Chuyển khoản ngân hàng");
		dataTable.Rows.Add("momo", "Ví MoMo");
		return dataTable;
	}

	private DataTable BuildCartDisplayTable(DataTable source)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("ProductImage", typeof(Image));
		dataTable.Columns.Add("ProductId", typeof(int));
		dataTable.Columns.Add("ProductName", typeof(string));
		dataTable.Columns.Add("Price", typeof(decimal));
		dataTable.Columns.Add("Quantity", typeof(int));
		dataTable.Columns.Add("LineTotal", typeof(decimal));
		foreach (DataRow row in source.Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["ProductImage"] = TryLoadProductImage(Convert.ToString(row["ImageUrl"]), 84, 64);
			dataRow2["ProductId"] = row["ProductId"];
			dataRow2["ProductName"] = row["ProductName"];
			dataRow2["Price"] = row["Price"];
			dataRow2["Quantity"] = row["Quantity"];
			dataRow2["LineTotal"] = row["LineTotal"];
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}

	private void ClearProductEditor()
	{
		if (_txtProductId != null)
		{
			_txtProductId.Clear();
			_txtProductName.Clear();
			_txtProductDescription.Clear();
			_txtProductPrice.Clear();
			_txtProductOldPrice.Clear();
			_txtProductImage.Clear();
			_txtProductMaterial.Clear();
			_txtProductDimensions.Clear();
			_txtProductWarranty.Clear();
			_txtProductQuantity.Clear();
			if (_cboProductCategoryEdit != null && _cboProductCategoryEdit.Items.Count > 0)
			{
				_cboProductCategoryEdit.SelectedIndex = 0;
			}
			if (_nudCartQuantity != null)
			{
				_nudCartQuantity.Value = 1m;
			}
			_selectedProductId = 0;
			if (_picProductPreview != null)
			{
				_picProductPreview.Image = CreatePlaceholderImage(340, 205, "Chưa chọn sản phẩm");
			}
			HighlightSelectedProductCard();
		}
	}

	private void LoadProductImagePreview(string imagePath)
	{
		if (_picProductPreview != null)
		{
			_picProductPreview.Image = TryLoadProductImage(imagePath, 340, 205);
		}
	}

	private Image TryLoadProductImage(string imagePath, int width = 240, int height = 170)
	{
		string text = ResolveProductImagePath(imagePath);
		if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
		{
			return CreatePlaceholderImage(width, height, "Không có ảnh");
		}
		try
		{
			string extension = Path.GetExtension(text);
			if (string.Equals(extension, ".webp", StringComparison.OrdinalIgnoreCase))
			{
				return LoadWebpImage(text);
			}
			using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using Image original = Image.FromStream(stream);
			return new Bitmap(original);
		}
		catch
		{
			return CreatePlaceholderImage(width, height, "Ảnh lỗi\nkhông thể tải");
		}
	}

	private string ResolveProductImagePath(string imagePath)
	{
		if (string.IsNullOrWhiteSpace(imagePath))
		{
			return string.Empty;
		}
		string text = imagePath.Trim();
		if (Path.IsPathRooted(text))
		{
			return text;
		}
		string path = ConfigurationManager.AppSettings["ImageRoot"] ?? string.Empty;
		string text2 = text.Replace("/", "\\").TrimStart('\\');
		if (text2.StartsWith("picture\\", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring("picture\\".Length);
		}
		return Path.Combine(path, text2);
	}

	private static string ResolveImageRootPath(string fileName)
	{
		string path = ConfigurationManager.AppSettings["ImageRoot"] ?? string.Empty;
		return Path.Combine(path, fileName);
	}

	private static Image LoadWebpImage(string imagePath)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.UriSource = new Uri(imagePath, UriKind.Absolute);
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		memoryStream.Position = 0L;
		using Image original = Image.FromStream(memoryStream);
		return new Bitmap(original);
	}

	private static Image CreatePlaceholderImage(int width, int height, string text)
	{
		Bitmap bitmap = new Bitmap(width, height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(245, 245, 245));
			using SolidBrush brush2 = new SolidBrush(Color.DimGray);
			using Font font = new Font("Segoe UI", 10f, FontStyle.Bold);
			graphics.Clear(Color.WhiteSmoke);
			graphics.FillRectangle(brush, 0, 0, width, height);
			RectangleF layoutRectangle = new RectangleF(0f, 0f, width, height);
			StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			};
			graphics.DrawString(text, font, brush2, layoutRectangle, format);
		}
		return bitmap;
	}

	private void GridProducts_SelectionChanged(object sender, EventArgs e)
	{
		if (!SessionContext.Current.IsAdmin && _gridProducts != null && _gridProducts.CurrentRow != null && _gridProducts.CurrentRow.DataBoundItem is DataRowView dataRowView)
		{
			SelectProductRow(dataRowView.Row);
		}
	}

	private void AddProductToCart(DataRow row, int quantity)
	{
		try
		{
			if (row == null)
			{
				MessageHelper.Error("Hãy chọn sản phẩm.");
				return;
			}
			ProductModel product = new ProductModel
			{
				Id = Convert.ToInt32(row["id"]),
				Name = Convert.ToString(row["name"]),
				Price = Convert.ToDecimal(row["price"]),
				ImageUrl = Convert.ToString(row["image_url"])
			};
			SessionContext.Current.AddToCart(product, quantity);
			LoadCart();
			MessageHelper.Info("Đã thêm vào giỏ hàng.");
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnAddToCart_Click(object sender, EventArgs e)
	{
		try
		{
			if (_txtProductId == null || string.IsNullOrWhiteSpace(_txtProductId.Text))
			{
				MessageHelper.Error("Hãy chọn sản phẩm.");
				return;
			}
			ProductModel product = new ProductModel
			{
				Id = Convert.ToInt32(_txtProductId.Text),
				Name = _txtProductName.Text,
				Price = Convert.ToDecimal(_txtProductPrice.Text),
				ImageUrl = _txtProductImage.Text
			};
			SessionContext.Current.AddToCart(product, Convert.ToInt32(_nudCartQuantity.Value));
			LoadCart();
			MessageHelper.Info("Đã thêm vào giỏ hàng.");
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnSaveProduct_Click(object sender, EventArgs e)
	{
		try
		{
			ProductModel productModel = new ProductModel
			{
				Id = ((!string.IsNullOrWhiteSpace(_txtProductId.Text)) ? Convert.ToInt32(_txtProductId.Text) : 0),
				Name = _txtProductName.Text,
				Description = _txtProductDescription.Text,
				Price = Convert.ToDecimal(_txtProductPrice.Text),
				OldPrice = (string.IsNullOrWhiteSpace(_txtProductOldPrice.Text) ? 0m : Convert.ToDecimal(_txtProductOldPrice.Text)),
				ImageUrl = _txtProductImage.Text,
				CategoryId = Convert.ToInt32(_cboProductCategoryEdit.SelectedValue),
				Material = _txtProductMaterial.Text,
				Dimensions = _txtProductDimensions.Text,
				Warranty = _txtProductWarranty.Text,
				Quantity = Convert.ToInt32(_txtProductQuantity.Text)
			};
			_productRepository.Save(productModel);
			MessageHelper.Info((productModel.Id == 0) ? "Thêm sản phẩm thành công." : "Cập nhật sản phẩm thành công.");
			LoadProducts();
			LoadLowStockProducts();
			LoadDashboard();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnDeleteProduct_Click(object sender, EventArgs e)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(_txtProductId.Text) && MessageHelper.Confirm("Bạn có chắc muốn xóa sản phẩm này?") == DialogResult.Yes)
			{
				_productRepository.Delete(Convert.ToInt32(_txtProductId.Text));
				MessageHelper.Info("Xóa sản phẩm thành công.");
				ClearProductEditor();
				LoadProducts();
				LoadLowStockProducts();
				LoadDashboard();
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnRemoveCart_Click(object sender, EventArgs e)
	{
		if (_gridCart.CurrentRow != null)
		{
			SessionContext.Current.RemoveFromCart(Convert.ToInt32(_gridCart.CurrentRow.Cells["ProductId"].Value));
			LoadCart();
		}
	}

	private void BtnApplyVoucher_Click(object sender, EventArgs e)
	{
		VoucherApplyResult voucherApplyResult = _voucherRepository.ApplyVoucher(_txtCheckoutVoucher.Text, SessionContext.Current.GetCartSubtotal());
		if (!voucherApplyResult.Success)
		{
			_appliedDiscount = default(decimal);
			UpdateCartTotals();
			MessageHelper.Error(voucherApplyResult.Message);
		}
		else
		{
			_appliedDiscount = voucherApplyResult.Discount;
			UpdateCartTotals();
			MessageHelper.Info(voucherApplyResult.Message);
		}
	}

	private void BtnCheckout_Click(object sender, EventArgs e)
	{
		try
		{
			if (!ValidationHelper.HasRequiredText(_txtCheckoutFullName.Text, _txtCheckoutPhone.Text, _txtCheckoutAddress.Text))
			{
				MessageHelper.Error("Vui lòng nhập đầy đủ thông tin giao hàng.");
				return;
			}
			if (!ValidationHelper.IsValidPhone(_txtCheckoutPhone.Text))
			{
				MessageHelper.Error("Số điện thoại không hợp lệ.");
				return;
			}
			OrderCreateRequest request = new OrderCreateRequest
			{
				FullName = _txtCheckoutFullName.Text,
				Phone = _txtCheckoutPhone.Text,
				Address = _txtCheckoutAddress.Text,
				PaymentMethod = Convert.ToString(_cboPaymentMethod.SelectedValue),
				VoucherCode = _txtCheckoutVoucher.Text,
				DiscountAmount = GetTotalCheckoutDiscount()
			};
			int num = _orderRepository.CreateOrder(request, SessionContext.Current.CartTable, SessionContext.Current.User);
			SessionContext.Current.ClearCart();
			_appliedDiscount = default(decimal);
			LoadCart();
			LoadOrders();
			if (SessionContext.Current.IsAdmin)
			{
				LoadDashboard();
				LoadProducts();
				LoadLowStockProducts();
			}
			MessageHelper.Info("Đặt hàng thành công. Mã đơn hàng: " + num + ".");
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void GridOrders_SelectionChanged(object sender, EventArgs e)
	{
		LoadOrderDetailsFromSelection();
	}

	private void BtnOrderPaymentAction_Click(object sender, EventArgs e)
	{
		try
		{
			if (_gridOrders == null || _gridOrders.CurrentRow == null)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần thanh toán.");
				return;
			}
			int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["id"].Value);
			string text = Convert.ToString(_gridOrders.CurrentRow.Cells["payment_method"].Value).Trim().ToLowerInvariant();
			string a = Convert.ToString(_gridOrders.CurrentRow.Cells["payment_status"].Value);
			if (string.Equals(a, "Đã thanh toán", StringComparison.OrdinalIgnoreCase))
			{
				MessageHelper.Info("Đơn hàng này đã được xác nhận thanh toán.");
				return;
			}
			if (text == "cod")
			{
				MessageHelper.Info("Đơn này sử dụng hình thức COD. Bạn sẽ thanh toán khi nhận hàng. Sau khi shipper thu tiền, admin sẽ xác nhận và trạng thái sẽ chuyển sang Đã thanh toán.");
				return;
			}
			decimal totalMoney = Convert.ToDecimal(_gridOrders.CurrentRow.Cells["total_money"].Value);
			if (ShowPaymentInstructionDialog(orderId, text, totalMoney))
			{
				string text2 = SelectAndSavePaymentProofImage(orderId);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					_orderRepository.RequestPaymentConfirmation(orderId, SessionContext.Current.User.Id, text, text2);
					MessageHelper.Info("Đã gửi yêu cầu xác nhận thanh toán. Vui lòng chờ admin kiểm tra và xác nhận.");
					LoadOrders();
				}
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private bool ShowPaymentInstructionDialog(int orderId, string paymentMethod, decimal totalMoney)
	{
		using Form form = new Form();
		string text = ((paymentMethod == "momo") ? "Ví MoMo" : "Chuyển khoản ngân hàng");
		string imagePath = ((paymentMethod == "momo") ? ResolveImageRootPath("stk_momo.jpg") : ResolveImageRootPath("stk_mb.jpg"));
		string arg = $"{SessionContext.Current.User.Username} DH{orderId}";
		form.Text = "Thanh toán đơn hàng";
		form.StartPosition = FormStartPosition.CenterParent;
		form.FormBorderStyle = FormBorderStyle.FixedDialog;
		form.MaximizeBox = false;
		form.MinimizeBox = false;
		form.ClientSize = new Size(520, 600);
		form.BackColor = Color.White;
		form.Font = UiHelper.NormalFont;
		Label label = new Label
		{
			Left = 20,
			Top = 18,
			Width = 480,
			Height = 30,
			Text = "Thanh toán qua " + text,
			Font = new Font("Segoe UI", 13f, FontStyle.Bold)
		};
		PictureBox pictureBox = new PictureBox
		{
			Left = 135,
			Top = 65,
			Width = 250,
			Height = 250,
			BorderStyle = BorderStyle.FixedSingle,
			BackColor = Color.WhiteSmoke,
			SizeMode = PictureBoxSizeMode.Zoom,
			Image = LoadPaymentQrImage(imagePath, 250, 250)
		};
		Label label2 = new Label
		{
			Left = 30,
			Top = 335,
			Width = 460,
			Height = 100,
			TextAlign = ContentAlignment.MiddleCenter,
			Text = $"Số tiền cần thanh toán: {totalMoney:N0} đ\nNội dung chuyển khoản: {arg}\nSau khi thanh toán thành công, bấm nút bên dưới để chọn ảnh chứng từ."
		};
		Button button = UiHelper.CreateActionButton("Tôi đã thanh toán - Chọn ảnh chứng từ");
		button.Left = 95;
		button.Top = 465;
		button.Width = 330;
		button.DialogResult = DialogResult.OK;
		Button button2 = new Button
		{
			Left = 190,
			Top = 515,
			Width = 140,
			Height = 36,
			Text = "Để sau",
			DialogResult = DialogResult.Cancel
		};
		form.Controls.AddRange(new Control[5] { label, pictureBox, label2, button, button2 });
		form.AcceptButton = button;
		form.CancelButton = button2;
		DialogResult dialogResult = form.ShowDialog(this);
		if (pictureBox.Image != null)
		{
			pictureBox.Image.Dispose();
		}
		return dialogResult == DialogResult.OK;
	}

	private string SelectAndSavePaymentProofImage(int orderId)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Chọn ảnh chứng từ thanh toán";
		openFileDialog.Filter = "Ảnh thanh toán|*.jpg;*.jpeg;*.png;*.bmp;*.webp|Tất cả tệp|*.*";
		openFileDialog.Multiselect = false;
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return string.Empty;
		}
		string text = ConfigurationManager.AppSettings["ImageRoot"] ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ApplicationException("Chưa cấu hình thư mục ảnh ImageRoot.");
		}
		string text2 = Path.Combine(text, "payment_proofs");
		Directory.CreateDirectory(text2);
		string text3 = Path.GetExtension(openFileDialog.FileName);
		if (string.IsNullOrWhiteSpace(text3))
		{
			text3 = ".jpg";
		}
		string text4 = $"order_{orderId}_{DateTime.Now:yyyyMMddHHmmss}{text3.ToLowerInvariant()}";
		string destFileName = Path.Combine(text2, text4);
		File.Copy(openFileDialog.FileName, destFileName, overwrite: true);
		return "payment_proofs/" + text4;
	}

	private void BtnViewPaymentProof_Click(object sender, EventArgs e)
	{
		try
		{
			if (_gridOrders == null || _gridOrders.CurrentRow == null)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần xem chứng từ.");
				return;
			}
			if (!_gridOrders.Columns.Contains("payment_proof_image"))
			{
				MessageHelper.Error("Database chưa có cột chứng từ thanh toán. Hãy chạy lại ứng dụng để cập nhật.");
				return;
			}
			string text = Convert.ToString(_gridOrders.CurrentRow.Cells["payment_proof_image"].Value);
			if (string.IsNullOrWhiteSpace(text))
			{
				MessageHelper.Info("Đơn hàng này chưa có ảnh chứng từ thanh toán.");
			}
			else
			{
				ShowPaymentProofImage(text);
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void ShowPaymentProofImage(string proofImage)
	{
		using Form form = new Form();
		form.Text = "Chứng từ thanh toán";
		form.StartPosition = FormStartPosition.CenterParent;
		form.ClientSize = new Size(720, 620);
		form.BackColor = Color.White;
		PictureBox pictureBox = new PictureBox
		{
			Dock = DockStyle.Fill,
			BackColor = Color.WhiteSmoke,
			BorderStyle = BorderStyle.FixedSingle,
			SizeMode = PictureBoxSizeMode.Zoom,
			Image = TryLoadProductImage(proofImage, 680, 560)
		};
		form.Controls.Add(pictureBox);
		form.ShowDialog(this);
		if (pictureBox.Image != null)
		{
			pictureBox.Image.Dispose();
		}
	}

	private void BtnConfirmPayment_Click(object sender, EventArgs e)
	{
		try
		{
			if (!SessionContext.Current.IsAdmin)
			{
				MessageHelper.Error("Chỉ admin mới được xác nhận thanh toán.");
				return;
			}
			if (_gridOrders == null || _gridOrders.CurrentRow == null)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần xác nhận.");
				return;
			}
			int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["id"].Value);
			_orderRepository.ConfirmPayment(orderId, SessionContext.Current.User.Id);
			MessageHelper.Info("Đã xác nhận đơn hàng đã thanh toán.");
			LoadOrders();
			LoadDashboard();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnPrintInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			PrintInvoice();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnAdvanceOrder_Click(object sender, EventArgs e)
	{
		try
		{
			if (!SessionContext.Current.IsAdmin)
			{
				MessageHelper.Error("Chỉ admin mới được xử lý đơn hàng.");
				return;
			}
			if (_gridOrders == null || _gridOrders.CurrentRow == null)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần xử lý.");
				return;
			}
			int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["id"].Value);
			_orderRepository.AdvanceOrderStatus(orderId, SessionContext.Current.User.Id);
			MessageHelper.Info("Đã cập nhật trạng thái đơn hàng.");
			LoadOrders();
			LoadDashboard();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnViewOrderHistory_Click(object sender, EventArgs e)
	{
		try
		{
			int selectedOrderId = GetSelectedOrderId();
			if (selectedOrderId == 0)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần xem lịch sử.");
			}
			else
			{
				ShowOrderHistory(selectedOrderId);
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnTrackOrder_Click(object sender, EventArgs e)
	{
		try
		{
			int selectedOrderId = GetSelectedOrderId();
			if (selectedOrderId == 0)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần theo dõi.");
			}
			else
			{
				ShowOrderTracking(selectedOrderId);
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnCancelOrder_Click(object sender, EventArgs e)
	{
		try
		{
			int selectedOrderId = GetSelectedOrderId();
			if (selectedOrderId == 0)
			{
				MessageHelper.Error("Hãy chọn đơn hàng cần hủy.");
			}
			else if (MessageHelper.Confirm("Bạn có chắc muốn hủy đơn hàng này? Hệ thống sẽ hoàn lại tồn kho.") == DialogResult.Yes)
			{
				_orderRepository.CancelOrder(selectedOrderId, SessionContext.Current.User.Id, SessionContext.Current.IsAdmin);
				MessageHelper.Info("Đã hủy đơn hàng và hoàn lại tồn kho.");
				LoadOrders();
				LoadProducts();
				if (SessionContext.Current.IsAdmin)
				{
					LoadDashboard();
					LoadLowStockProducts();
				}
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnSaveProfile_Click(object sender, EventArgs e)
	{
		try
		{
			_userRepository.UpdateProfile(SessionContext.Current.User, _txtProfileFullName.Text, _txtProfilePhone.Text, _dtpProfileBirthday.Value, Convert.ToString(_cboProfileGender.Text));
			MessageHelper.Info("Cập nhật hồ sơ thành công.");
			SessionContext.Current.User.FullName = _txtProfileFullName.Text;
			SessionContext.Current.User.Phone = _txtProfilePhone.Text;
			FillCheckoutFromSession();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnChangePassword_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = DbHelper.GetDataTable("SELECT TOP 1 password FROM users WHERE id = @id", new SqlParameter("@id", SessionContext.Current.User.Id));
			if (dataTable.Rows.Count == 0)
			{
				MessageHelper.Error("Không tìm thấy tài khoản.");
				return;
			}
			string storedPassword = Convert.ToString(dataTable.Rows[0]["password"]);
			PasswordVerificationResult passwordVerificationResult = PasswordHelper.VerifyDetailed(_txtCurrentPassword.Text, storedPassword);
			if (passwordVerificationResult.HasInvalidStoredPassword)
			{
				MessageHelper.Error("Mật khẩu trong hệ thống không hợp lệ hoặc dữ liệu bị lỗi.");
				return;
			}
			if (!passwordVerificationResult.Success)
			{
				MessageHelper.Error("Mật khẩu hiện tại không đúng.");
				return;
			}
			if (string.IsNullOrWhiteSpace(_txtNewPassword.Text) || _txtNewPassword.Text.Length < 6)
			{
				MessageHelper.Error("Mật khẩu mới phải có ít nhất 6 ký tự.");
				return;
			}
			_userRepository.ChangePassword(SessionContext.Current.User.Id, _txtNewPassword.Text);
			_txtCurrentPassword.Clear();
			_txtNewPassword.Clear();
			MessageHelper.Info("Đổi mật khẩu thành công.");
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private DataRow GetSelectedAddressRow()
	{
		if (_gridUserAddresses == null || _gridUserAddresses.CurrentRow == null)
		{
			return null;
		}
		return (_gridUserAddresses.CurrentRow.DataBoundItem as DataRowView)?.Row;
	}

	private void EditSelectedAddress()
	{
		DataRow selectedAddressRow = GetSelectedAddressRow();
		if (selectedAddressRow == null)
		{
			MessageHelper.Error("Hãy chọn địa chỉ cần sửa.");
		}
		else
		{
			ShowAddressEditor(selectedAddressRow);
		}
	}

	private void DeleteSelectedAddress()
	{
		try
		{
			DataRow selectedAddressRow = GetSelectedAddressRow();
			if (selectedAddressRow == null)
			{
				MessageHelper.Error("Hãy chọn địa chỉ cần xóa.");
			}
			else if (MessageHelper.Confirm("Bạn có chắc muốn xóa địa chỉ này?") == DialogResult.Yes)
			{
				_userAddressRepository.Delete(Convert.ToInt32(selectedAddressRow["id"]), SessionContext.Current.User.Id);
				LoadUserAddresses();
				FillCheckoutFromSession();
				MessageHelper.Info("Đã xóa địa chỉ giao hàng.");
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void SetSelectedAddressDefault()
	{
		try
		{
			DataRow selectedAddressRow = GetSelectedAddressRow();
			if (selectedAddressRow == null)
			{
				MessageHelper.Error("Hãy chọn địa chỉ cần đặt mặc định.");
				return;
			}
			_userAddressRepository.SetDefault(Convert.ToInt32(selectedAddressRow["id"]), SessionContext.Current.User.Id);
			LoadUserAddresses();
			FillCheckoutFromSession();
			MessageHelper.Info("Đã đặt địa chỉ mặc định.");
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void ShowAddressEditor(DataRow row)
	{
		Form form = new Form();
		try
		{
			form.Text = ((row == null) ? "Thêm địa chỉ giao hàng" : "Sửa địa chỉ giao hàng");
			form.StartPosition = FormStartPosition.CenterParent;
			form.ClientSize = new Size(520, 390);
			form.BackColor = Color.White;
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
			form.MaximizeBox = false;
			form.MinimizeBox = false;
			int num = 24;
			TextBox txtFullName = CreateAddressTextBox(form, "Người nhận", num);
			num += 44;
			TextBox txtPhone = CreateAddressTextBox(form, "Điện thoại", num);
			num += 44;
			TextBox txtProvince = CreateAddressTextBox(form, "Tỉnh/TP", num);
			num += 44;
			TextBox txtDistrict = CreateAddressTextBox(form, "Quận/Huyện", num);
			num += 44;
			TextBox txtWard = CreateAddressTextBox(form, "Phường/Xã", num);
			num += 44;
			TextBox txtAddressLine = CreateAddressTextBox(form, "Địa chỉ", num, multiline: true);
			num += 76;
			CheckBox chkDefault = new CheckBox
			{
				Left = 150,
				Top = num,
				Width = 260,
				Text = "Đặt làm địa chỉ mặc định"
			};
			form.Controls.Add(chkDefault);
			if (row != null)
			{
				txtFullName.Text = DbHelper.ToText(row["full_name"]);
				txtPhone.Text = DbHelper.ToText(row["phone"]);
				txtProvince.Text = DbHelper.ToText(row["province"]);
				txtDistrict.Text = DbHelper.ToText(row["district"]);
				txtWard.Text = DbHelper.ToText(row["ward"]);
				txtAddressLine.Text = DbHelper.ToText(row["address_line"]);
				chkDefault.Checked = Convert.ToBoolean(row["is_default"]);
			}
			Button button = UiHelper.CreateActionButton("Lưu địa chỉ");
			button.Location = new Point(150, num + 42);
			button.Click += delegate
			{
				try
				{
					if (!ValidationHelper.HasRequiredText(txtFullName.Text, txtPhone.Text, txtProvince.Text, txtDistrict.Text, txtWard.Text, txtAddressLine.Text))
					{
						MessageHelper.Error("Vui lòng nhập đầy đủ thông tin địa chỉ.");
					}
					else if (!ValidationHelper.IsValidPhone(txtPhone.Text))
					{
						MessageHelper.Error("Số điện thoại không hợp lệ.");
					}
					else
					{
						int id = ((row != null) ? Convert.ToInt32(row["id"]) : 0);
						_userAddressRepository.Save(id, SessionContext.Current.User.Id, txtFullName.Text.Trim(), txtPhone.Text.Trim(), txtProvince.Text.Trim(), txtDistrict.Text.Trim(), txtWard.Text.Trim(), txtAddressLine.Text.Trim(), chkDefault.Checked);
						LoadUserAddresses();
						FillCheckoutFromSession();
						MessageHelper.Info((row == null) ? "Đã thêm địa chỉ giao hàng." : "Đã cập nhật địa chỉ giao hàng.");
						form.Close();
					}
				}
				catch (Exception ex)
				{
					MessageHelper.Error(ex.Message);
				}
			};
			form.Controls.Add(button);
			form.AcceptButton = button;
			form.ShowDialog(this);
		}
		finally
		{
			if (form != null)
			{
				((IDisposable)form).Dispose();
			}
		}
	}

	private static TextBox CreateAddressTextBox(Control parent, string label, int top, bool multiline = false)
	{
		parent.Controls.Add(CreateEditorLabel(label, 24, top));
		TextBox textBox = CreateEditorTextBox(150, top, 320, multiline);
		if (multiline)
		{
			textBox.Height = 58;
		}
		parent.Controls.Add(textBox);
		return textBox;
	}

	private void BtnSendContact_Click(object sender, EventArgs e)
	{
		try
		{
			_contactRepository.SaveContact(_txtContactFullName.Text, _txtContactPhone.Text, _txtContactMessage.Text);
			MessageHelper.Info("Gửi liên hệ thành công.");
			_txtContactMessage.Clear();
			if (SessionContext.Current.IsAdmin)
			{
				LoadAdminContacts();
				LoadDashboard();
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnSendReview_Click(object sender, EventArgs e)
	{
		try
		{
			_reviewRepository.SaveReview(SessionContext.Current.User.Id, _txtReviewContent.Text, Convert.ToInt32(_cboReviewRating.SelectedItem));
			MessageHelper.Info("Gửi đánh giá thành công.");
			_txtReviewContent.Clear();
			if (SessionContext.Current.IsAdmin)
			{
				LoadAdminReviews();
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnRegisterAffiliate_Click(object sender, EventArgs e)
	{
		try
		{
			string text = _affiliateRepository.RegisterAffiliate(SessionContext.Current.User.Id, SessionContext.Current.User.Username, _txtAffiliateBankName.Text, _txtAffiliateBankAccount.Text, _txtAffiliateBankOwner.Text);
			MessageHelper.Info("Đăng ký affiliate thành công. Mã giới thiệu của bạn: " + text);
			LoadAffiliateInfo();
			if (SessionContext.Current.IsAdmin)
			{
				LoadAdminAffiliates();
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void GridUsers_SelectionChanged(object sender, EventArgs e)
	{
		if (_gridUsers.CurrentRow != null)
		{
			_txtUserId.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["id"].Value);
			_txtUserUsername.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["username"].Value);
			_txtUserEmail.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["email"].Value);
			_txtUserFullName.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["full_name"].Value);
			_txtUserPhone.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["phone"].Value);
			_cboUserRole.Text = Convert.ToString(_gridUsers.CurrentRow.Cells["role"].Value);
			_chkUserLocked.Checked = Convert.ToBoolean(_gridUsers.CurrentRow.Cells["is_locked"].Value);
			_txtUserPassword.Clear();
		}
	}

	private void GridMessageUsers_SelectionChanged(object sender, EventArgs e)
	{
		if (_gridMessageUsers == null || _gridMessageUsers.CurrentRow == null)
		{
			_selectedMessageUserId = 0;
			return;
		}
		_selectedMessageUserId = Convert.ToInt32(_gridMessageUsers.CurrentRow.Cells["user_id"].Value);
		LoadConversation();
	}

	private int GetConversationUserId()
	{
		if (SessionContext.Current.IsAdmin)
		{
			return _selectedMessageUserId;
		}
		return _messageRepository.GetDefaultAdminId();
	}

	private void BtnSendMessage_Click(object sender, EventArgs e)
	{
		try
		{
			int conversationUserId = GetConversationUserId();
			if (conversationUserId <= 0)
			{
				MessageHelper.Error(SessionContext.Current.IsAdmin ? "Hãy chọn khách hàng cần nhắn tin." : "Chưa có tài khoản admin để nhận tin nhắn.");
				return;
			}
			_messageRepository.SendMessage(SessionContext.Current.User.Id, conversationUserId, _txtMessageContent.Text);
			_txtMessageContent.Clear();
			if (SessionContext.Current.IsAdmin)
			{
				LoadMessageUsers();
				_selectedMessageUserId = conversationUserId;
			}
			LoadConversation();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnSaveUser_Click(object sender, EventArgs e)
	{
		try
		{
			UserModel userModel = new UserModel
			{
				Id = ((!string.IsNullOrWhiteSpace(_txtUserId.Text)) ? Convert.ToInt32(_txtUserId.Text) : 0),
				Username = _txtUserUsername.Text,
				Email = _txtUserEmail.Text,
				Password = _txtUserPassword.Text,
				Role = Convert.ToString(_cboUserRole.SelectedItem),
				IsLocked = _chkUserLocked.Checked,
				FullName = _txtUserFullName.Text,
				Phone = _txtUserPhone.Text
			};
			_userRepository.Save(userModel);
			MessageHelper.Info((userModel.Id == 0) ? "Thêm người dùng thành công." : "Cập nhật người dùng thành công.");
			LoadUsers();
			LoadDashboard();
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void GridVouchers_SelectionChanged(object sender, EventArgs e)
	{
		if (!_suppressVoucherSelection && !_isCreatingVoucher && _gridVouchers.CurrentRow != null)
		{
			_isCreatingVoucher = false;
			_txtVoucherId.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["id"].Value);
			_txtVoucherCodeAdmin.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["code"].Value);
			_cboVoucherType.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["discount_type"].Value);
			_txtVoucherValue.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["discount_value"].Value);
			_txtVoucherMinOrder.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["min_order"].Value);
			_txtVoucherMaxUses.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["max_uses"].Value);
			_txtVoucherUsedCount.Text = Convert.ToString(_gridVouchers.CurrentRow.Cells["used_count"].Value);
			if (_gridVouchers.CurrentRow.Cells["expires_at"].Value != DBNull.Value)
			{
				_dtpVoucherExpires.Value = Convert.ToDateTime(_gridVouchers.CurrentRow.Cells["expires_at"].Value);
			}
			_chkVoucherActive.Checked = Convert.ToBoolean(_gridVouchers.CurrentRow.Cells["is_active"].Value);
		}
	}

	private void BtnSaveVoucher_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(_txtVoucherCodeAdmin.Text))
			{
				MessageHelper.Error("Mã giảm giá không được để trống.");
				return;
			}
			string text = _txtVoucherCodeAdmin.Text.Trim();
			if (!decimal.TryParse(_txtVoucherValue.Text, out var result) || result < 0m)
			{
				MessageHelper.Error("Giá trị voucher không hợp lệ.");
				return;
			}
			if (!decimal.TryParse(_txtVoucherMinOrder.Text, out var result2) || result2 < 0m)
			{
				MessageHelper.Error("Đơn hàng tối thiểu không hợp lệ.");
				return;
			}
			if (!int.TryParse(_txtVoucherMaxUses.Text, out var result3) || result3 < 0)
			{
				MessageHelper.Error("Số lượt sử dụng tối đa không hợp lệ.");
				return;
			}
			if (!int.TryParse(_txtVoucherUsedCount.Text, out var result4) || result4 < 0)
			{
				MessageHelper.Error("Số lượt đã dùng không hợp lệ.");
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("id", typeof(int));
			dataTable.Columns.Add("code", typeof(string));
			dataTable.Columns.Add("discount_type", typeof(string));
			dataTable.Columns.Add("discount_value", typeof(decimal));
			dataTable.Columns.Add("min_order", typeof(decimal));
			dataTable.Columns.Add("max_uses", typeof(int));
			dataTable.Columns.Add("used_count", typeof(int));
			dataTable.Columns.Add("expires_at", typeof(DateTime));
			dataTable.Columns.Add("is_active", typeof(bool));
			DataRow dataRow = dataTable.NewRow();
			dataRow["id"] = ((!_isCreatingVoucher) ? ((!string.IsNullOrWhiteSpace(_txtVoucherId.Text)) ? Convert.ToInt32(_txtVoucherId.Text) : 0) : 0);
			dataRow["code"] = text;
			dataRow["discount_type"] = Convert.ToString(_cboVoucherType.SelectedItem);
			dataRow["discount_value"] = result;
			dataRow["min_order"] = result2;
			dataRow["max_uses"] = result3;
			dataRow["used_count"] = result4;
			dataRow["expires_at"] = _dtpVoucherExpires.Value;
			dataRow["is_active"] = _chkVoucherActive.Checked;
			dataTable.Rows.Add(dataRow);
			bool flag = Convert.ToInt32(dataRow["id"]) == 0;
			_voucherRepository.Save(dataTable.Rows[0]);
			_isCreatingVoucher = false;
			if (_gridVouchers != null)
			{
				_gridVouchers.Enabled = true;
			}
			MessageHelper.Info(flag ? "Thêm voucher thành công." : "Cập nhật voucher thành công.");
			LoadVouchers(text);
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void BtnMarkContactDone_Click(object sender, EventArgs e)
	{
		try
		{
			if (_gridAdminContacts.CurrentRow != null)
			{
				_contactRepository.UpdateStatus(Convert.ToInt32(_gridAdminContacts.CurrentRow.Cells["id"].Value), "done");
				MessageHelper.Info("Đã cập nhật trạng thái liên hệ.");
				LoadAdminContacts();
				LoadDashboard();
			}
		}
		catch (Exception ex)
		{
			MessageHelper.Error(ex.Message);
		}
	}

	private void ClearUserEditor()
	{
		_txtUserId.Clear();
		_txtUserUsername.Clear();
		_txtUserEmail.Clear();
		_txtUserPassword.Clear();
		_txtUserFullName.Clear();
		_txtUserPhone.Clear();
		_chkUserLocked.Checked = false;
		_cboUserRole.SelectedIndex = 0;
	}

	private void ClearVoucherEditor(bool startCreate = false)
	{
		_isCreatingVoucher = startCreate;
		_suppressVoucherSelection = true;
		try
		{
			if (startCreate && _gridVouchers != null)
			{
				_gridVouchers.Enabled = false;
				_gridVouchers.ClearSelection();
				_gridVouchers.CurrentCell = null;
			}
		}
		finally
		{
			_suppressVoucherSelection = false;
		}
		_txtVoucherId.Clear();
		_txtVoucherCodeAdmin.Clear();
		_txtVoucherValue.Clear();
		_txtVoucherMinOrder.Text = "0";
		_txtVoucherMaxUses.Text = "1";
		_txtVoucherUsedCount.Text = "0";
		_cboVoucherType.SelectedIndex = 0;
		_dtpVoucherExpires.Value = DateTime.Today.AddDays(30.0);
		_chkVoucherActive.Checked = true;
		_txtVoucherCodeAdmin.Focus();
	}

	private void SelectVoucherByCode(string code)
	{
		if (_gridVouchers == null || string.IsNullOrWhiteSpace(code))
		{
			return;
		}
		foreach (DataGridViewRow item in (IEnumerable)_gridVouchers.Rows)
		{
			if (!item.IsNewRow)
			{
				object value = item.Cells["code"].Value;
				if (value != null && string.Equals(Convert.ToString(value), code, StringComparison.OrdinalIgnoreCase))
				{
					item.Selected = true;
					_gridVouchers.CurrentCell = item.Cells["code"];
					break;
				}
			}
		}
	}

	private static void AddCheckoutRow(TableLayoutPanel layout, string labelText, Control input, int rowIndex)
	{
		layout.RowCount = rowIndex + 1;
		layout.RowStyles.Add(new RowStyle(SizeType.Absolute, (input is TextBox { Multiline: not false }) ? 88f : 42f));
		Label control = new Label
		{
			Text = labelText,
			Dock = DockStyle.Fill,
			TextAlign = ContentAlignment.MiddleLeft,
			Font = UiHelper.NormalFont,
			ForeColor = UiHelper.TextColor,
			Margin = new Padding(0, 0, 14, 12)
		};
		input.Margin = new Padding(0, 0, 0, 12);
		input.Font = UiHelper.NormalFont;
		layout.Controls.Add(control, 0, rowIndex);
		layout.Controls.Add(input, 1, rowIndex);
	}

	private static Label CreateReportSummaryLabel(string text, int left)
	{
		return new Label
		{
			Left = left,
			Top = 10,
			Width = 252,
			Height = 92,
			Text = text,
			TextAlign = ContentAlignment.TopLeft,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			BackColor = UiHelper.SurfaceLightColor,
			ForeColor = UiHelper.TextColor,
			Padding = new Padding(16, 10, 12, 10),
			AutoEllipsis = false
		};
	}

	private static Panel CreateReportSectionPanel(int height, string title)
	{
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = height,
			BackColor = UiHelper.SurfaceColor,
			Padding = new Padding(14, 48, 14, 14),
			Margin = new Padding(0, 0, 0, 10)
		};
		panel.Controls.Add(new Label
		{
			Left = 16,
			Top = 8,
			Width = 900,
			Height = 38,
			Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
			Text = title,
			TextAlign = ContentAlignment.MiddleLeft,
			Font = new Font("Segoe UI", 12f, FontStyle.Bold),
			ForeColor = UiHelper.TextColor,
			BackColor = UiHelper.SurfaceColor,
			Padding = new Padding(2, 0, 0, 0)
		});
		return panel;
	}

	private static Legend CreateReportLegend(string name)
	{
		return new Legend(name)
		{
			Docking = Docking.Top,
			Alignment = StringAlignment.Near,
			BackColor = Color.Transparent,
			ForeColor = UiHelper.TextColor,
			Font = new Font("Segoe UI", 9f, FontStyle.Regular)
		};
	}

	private static void StyleReportChartArea(ChartArea area)
	{
		area.BackColor = UiHelper.SurfaceColor;
		area.BorderColor = UiHelper.BorderColor;
		area.AxisX.LineColor = UiHelper.BorderColor;
		area.AxisY.LineColor = UiHelper.BorderColor;
		area.AxisY2.LineColor = UiHelper.BorderColor;
		area.AxisX.MajorGrid.LineColor = Color.FromArgb(42, 54, 92);
		area.AxisY.MajorGrid.LineColor = Color.FromArgb(42, 54, 92);
		area.AxisY2.MajorGrid.LineColor = Color.FromArgb(42, 54, 92);
		area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
		area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
		area.AxisY2.LabelStyle.Font = new Font("Segoe UI", 8f);
		area.AxisX.LabelStyle.ForeColor = UiHelper.MutedTextColor;
		area.AxisY.LabelStyle.ForeColor = UiHelper.MutedTextColor;
		area.AxisY2.LabelStyle.ForeColor = UiHelper.MutedTextColor;
		area.AxisX.TitleForeColor = UiHelper.MutedTextColor;
		area.AxisY.TitleForeColor = UiHelper.MutedTextColor;
		area.AxisY2.TitleForeColor = UiHelper.MutedTextColor;
	}

	private static Label CreateDetailLabel(string label, string value, int top)
	{
		return new Label
		{
			Left = 0,
			Top = top,
			Width = 370,
			Height = 24,
			Text = label + ": " + (string.IsNullOrWhiteSpace(value) ? "-" : value),
			AutoEllipsis = true
		};
	}

	private void ApplyDashboardTheme()
	{
		foreach (TabPage tabPage in _mainTabs.TabPages)
		{
			tabPage.BackColor = UiHelper.BackgroundColor;
		}
		UiHelper.ApplyDashboardTheme(_mainTabs);
	}

	private static Label CreateEditorLabel(string text, int x, int y)
	{
		return new Label
		{
			Text = text,
			AutoSize = true,
			Left = x,
			Top = y + 5,
			Font = UiHelper.NormalFont,
			ForeColor = UiHelper.MutedTextColor
		};
	}

	private static TextBox CreateEditorTextBox(int x, int y, int width = 220, bool multiLine = false)
	{
		return new TextBox
		{
			Left = x,
			Top = y,
			Width = width,
			Height = (multiLine ? 70 : 30),
			Multiline = multiLine,
			ScrollBars = (multiLine ? ScrollBars.Vertical : ScrollBars.None),
			BorderStyle = BorderStyle.FixedSingle,
			Font = UiHelper.NormalFont
		};
	}

	private static Label CreateSummaryLabel(int x, int y, string text)
	{
		return new Label
		{
			Left = x,
			Top = y,
			Width = 420,
			Text = text,
			Font = new Font("Segoe UI", 12f, FontStyle.Bold)
		};
	}

	private static string SafeText(string value)
	{
		return string.IsNullOrWhiteSpace(value) ? "-" : value;
	}

	private static string FormatCurrency(decimal value)
	{
		return $"{value:N0} đ";
	}

	private static string FormatPaymentMethod(string paymentMethod)
	{
		return (paymentMethod ?? string.Empty).Trim().ToLowerInvariant() switch
		{
			"cod" => "COD",
			"momo" => "MoMo",
			"bank_transfer" => "Chuyển khoản",
			_ => SafeText(paymentMethod),
		};
	}

	private static void DrawTableCell(Graphics g, string text, Font font, int x, int y, int width, int height, StringAlignment alignment)
	{
		RectangleF layoutRectangle = new RectangleF(x + 4, y + 4, Math.Max(1, width - 8), Math.Max(1, height - 8));
		StringFormat format = new StringFormat
		{
			Alignment = alignment,
			LineAlignment = StringAlignment.Center,
			Trimming = StringTrimming.EllipsisCharacter
		};
		g.DrawString(text, font, Brushes.Black, layoutRectangle, format);
	}
}
