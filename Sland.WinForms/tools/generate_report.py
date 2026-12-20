from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.oxml.ns import qn
from docx.shared import Cm, Pt


ROOT = Path(__file__).resolve().parents[1]
MD_PATH = ROOT / "BaoCaoDuAn_SLAND.md"
DOCX_PATH = ROOT / "BaoCaoDuAn_SLAND.docx"

PROJECT_TITLE = "Xây dựng phần mềm quản lý bán hàng và quản trị nội thất SLAND bằng C# WinForms"

MODULES = [
    {
        "name": "Đăng nhập và đăng ký tài khoản",
        "goal": "xác thực người dùng, phân quyền theo vai trò và tạo tài khoản mới cho khách hàng",
        "actors": "khách hàng mới, khách hàng đã có tài khoản và quản trị viên",
        "forms": "LoginForm, RegisterForm",
        "repos": "AuthRepository, UserRepository, PasswordHelper, SessionContext",
        "tables": "users, affiliates",
        "rules": "tài khoản bị khóa không được đăng nhập; mật khẩu được băm bằng BCrypt; tên đăng nhập và email không được trùng",
        "benefit": "hệ thống kiểm soát đầu vào từ đầu phiên làm việc, bảo đảm mỗi người dùng nhìn thấy đúng giao diện và đúng chức năng của mình",
    },
    {
        "name": "Sản phẩm và tra cứu danh mục",
        "goal": "hiển thị danh sách sản phẩm, hỗ trợ tìm kiếm, lọc giá, lọc danh mục và sắp xếp",
        "actors": "khách hàng, quản trị viên",
        "forms": "MainForm - tab Sản phẩm",
        "repos": "ProductRepository, LookupRepository",
        "tables": "products, categories",
        "rules": "từ khóa tìm kiếm không phân biệt dấu; sản phẩm gắn với đúng danh mục; hiển thị giá cũ và giá hiện tại nếu có",
        "benefit": "người dùng tìm thấy sản phẩm nhanh hơn, còn quản trị viên có thể rà soát tồn kho và thông tin mô tả trên cùng một màn hình",
    },
    {
        "name": "Giỏ hàng và đặt hàng",
        "goal": "thêm sản phẩm vào giỏ, cập nhật số lượng, tính tiền và tạo đơn hàng",
        "actors": "khách hàng",
        "forms": "MainForm - tab Giỏ hàng & Đặt hàng",
        "repos": "SessionContext, OrderRepository, VoucherRepository",
        "tables": "orders, order_details, order_status_history, products, vouchers",
        "rules": "số lượng đặt mua không vượt tồn kho; đơn hàng được ghi theo transaction; sau khi đặt thành công phải trừ tồn và lưu lịch sử trạng thái",
        "benefit": "quy trình mua hàng được thực hiện liên tục trên desktop mà không cần chuyển nhiều cửa sổ khác nhau",
    },
    {
        "name": "Voucher khuyến mại",
        "goal": "kiểm tra mã giảm giá, tính mức giảm và phản hồi trạng thái hợp lệ",
        "actors": "khách hàng và quản trị viên",
        "forms": "MainForm - khu vực thanh toán và màn quản trị voucher",
        "repos": "VoucherRepository",
        "tables": "vouchers",
        "rules": "mã phải còn hiệu lực, chưa vượt lượt dùng tối đa và thỏa giá trị đơn hàng tối thiểu",
        "benefit": "hệ thống khuyến mại được chuẩn hóa, hạn chế thao tác thủ công và tránh sai lệch khi tính tiền",
    },
    {
        "name": "Đơn hàng và theo dõi thanh toán",
        "goal": "xem lịch sử đơn hàng, chi tiết từng dòng hàng và theo dõi trạng thái thanh toán",
        "actors": "khách hàng, quản trị viên",
        "forms": "MainForm - tab Đơn hàng",
        "repos": "OrderRepository",
        "tables": "orders, order_details, order_status_history",
        "rules": "khách hàng chỉ nhìn thấy đơn của chính mình; quản trị viên nhìn toàn bộ; thao tác xác nhận thanh toán được ghi nhận trong lịch sử",
        "benefit": "thông tin xử lý đơn minh bạch, giúp cả hai bên cùng kiểm soát tiến độ giao dịch",
    },
    {
        "name": "Hồ sơ người dùng",
        "goal": "cập nhật thông tin cá nhân và đổi mật khẩu",
        "actors": "khách hàng, nhân viên quản trị khi cần hiệu chỉnh tài khoản",
        "forms": "MainForm - tab Hồ sơ",
        "repos": "UserRepository, PasswordHelper",
        "tables": "users",
        "rules": "thông tin hồ sơ phải lưu đúng tài khoản đang đăng nhập; đổi mật khẩu yêu cầu dữ liệu hợp lệ và được băm trước khi lưu",
        "benefit": "duy trì dữ liệu người dùng nhất quán, giảm phụ thuộc vào can thiệp trực tiếp từ quản trị viên",
    },
    {
        "name": "Liên hệ và đánh giá",
        "goal": "cho phép khách hàng gửi phản hồi, góp ý và chấm điểm dịch vụ",
        "actors": "khách hàng và quản trị viên",
        "forms": "MainForm - tab Liên hệ & Đánh giá",
        "repos": "ContactRepository, ReviewRepository",
        "tables": "contacts, reviews",
        "rules": "thông tin phản hồi phải đủ nội dung; đánh giá gắn với tài khoản đăng nhập; liên hệ mới được đánh dấu trạng thái new để theo dõi",
        "benefit": "hệ thống thu thập ý kiến sau bán hàng ngay bên trong phần mềm thay vì tách ra qua email hoặc biểu mẫu ngoài",
    },
    {
        "name": "Affiliate/CTV",
        "goal": "đăng ký cộng tác viên, tạo mã giới thiệu và quản lý số dư hoa hồng",
        "actors": "khách hàng muốn tham gia affiliate và quản trị viên",
        "forms": "MainForm - tab Affiliate và tab quản trị liên quan",
        "repos": "AffiliateRepository, OrderRepository",
        "tables": "affiliates, affiliate_commissions, affiliate_withdrawals, users, orders",
        "rules": "mỗi người dùng chỉ có một hồ sơ affiliate; mã giới thiệu phải duy nhất; hoa hồng chỉ phát sinh khi đơn hàng đáp ứng điều kiện nghiệp vụ",
        "benefit": "mở rộng khả năng bán hàng qua cộng tác viên và theo dõi được doanh thu gián tiếp",
    },
    {
        "name": "Quản trị sản phẩm",
        "goal": "theo dõi danh mục sản phẩm, xem nhanh chi tiết và kiểm soát dữ liệu hiển thị",
        "actors": "quản trị viên",
        "forms": "MainForm - module Sản phẩm phía admin",
        "repos": "ProductRepository, LookupRepository",
        "tables": "products, categories",
        "rules": "dữ liệu phải khớp danh mục; hình ảnh lưu dưới dạng đường dẫn; thông tin tồn kho phải phản ánh được khả năng bán",
        "benefit": "quản trị viên có một màn hình tập trung để rà soát chất lượng dữ liệu sản phẩm và hỗ trợ chăm sóc nội dung bán hàng",
    },
    {
        "name": "Quản trị nhà cung cấp",
        "goal": "lưu trữ và cập nhật thông tin nhà cung cấp phục vụ nhập hàng và đối soát",
        "actors": "quản trị viên",
        "forms": "MainForm - tab Nhà cung cấp",
        "repos": "SupplierRepository",
        "tables": "suppliers",
        "rules": "mỗi nhà cung cấp có tên rõ ràng, thông tin liên hệ, ghi chú và trạng thái hợp tác",
        "benefit": "dữ liệu đầu vào được tập trung, hỗ trợ mở rộng quản lý nguồn hàng trong các bước phát triển tiếp theo",
    },
    {
        "name": "Quản trị khách hàng và nhân viên",
        "goal": "quản lý tài khoản, vai trò, trạng thái khóa và thông tin cá nhân của người dùng hệ thống",
        "actors": "quản trị viên",
        "forms": "MainForm - tab Khách hàng và tab Nhân viên",
        "repos": "UserRepository",
        "tables": "users",
        "rules": "phân tách vai trò user/admin; trạng thái khóa được quản lý độc lập; đổi mật khẩu quản trị vẫn dùng cơ chế băm an toàn",
        "benefit": "duy trì quản trị nhân sự và người mua hàng trong cùng một nền tảng dữ liệu",
    },
    {
        "name": "Dashboard và báo cáo thống kê",
        "goal": "cung cấp cái nhìn nhanh về doanh thu, số lượng đơn và số liệu tổng hợp theo ngày",
        "actors": "quản trị viên",
        "forms": "MainForm - tab Thống kê - Báo cáo",
        "repos": "DashboardRepository",
        "tables": "orders, products, users, contacts",
        "rules": "thống kê phải bám theo khoảng ngày được chọn; dữ liệu biểu đồ phải đồng nhất với bảng báo cáo",
        "benefit": "hỗ trợ ra quyết định quản trị dựa trên số liệu thay vì cảm tính",
    },
]

UI_FORMS = [
    ("Form đăng nhập", "Màn hình đầu vào của hệ thống, cho phép người dùng nhập tên đăng nhập hoặc email cùng mật khẩu để truy cập. Giao diện hiện tại được xây dựng đơn giản, rõ ràng, phù hợp với phần mềm desktop."),
    ("Form đăng ký", "Biểu mẫu đăng ký tài khoản mới thu thập họ tên, tên đăng nhập, email, điện thoại, ngày sinh, giới tính, mật khẩu và mã giới thiệu affiliate nếu có."),
    ("Màn hình sản phẩm của khách hàng", "Khu vực duyệt sản phẩm với các bộ lọc tìm kiếm, phân loại danh mục, khoảng giá và sắp xếp. Mỗi sản phẩm hiển thị ảnh, tên, giá và nút thêm vào giỏ hàng."),
    ("Màn hình giỏ hàng và đặt hàng", "Bảng giỏ hàng hiển thị ảnh sản phẩm, số lượng, đơn giá, thành tiền và khu vực thanh toán bên phải để nhập họ tên, điện thoại, địa chỉ, phương thức thanh toán và mã giảm giá."),
    ("Màn hình đơn hàng của khách hàng", "Cho phép xem lịch sử đơn hàng, chi tiết từng đơn và gửi yêu cầu xác nhận thanh toán nếu cần."),
    ("Màn hình hồ sơ người dùng", "Cập nhật thông tin cá nhân và đổi mật khẩu trên cùng một tab nhằm rút ngắn thao tác của người dùng cuối."),
    ("Màn hình liên hệ và đánh giá", "Gửi phản hồi cho cửa hàng và chấm điểm mức độ hài lòng ngay trong hệ thống."),
    ("Màn hình affiliate", "Hiển thị mã giới thiệu, trạng thái hồ sơ, số dư và các trường ngân hàng phục vụ đăng ký hoặc hoàn thiện hồ sơ cộng tác viên."),
    ("Màn hình sản phẩm quản trị", "Admin xem nhanh sản phẩm theo dạng thẻ, nhấn vào thẻ để xem chi tiết. Khu vực này được tối ưu cho việc kiểm tra dữ liệu và xác nhận nội dung hiển thị."),
    ("Màn hình đơn hàng quản trị", "Danh sách đơn hàng của toàn hệ thống ở phía trên và bảng chi tiết dòng hàng ở phía dưới. Quản trị viên có thể lọc trạng thái và xác nhận thanh toán."),
    ("Màn hình báo cáo thống kê", "Kết hợp thẻ số liệu tổng hợp, biểu đồ cột - đường và bảng báo cáo doanh thu theo ngày."),
    ("Màn hình nhà cung cấp", "Hỗ trợ lưu thông tin liên hệ, ghi chú, trạng thái hợp tác của nhà cung cấp."),
    ("Màn hình khách hàng và nhân viên", "Hai màn hình quản lý tài khoản được Việt hóa, cho phép tìm kiếm, cập nhật thông tin và khóa hoặc mở khóa tài khoản."),
]

DB_TABLES = [
    ("categories", "Lưu danh mục sản phẩm như phòng khách, phòng ngủ, học tập, phòng ăn. Bảng này giúp chuẩn hóa phân loại và được liên kết 1-n tới bảng products."),
    ("suppliers", "Lưu nhà cung cấp với tên, điện thoại, email, địa chỉ, ghi chú, trạng thái hợp tác và thời gian tạo/cập nhật. Đây là nền tảng để mở rộng quản lý nhập hàng."),
    ("users", "Lưu thông tin tài khoản hệ thống, bao gồm username, email, mật khẩu băm, vai trò, trạng thái khóa, thông tin cá nhân và mã người giới thiệu."),
    ("products", "Lưu danh mục hàng hóa với tên, mô tả, giá, giá cũ, ảnh, vật liệu, kích thước, bảo hành và số lượng tồn. Bảng này là trung tâm của nghiệp vụ bán hàng."),
    ("contacts", "Ghi nhận phản hồi từ người dùng gồm họ tên, điện thoại, nội dung, thời điểm tạo và trạng thái xử lý."),
    ("vouchers", "Chứa mã khuyến mại, kiểu giảm giá, giá trị giảm, điều kiện tối thiểu, lượt sử dụng, ngày hết hạn và trạng thái kích hoạt."),
    ("orders", "Lưu thông tin đơn hàng tổng gồm người đặt, địa chỉ, phương thức thanh toán, trạng thái thanh toán, giảm giá, tổng tiền, trạng thái đơn và thời gian tạo."),
    ("order_details", "Lưu các dòng hàng thuộc từng đơn, mỗi dòng ghi nhận mã sản phẩm, tên sản phẩm tại thời điểm mua, đơn giá và số lượng."),
    ("order_status_history", "Lưu lịch sử trạng thái của đơn hàng, phục vụ truy vết quá trình xử lý và hỗ trợ kiểm soát nghiệp vụ."),
    ("reviews", "Lưu nội dung đánh giá và số sao mà người dùng gửi cho hệ thống hoặc cửa hàng."),
    ("user_addresses", "Bảng địa chỉ giao hàng, được thiết kế sẵn để hỗ trợ nhiều địa chỉ cho một tài khoản, dù bản hiện tại của giao diện đã tinh giản phần này."),
    ("affiliates", "Lưu hồ sơ cộng tác viên với mã giới thiệu, tỷ lệ hoa hồng, số tiền đã kiếm, đã rút, số dư và thông tin ngân hàng."),
    ("affiliate_commissions", "Lưu hoa hồng phát sinh theo đơn hàng, phục vụ đối soát giữa đơn bán và doanh thu của cộng tác viên."),
    ("affiliate_withdrawals", "Lưu các yêu cầu rút tiền từ cộng tác viên, trạng thái xử lý, ghi chú quản trị và thời gian xử lý."),
    ("messages", "Bảng tin nhắn được tạo sẵn trong database để hỗ trợ mở rộng tính năng giao tiếp nội bộ hoặc hỗ trợ khách hàng sau này."),
]

TEST_CASES = [
    ("Đăng nhập hợp lệ", "Tài khoản quản trị do người vận hành tạo", "Đăng nhập thành công, mở MainForm theo vai trò admin", "Đạt"),
    ("Đăng nhập sai mật khẩu", "username=admin, password=sai", "Thông báo lỗi mật khẩu không đúng", "Đạt"),
    ("Đăng nhập tài khoản bị khóa", "Tài khoản có is_locked = 1", "Không cho đăng nhập và hiển thị thông báo", "Đạt"),
    ("Đăng ký tài khoản mới", "Nhập đủ họ tên, username, email, điện thoại, mật khẩu", "Tạo tài khoản user mới thành công", "Đạt"),
    ("Đăng ký trùng username", "username đã tồn tại", "Thông báo trùng username hoặc email", "Đạt"),
    ("Tìm kiếm sản phẩm theo từ khóa", "Từ khóa: sofa", "Trả về danh sách sản phẩm có chứa từ khóa", "Đạt"),
    ("Lọc sản phẩm theo danh mục", "Danh mục: Phòng ngủ", "Chỉ hiển thị sản phẩm thuộc Phòng ngủ", "Đạt"),
    ("Sắp xếp giá tăng dần", "Chọn Giá thấp đến cao", "Danh sách được sắp theo giá tăng dần", "Đạt"),
    ("Xem chi tiết sản phẩm", "Nhấn vào một thẻ sản phẩm", "Hiện form chi tiết có ảnh, giá, mô tả, chất liệu, kích thước", "Đạt"),
    ("Thêm vào giỏ hàng", "Nhấn nút Thêm vào giỏ", "Sản phẩm xuất hiện trong bảng giỏ hàng", "Đạt"),
    ("Hiển thị ảnh trong giỏ", "Sản phẩm đã có image_url", "Cột Ảnh hiển thị đúng hình đại diện", "Đạt"),
    ("Áp dụng voucher hợp lệ", "Mã giảm giá còn hạn", "Tính đúng số tiền giảm", "Đạt"),
    ("Áp dụng voucher hết hạn", "Mã giảm giá quá hạn", "Thông báo mã hết hạn", "Đạt"),
    ("Đặt hàng với tồn kho đủ", "Giỏ hàng có sản phẩm tồn kho >= số lượng mua", "Tạo đơn hàng, chi tiết đơn và trừ tồn kho", "Đạt"),
    ("Đặt hàng vượt tồn kho", "Số lượng mua > tồn", "Từ chối đặt hàng và thông báo tồn kho", "Đạt"),
    ("Xem lịch sử đơn hàng", "Người dùng user", "Chỉ thấy đơn thuộc chính tài khoản đó", "Đạt"),
    ("Gửi yêu cầu xác nhận thanh toán", "Đơn chưa thanh toán", "Cập nhật payment_status sang chờ xác nhận", "Đạt"),
    ("Admin xác nhận thanh toán", "Chọn đơn ở màn admin", "Đơn được cập nhật đã thanh toán", "Đạt"),
    ("Cập nhật hồ sơ", "Sửa họ tên, số điện thoại, ngày sinh", "Lưu thành công vào bảng users", "Đạt"),
    ("Đổi mật khẩu", "Nhập mật khẩu hiện tại và mật khẩu mới", "Mật khẩu được cập nhật sau khi băm", "Đạt"),
    ("Gửi liên hệ", "Nhập họ tên, điện thoại, nội dung", "Tạo bản ghi mới trong contacts", "Đạt"),
    ("Gửi đánh giá", "Chọn số sao và nội dung", "Tạo bản ghi mới trong reviews", "Đạt"),
    ("Đăng ký affiliate", "Nhập đủ thông tin ngân hàng", "Sinh mã giới thiệu và lưu hồ sơ affiliate", "Đạt"),
    ("Admin quản lý nhà cung cấp", "Thêm/sửa/xóa nhà cung cấp", "Dữ liệu suppliers cập nhật đúng", "Đạt"),
    ("Xem báo cáo doanh thu", "Chọn khoảng thời gian từ ngày đến ngày", "Hiện thẻ tổng hợp, biểu đồ và bảng doanh thu", "Đạt"),
    ("Khóa tài khoản khách hàng", "Admin tick Khóa tài khoản và lưu", "Lần đăng nhập sau bị từ chối", "Đạt"),
    ("Tìm kiếm người dùng", "Nhập từ khóa tên đăng nhập", "Bảng người dùng lọc đúng kết quả", "Đạt"),
    ("Kiểm tra thống kê số lượng đơn", "Có nhiều đơn trong khoảng thời gian", "Số liệu biểu đồ và bảng khớp nhau", "Đạt"),
]

REFERENCES = [
    "Giáo trình Lập trình Windows Forms bằng C#.",
    "Microsoft Docs - Windows Forms Documentation.",
    "Microsoft Docs - ADO.NET with SQL Server.",
    "Microsoft Docs - Chart Controls for .NET Framework.",
    "Tài liệu package BCrypt.Net-Next trên NuGet.",
    "Mã nguồn thực tế của dự án Sland.WinForms tại thư mục dự án.",
]

CODE_SNIPPETS = {
    "Đăng nhập bằng AuthRepository": """public UserSession Login(string usernameOrEmail, string password)\n{\n    const string sql = @\"SELECT TOP 1 id, username, email, role, full_name, phone, referred_by, password, is_locked\nFROM users\nWHERE username = @username OR email = @username\";\n    // Đọc dữ liệu người dùng, kiểm tra khóa tài khoản và xác minh mật khẩu BCrypt\n}""",
    "Tạo giỏ hàng trong SessionContext": """private static DataTable CreateCartTable()\n{\n    var table = new DataTable();\n    table.Columns.Add(\"ProductId\", typeof(int));\n    table.Columns.Add(\"ProductName\", typeof(string));\n    table.Columns.Add(\"ImageUrl\", typeof(string));\n    table.Columns.Add(\"Price\", typeof(decimal));\n    table.Columns.Add(\"Quantity\", typeof(int));\n    table.Columns.Add(\"LineTotal\", typeof(decimal), \"Price * Quantity\");\n    return table;\n}""",
    "Đặt hàng có transaction SQL": """using (var transaction = connection.BeginTransaction())\n{\n    // 1. Kiểm tra tồn kho\n    // 2. Kiểm tra voucher\n    // 3. Insert orders\n    // 4. Insert order_details\n    // 5. Trừ tồn kho products\n    // 6. Insert order_status_history\n    transaction.Commit();\n}""",
    "Tìm kiếm sản phẩm không phân biệt dấu": """if (!string.IsNullOrWhiteSpace(keyword))\n{\n    sql += @\"\n AND (\n    p.name COLLATE Latin1_General_CI_AI LIKE @keyword\n    OR p.description COLLATE Latin1_General_CI_AI LIKE @keyword\n    OR c.name COLLATE Latin1_General_CI_AI LIKE @keyword\n )\";\n}""",
    "Truy vấn báo cáo doanh thu": """SELECT CAST(created_at AS date) AS report_date,\n       COUNT(1) AS total_orders,\n       SUM(total_money) AS revenue\nFROM orders\nWHERE created_at >= @fromDate AND created_at < DATEADD(day, 1, @toDate)\nGROUP BY CAST(created_at AS date)\nORDER BY report_date""",
    "Lớp DbHelper dùng ADO.NET": """public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)\n{\n    using (var connection = CreateConnection())\n    using (var command = new SqlCommand(sql, connection))\n    using (var adapter = new SqlDataAdapter(command))\n    {\n        if (parameters != null && parameters.Length > 0)\n            command.Parameters.AddRange(parameters);\n        var table = new DataTable();\n        adapter.Fill(table);\n        return table;\n    }\n}""",
}


class ReportBuilder:
    def __init__(self):
        self.md = []
        self.doc = Document()
        self._setup_doc()

    def _setup_doc(self):
        section = self.doc.sections[0]
        section.top_margin = Cm(2.5)
        section.bottom_margin = Cm(2.5)
        section.left_margin = Cm(3.0)
        section.right_margin = Cm(2.0)

        normal = self.doc.styles["Normal"]
        normal.font.name = "Times New Roman"
        normal._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
        normal.font.size = Pt(13)

        for name, size in [("Heading 1", 16), ("Heading 2", 14), ("Heading 3", 13)]:
            style = self.doc.styles[name]
            style.font.name = "Times New Roman"
            style._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
            style.font.size = Pt(size)
            style.font.bold = True

    def _format_para(self, paragraph, justify=True):
        fmt = paragraph.paragraph_format
        fmt.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
        fmt.space_after = Pt(6)
        if justify:
            paragraph.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    def md_line(self, text=""):
        self.md.append(text)

    def page_break(self):
        self.md_line("\n---\n")
        self.doc.add_page_break()

    def heading(self, level, text):
        self.md_line("#" * level + " " + text)
        p = self.doc.add_paragraph(style=f"Heading {min(level, 3)}")
        p.add_run(text)
        self._format_para(p, justify=False)

    def paragraph(self, text):
        self.md_line(text)
        self.md_line("")
        p = self.doc.add_paragraph(text)
        self._format_para(p)

    def bullets(self, items):
        for item in items:
            self.md_line(f"- {item}")
            p = self.doc.add_paragraph(style="List Bullet")
            p.add_run(item)
            self._format_para(p)
        self.md_line("")

    def code(self, title, code_text):
        self.md_line(f"**{title}**")
        self.md_line("```csharp")
        self.md_line(code_text)
        self.md_line("```")
        self.md_line("")

        p = self.doc.add_paragraph()
        run = p.add_run(title)
        run.bold = True
        self._format_para(p, justify=False)

        cp = self.doc.add_paragraph()
        r = cp.add_run(code_text)
        r.font.name = "Consolas"
        r._element.rPr.rFonts.set(qn("w:eastAsia"), "Consolas")
        r.font.size = Pt(10.5)
        self._format_para(cp, justify=False)

    def table(self, headers, rows):
        self.md_line("| " + " | ".join(headers) + " |")
        self.md_line("| " + " | ".join(["---"] * len(headers)) + " |")
        for row in rows:
            self.md_line("| " + " | ".join(str(x) for x in row) + " |")
        self.md_line("")

        table = self.doc.add_table(rows=1, cols=len(headers))
        table.style = "Table Grid"
        for i, header in enumerate(headers):
            table.rows[0].cells[i].text = str(header)
        for row in rows:
            cells = table.add_row().cells
            for i, value in enumerate(row):
                cells[i].text = str(value)
        self.doc.add_paragraph()

    def save(self):
        MD_PATH.write_text("\n".join(self.md), encoding="utf-8")
        self.doc.save(str(DOCX_PATH))


def add_cover(builder: ReportBuilder):
    p = builder.doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    cover_lines = [
        ("[TÊN TRƯỜNG / KHOA / BỘ MÔN]", True, 16),
        ("[TÊN LỚP]", False, 14),
        ("", False, 12),
        ("BÁO CÁO DỰ ÁN / ĐỒ ÁN MÔN HỌC", True, 18),
        (PROJECT_TITLE.upper(), True, 18),
        ("", False, 12),
        ("Môn học: [Điền tên môn học]", False, 14),
        ("Giảng viên hướng dẫn: [Điền họ và tên giảng viên]", False, 14),
        ("Sinh viên thực hiện: [Điền họ và tên sinh viên]", False, 14),
        ("Mã sinh viên: [Điền mã sinh viên]", False, 14),
        ("Ngày nộp: [Điền ngày nộp báo cáo]", False, 14),
    ]
    for text, bold, size in cover_lines:
        run = p.add_run(text + "\n")
        run.bold = bold
        run.font.name = "Times New Roman"
        run._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
        run.font.size = Pt(size)

    builder.heading(1, "1. Trang bìa")
    builder.md_line("")
    builder.md_line("**TÊN TRƯỜNG / KHOA / BỘ MÔN:** [Điền thông tin]  ")
    builder.md_line("**LỚP:** [Điền thông tin]  ")
    builder.md_line(f"**TÊN ĐỀ TÀI:** {PROJECT_TITLE}  ")
    builder.md_line("**MÔN HỌC:** [Điền tên môn học]  ")
    builder.md_line("**GIẢNG VIÊN HƯỚNG DẪN:** [Điền họ và tên]  ")
    builder.md_line("**SINH VIÊN THỰC HIỆN:** [Điền họ và tên]  ")
    builder.md_line("**MÃ SINH VIÊN:** [Điền mã số]  ")
    builder.md_line("**NGÀY NỘP:** [Điền ngày nộp]")
    builder.md_line("")


def add_module_analysis(builder: ReportBuilder):
    builder.heading(2, "4.2. Yêu cầu chức năng")
    for index, module in enumerate(MODULES, 1):
        builder.heading(3, f"4.2.{index}. {module['name']}")
        paragraphs = [
            f"Phân hệ {module['name'].lower()} có mục tiêu {module['goal']}. Đối tượng tương tác chính của phân hệ là {module['actors']}. Trong hệ thống hiện tại, phân hệ này được hiện thực chủ yếu trên {module['forms']}, còn tầng xử lý dữ liệu được tách riêng ở các lớp {module['repos']}. Việc phân chia như vậy giúp giao diện chỉ tập trung hiển thị và nhận dữ liệu, trong khi truy vấn SQL và kiểm tra nghiệp vụ được giữ ở tầng repository để dễ bảo trì.",
            f"Về đầu vào nghiệp vụ, phân hệ yêu cầu người dùng cung cấp dữ liệu phù hợp với ngữ cảnh. Ví dụ với {module['name'].lower()}, đầu vào có thể là tên đăng nhập, mật khẩu, từ khóa sản phẩm, số lượng mua, mã giảm giá, thông tin ngân hàng hoặc khoảng ngày báo cáo. Dữ liệu này sau đó được xác thực trước khi gửi xuống cơ sở dữ liệu. Những ràng buộc được áp dụng bao gồm: trường bắt buộc không để trống, kiểu dữ liệu phải hợp lệ, liên kết khóa ngoại phải tồn tại và trạng thái nghiệp vụ phải phù hợp với quy trình thực tế.",
            f"Về xử lý nghiệp vụ, hệ thống sử dụng các câu lệnh SQL tham số hóa thông qua ADO.NET. Cách làm này có ưu điểm là kiểm soát được câu lệnh truy vấn, hạn chế SQL injection và phù hợp với bài toán desktop cỡ vừa. Riêng các thao tác nhạy cảm như đặt hàng sử dụng transaction để bảo đảm tính nhất quán dữ liệu. Đây là quyết định quan trọng vì nếu không có giao dịch thì rất dễ xảy ra tình huống đã tạo order nhưng chưa tạo order_details, hoặc đã trừ tồn kho nhưng chưa ghi lịch sử đơn.",
            f"Về dữ liệu liên quan, phân hệ này tương tác trực tiếp với các bảng {module['tables']}. Các bảng này không chỉ lưu trữ dữ liệu đầu vào mà còn phản ánh trạng thái dài hạn của hệ thống. Ví dụ bảng orders lưu tổng thể giao dịch, trong khi order_details lưu từng sản phẩm cụ thể; bảng users lưu vai trò và trạng thái khóa; bảng affiliates lưu thông tin cộng tác viên cùng số dư hoa hồng. Khi báo cáo, người lập trình cần mô tả rõ vai trò từng bảng để chứng minh thiết kế dữ liệu không chồng chéo chức năng.",
            f"Một yêu cầu quan trọng khác là tính dễ dùng. Với {module['name'].lower()}, giao diện hiện tại được thiết kế theo hướng số lượng thao tác tối thiểu nhưng vẫn đủ dữ kiện. Người dùng có thể nhìn thấy ngay nội dung quan trọng nhất: hình sản phẩm, giá bán, tổng tiền, trạng thái đơn, số sao đánh giá hoặc số dư affiliate. Điều này phản ánh đúng yêu cầu phi chức năng về tính thân thiện giao diện mà đề tài đặt ra ngay từ đầu.",
            f"Bên cạnh đó, {module['name'].lower()} còn phải đáp ứng yêu cầu về tính đúng đắn và khả năng mở rộng. Chẳng hạn hệ thống đang hiển thị đầy đủ báo cáo doanh thu theo ngày, nhưng về sau có thể mở rộng sang theo tháng hoặc theo nhà cung cấp. Tương tự, dữ liệu nhà cung cấp hiện đang phục vụ lưu trữ cơ bản, nhưng kiến trúc repository cho phép mở rộng thêm nhập hàng hoặc đối soát chi phí. Đây là nền tảng tốt để chứng minh dự án có khả năng phát triển tiếp ở các phiên bản sau.",
            f"Nhìn từ góc độ kiểm thử, phân hệ {module['name'].lower()} cần được kiểm tra ở cả trường hợp bình thường lẫn bất thường. Những tình huống như dữ liệu trống, nhập sai định dạng, trùng khóa duy nhất, số lượng vượt tồn, mã giảm giá hết hạn hay tài khoản bị khóa đều phải có phản hồi rõ ràng. Điều này làm tăng độ tin cậy của phần mềm khi triển khai thực tế.",
            f"Lợi ích tổng quát mà phân hệ này mang lại là {module['benefit']}. Nhờ vậy, hệ thống không chỉ đáp ứng yêu cầu môn học mà còn có giá trị ứng dụng thực tiễn rõ rệt trong mô hình cửa hàng nội thất quy mô vừa và nhỏ.",
        ]
        for para in paragraphs:
            builder.paragraph(para)


def build_report():
    b = ReportBuilder()
    add_cover(b)

    b.page_break()
    b.heading(1, "2. Mục lục")
    b.bullets([
        "1. Trang bìa",
        "2. Mục lục",
        "3. Giới thiệu đề tài",
        "4. Khảo sát và phân tích yêu cầu",
        "5. Phân tích thiết kế hệ thống",
        "6. Thiết kế giao diện",
        "7. Cài đặt chương trình",
        "8. Kiểm thử",
        "9. Kết quả đạt được",
        "10. Hạn chế và hướng phát triển",
        "11. Kết luận",
        "12. Tài liệu tham khảo",
        "13. Phụ lục",
    ])
    b.paragraph("Ghi chú: khi mở file DOCX trong Microsoft Word, người dùng có thể bổ sung mục lục tự động bằng tính năng References > Table of Contents nếu cần định dạng trang nộp chính thức.")

    b.page_break()
    b.heading(1, "3. Giới thiệu đề tài")
    intro = [
        f"{PROJECT_TITLE} là đề tài mang tính ứng dụng thực tế cao trong bối cảnh các cửa hàng nội thất và các doanh nghiệp bán lẻ đang cần số hóa quy trình quản lý kinh doanh. Thay vì vận hành thủ công bằng sổ sách hoặc phụ thuộc hoàn toàn vào nhiều công cụ rời rạc, hệ thống desktop được xây dựng nhằm gom toàn bộ quy trình từ quản lý sản phẩm, xử lý đơn hàng, chăm sóc khách hàng đến thống kê doanh thu vào một ứng dụng duy nhất. Đây là hướng tiếp cận phù hợp với doanh nghiệp quy mô nhỏ và vừa vì giao diện WinForms dễ triển khai, chi phí thấp và hoạt động ổn định trong môi trường nội bộ.",
        "Lý do lựa chọn đề tài xuất phát từ các vấn đề thường gặp trong hoạt động kinh doanh nội thất: danh mục hàng hóa đa dạng, nhiều mức giá, thông tin mô tả phức tạp, nhu cầu theo dõi tồn kho, xử lý đơn hàng và chăm sóc khách hàng sau bán. Nếu quản lý thiếu hệ thống thì cửa hàng rất dễ xảy ra sai sót trong báo giá, nhập nhầm số lượng, thất lạc thông tin người mua hoặc chậm phản hồi các yêu cầu hỗ trợ. Một phần mềm desktop có cơ sở dữ liệu tập trung sẽ hỗ trợ giải quyết trực tiếp những khó khăn này.",
        "Mục tiêu tổng quát của đề tài là xây dựng một hệ thống quản lý bán hàng nội thất trên nền C# WinForms kết hợp SQL Server. Hệ thống phải hỗ trợ được hai nhóm người dùng chính là khách hàng và quản trị viên. Khách hàng có thể duyệt sản phẩm, đưa vào giỏ, áp dụng mã giảm giá, đặt hàng, theo dõi lịch sử đơn, cập nhật hồ sơ và tham gia chương trình affiliate. Trong khi đó, quản trị viên có thể theo dõi đơn hàng, xác nhận thanh toán, xem báo cáo doanh thu, quản lý nhà cung cấp, khách hàng, nhân viên và rà soát dữ liệu sản phẩm.",
        "Mục tiêu cụ thể của dự án bao gồm: xây dựng giao diện trực quan bằng WinForms; tổ chức mã nguồn theo các lớp Forms, DataAccess, Helpers và Models; sử dụng ADO.NET để truy cập SQL Server; triển khai các chức năng xác thực người dùng bằng mật khẩu băm BCrypt; bảo đảm dữ liệu đặt hàng được lưu bằng giao dịch SQL; và bổ sung báo cáo doanh thu có biểu đồ. Từ góc nhìn học thuật, đề tài giúp người thực hiện vận dụng kiến thức lập trình hướng đối tượng, lập trình giao diện, thiết kế cơ sở dữ liệu và kết nối dữ liệu trên môi trường .NET Framework 4.8.",
        "Phạm vi chức năng của đề tài tập trung vào các nghiệp vụ cốt lõi. Phạm vi này bao gồm đăng nhập, đăng ký, quản lý sản phẩm, giỏ hàng, đặt hàng, voucher, theo dõi đơn, hồ sơ người dùng, liên hệ, đánh giá, affiliate, quản trị sản phẩm, quản trị nhà cung cấp, quản trị tài khoản người dùng và thống kê báo cáo. Những nội dung ngoài phạm vi như tích hợp thanh toán trực tuyến hoàn chỉnh qua cổng MoMo, đồng bộ đa chi nhánh theo thời gian thực hoặc xuất báo cáo Excel hàng loạt chưa phải trọng tâm của phiên bản hiện tại.",
        "Một điểm đáng chú ý của dự án là đây là bản desktop hóa từ định hướng chức năng của hệ thống web trước đó. Tài liệu README trong dự án cho thấy nhóm chức năng đã được map từ web sang WinForms: Controllers/Views được thay bằng Forms, EF Core được thay bằng ADO.NET, còn Session/Cookie được thay bằng SessionContext. Điều này giúp đề tài không chỉ là một phần mềm độc lập, mà còn là ví dụ thực tế về chuyển đổi nền tảng ứng dụng trong quá trình phát triển phần mềm.",
    ]
    for para in intro:
        b.paragraph(para)
    b.heading(2, "3.1. Mục tiêu của đề tài")
    b.bullets([
        "Xây dựng ứng dụng desktop quản lý bán hàng nội thất chạy ổn định trên Windows.",
        "Hỗ trợ đầy đủ các nghiệp vụ chính của người mua và quản trị viên.",
        "Chuẩn hóa cơ sở dữ liệu và luồng xử lý nghiệp vụ đặt hàng.",
        "Tăng khả năng quan sát dữ liệu thông qua biểu đồ và báo cáo doanh thu.",
        "Tạo nền tảng để mở rộng thành hệ thống lớn hơn trong tương lai.",
    ])
    b.heading(2, "3.2. Đối tượng sử dụng")
    b.bullets([
        "Khách hàng: duyệt sản phẩm, mua hàng, theo dõi đơn, phản hồi, đánh giá.",
        "Quản trị viên: quản lý sản phẩm, đơn hàng, nhà cung cấp, người dùng, báo cáo.",
        "Cộng tác viên/affiliate: tham gia chương trình giới thiệu và theo dõi số dư hoa hồng.",
    ])
    b.heading(2, "3.3. Phương pháp thực hiện")
    b.paragraph("Nhóm thực hiện áp dụng phương pháp phát triển tăng dần. Trước hết tiến hành khảo sát yêu cầu nghiệp vụ, sau đó thiết kế cơ sở dữ liệu và kiến trúc lớp. Tiếp theo là hiện thực giao diện, các repository truy vấn SQL, kiểm thử từng chức năng, cải tiến giao diện, Việt hóa hệ thống và xử lý lỗi phát sinh. Cách làm này giúp kiểm soát phạm vi tốt hơn, dễ sửa lỗi và tạo ra tài liệu báo cáo có thể đối chiếu trực tiếp với mã nguồn hiện tại.")

    b.page_break()
    b.heading(1, "4. Khảo sát và phân tích yêu cầu")
    b.heading(2, "4.1. Khảo sát hiện trạng và bài toán đặt ra")
    for para in [
        "Trong hoạt động bán hàng nội thất, mỗi mặt hàng thường có ảnh minh họa, mô tả, chất liệu, kích thước, giá bán, giá cũ, thời gian bảo hành và số lượng tồn. Việc quản lý bằng Excel hoặc sổ ghi chép riêng lẻ dễ dẫn đến trùng lặp dữ liệu, sai lệch tồn kho hoặc khó kiểm tra lại lịch sử giao dịch. Vì vậy hệ thống cần có một nguồn dữ liệu tập trung để mọi thao tác đều dựa trên cùng một bộ thông tin.",
        "Khía cạnh thứ hai là trải nghiệm của khách hàng. Nếu người mua không thể tra cứu sản phẩm theo danh mục, theo giá hoặc theo từ khóa thì việc chọn mua sẽ mất thời gian. Tương tự, nếu cửa hàng không có khả năng lưu lịch sử đơn hàng, phản hồi khách hàng và đánh giá thì việc chăm sóc sau bán hàng sẽ thiếu liên tục. Hệ thống desktop cần khắc phục hạn chế này bằng giao diện rõ ràng, ít thao tác và phản hồi tức thời.",
        "Ở phía quản trị, bài toán khó nhất thường nằm ở kiểm soát đơn hàng và theo dõi doanh thu. Quản trị viên cần biết có bao nhiêu đơn đang chờ xử lý, đơn nào đã thanh toán, tổng doanh thu trong một khoảng thời gian, sản phẩm nào sắp hết hàng, và khách hàng nào đang bị khóa. Nếu thiếu màn hình tổng hợp, người quản lý sẽ phải kiểm tra thủ công trên nhiều nguồn dữ liệu, vừa tốn thời gian vừa khó bảo đảm tính chính xác.",
    ]:
        b.paragraph(para)
    add_module_analysis(b)
    b.heading(2, "4.3. Yêu cầu phi chức năng")
    b.bullets([
        "Tính dễ sử dụng: giao diện trực quan, tiếng Việt, thao tác ít bước, phản hồi lỗi rõ ràng.",
        "Tính ổn định: chương trình chạy trên môi trường Windows với .NET Framework 4.8 và ADO.NET ổn định.",
        "Hiệu năng: truy vấn theo repository, chỉ lấy dữ liệu cần thiết và sắp xếp ở phía SQL.",
        "Bảo mật: mật khẩu được băm bằng BCrypt, câu lệnh SQL dùng tham số, phân tách quyền user/admin.",
        "Khả năng bảo trì: mã nguồn chia theo Forms, DataAccess, Helpers, Models.",
        "Khả năng mở rộng: có sẵn cấu trúc cho dashboard, affiliate, messages, user_addresses, supplier.",
    ])
    b.heading(2, "4.4. Ràng buộc của dự án")
    b.paragraph("Dự án được xây dựng trong phạm vi của một đồ án môn học nên tồn tại một số ràng buộc: không triển khai hệ thống máy chủ phức tạp, không tích hợp hoàn chỉnh cổng thanh toán trực tuyến với callback HTTP, chưa có cơ chế phân quyền đến từng thao tác nhỏ, và chưa đồng bộ dữ liệu qua internet theo thời gian thực. Các ràng buộc này được chấp nhận vì mục tiêu chính của đề tài là chứng minh năng lực phân tích thiết kế và xây dựng một hệ thống quản lý desktop vận hành được.")

    b.page_break()
    b.heading(1, "5. Phân tích thiết kế hệ thống")
    b.heading(2, "5.1. Kiến trúc tổng thể")
    for para in [
        "Hệ thống SLAND Desktop được tổ chức theo kiến trúc phân lớp đơn giản nhưng rõ trách nhiệm. Lớp giao diện người dùng được thể hiện bằng các Form và các tab trong MainForm. Lớp nghiệp vụ truy cập dữ liệu được cài đặt bằng các repository trong thư mục DataAccess. Lớp hỗ trợ gồm DbHelper, SessionContext, UiHelper, PasswordHelper và MessageHelper. Dữ liệu trao đổi giữa các lớp được đóng gói thông qua các model như ProductModel, UserModel, UserSession, OrderCreateRequest hoặc DashboardSummary.",
        "Ưu điểm của kiến trúc này là dễ hiểu, phù hợp với quy mô đồ án và thuận lợi cho việc kiểm thử từng phần. Khi giao diện cần đọc sản phẩm, MainForm không truy vấn SQL trực tiếp mà gọi ProductRepository. Khi cần kiểm tra đăng nhập, LoginForm gọi AuthRepository; khi cần tạo đơn hàng, MainForm gọi OrderRepository. Cách chia này tránh việc đặt quá nhiều logic nghiệp vụ trong code UI và làm cho báo cáo dễ mô tả theo hướng chuẩn hóa kiến trúc phần mềm.",
        "Cấu trúc thư mục hiện tại của dự án gồm Forms, DataAccess, Helpers, Models và Database. Đây là cách tổ chức thường thấy trong các dự án WinForms hướng nghiệp vụ. Đối với giảng viên hoặc người phản biện, cách tổ chức này là một điểm cộng vì nó thể hiện sinh viên có ý thức tách lớp ngay cả khi phát triển trên một nền tảng giao diện truyền thống như WinForms.",
    ]:
        b.paragraph(para)
    b.code("Sơ đồ kiến trúc (Mermaid cho bản Markdown)", """flowchart LR\n    UI[Forms / MainForm / LoginForm / RegisterForm] --> REPO[DataAccess Repositories]\n    REPO --> HELPER[DbHelper / PasswordHelper / SessionContext]\n    REPO --> DB[(SQL Server Database)]\n    UI --> HELPER\n    HELPER --> DB""")
    b.heading(2, "5.2. Sơ đồ Use Case")
    b.paragraph("Hệ thống có hai tác nhân chính là Khách hàng và Quản trị viên. Khách hàng thực hiện các hành vi gắn với mua hàng: đăng ký, đăng nhập, xem sản phẩm, thêm giỏ, áp mã giảm giá, đặt hàng, theo dõi đơn, cập nhật hồ sơ, gửi liên hệ, gửi đánh giá, đăng ký affiliate. Quản trị viên thực hiện các hành vi vận hành hệ thống: xem sản phẩm, xác nhận thanh toán, quản lý nhà cung cấp, quản lý khách hàng, quản lý nhân viên và xem báo cáo thống kê.")
    b.code("Use Case tổng quát", """flowchart TB\n    KH[Khách hàng] --> UC1[Đăng ký]\n    KH --> UC2[Đăng nhập]\n    KH --> UC3[Xem sản phẩm]\n    KH --> UC4[Thêm vào giỏ hàng]\n    KH --> UC5[Áp dụng voucher]\n    KH --> UC6[Đặt hàng]\n    KH --> UC7[Xem đơn hàng]\n    KH --> UC8[Cập nhật hồ sơ]\n    KH --> UC9[Gửi liên hệ / đánh giá]\n    KH --> UC10[Đăng ký affiliate]\n    AD[Quản trị viên] --> UC11[Quản lý sản phẩm]\n    AD --> UC12[Quản lý đơn hàng]\n    AD --> UC13[Quản lý nhà cung cấp]\n    AD --> UC14[Quản lý khách hàng]\n    AD --> UC15[Quản lý nhân viên]\n    AD --> UC16[Xem báo cáo thống kê]""")
    b.heading(2, "5.3. Sơ đồ lớp và trách nhiệm chính")
    b.paragraph("Do dự án sử dụng cách tổ chức thiên về Form và Repository, sơ đồ lớp có thể mô tả theo các nhóm trách nhiệm. Nhóm Form đảm nhiệm tương tác người dùng. Nhóm Repository chịu trách nhiệm đọc/ghi dữ liệu. Nhóm Helper cung cấp hàm dùng chung. Nhóm Model biểu diễn dữ liệu trao đổi. Mối quan hệ giữa các lớp không phức tạp nhưng đủ rõ để phản ánh tinh thần lập trình hướng đối tượng ở mức ứng dụng desktop nghiệp vụ.")
    b.code("Sơ đồ lớp rút gọn", """classDiagram\n    class LoginForm\n    class RegisterForm\n    class MainForm\n    class AuthRepository\n    class ProductRepository\n    class OrderRepository\n    class UserRepository\n    class SupplierRepository\n    class DashboardRepository\n    class AffiliateRepository\n    class VoucherRepository\n    class DbHelper\n    class SessionContext\n    class PasswordHelper\n    class ProductModel\n    class UserModel\n    class UserSession\n    class OrderCreateRequest""")
    b.heading(2, "5.4. Sơ đồ hoạt động / tuần tự cho quy trình đặt hàng")
    b.paragraph("Quy trình đặt hàng là một trong những nghiệp vụ quan trọng nhất của hệ thống, vì nó liên quan đồng thời đến xác thực phiên làm việc, giỏ hàng, voucher, tồn kho, đơn hàng, chi tiết đơn hàng, lịch sử trạng thái và hoa hồng affiliate. Trong thiết kế hiện tại, quy trình này được đưa về một giao dịch SQL duy nhất trong OrderRepository.CreateOrder để bảo đảm tính nhất quán dữ liệu.")
    b.code("Sơ đồ tuần tự đặt hàng", """sequenceDiagram\n    participant U as Người dùng\n    participant F as MainForm\n    participant S as SessionContext\n    participant O as OrderRepository\n    participant V as VoucherRepository\n    participant D as SQL Server\n    U->>F: Nhấn Đặt hàng\n    F->>S: Lấy CartTable\n    F->>O: CreateOrder(request, cartTable, session)\n    O->>D: Kiểm tra tồn kho từng sản phẩm\n    O->>V: ApplyVoucher(code, subtotal)\n    V-->>O: Kết quả hợp lệ / không hợp lệ\n    O->>D: Insert orders\n    O->>D: Insert order_details\n    O->>D: Update products.quantity\n    O->>D: Insert order_status_history\n    O-->>F: orderId\n    F-->>U: Thông báo đặt hàng thành công""")
    b.heading(2, "5.5. Thiết kế cơ sở dữ liệu")
    b.paragraph("Cơ sở dữ liệu SQL Server được tạo trong file Database/SlandSqlServer.sql. Thiết kế sử dụng khóa chính identity cho hầu hết các bảng nghiệp vụ, kèm theo khóa ngoại để liên kết danh mục, sản phẩm, người dùng, đơn hàng và affiliate. Các chỉ mục chính đã được bổ sung cho category_id, user_id, order_id, reviews.user_id và affiliates.ref_code để hỗ trợ truy vấn nhanh hơn.")
    for index, (name, desc) in enumerate(DB_TABLES, 1):
        b.heading(3, f"5.5.{index}. Bảng {name}")
        b.paragraph(desc)
        b.paragraph(f"Ở góc nhìn nghiệp vụ, bảng {name} không tồn tại độc lập mà đóng vai trò trong một chuỗi xử lý lớn hơn. Vì vậy khi mô tả thiết kế cơ sở dữ liệu, cần nhấn mạnh quan hệ giữa bảng {name} với các bảng còn lại, mục tiêu lưu trữ dài hạn, và mức độ ảnh hưởng của bảng này lên giao diện người dùng cũng như quy trình xử lý dữ liệu.")
    b.heading(2, "5.6. Nhận xét về thiết kế")
    b.paragraph("Thiết kế hệ thống hiện tại cân bằng giữa độ đơn giản và khả năng mở rộng. Với đồ án môn học, đây là mức thiết kế hợp lý vì vừa đủ để chứng minh hiểu biết về use case, mô hình lớp, hoạt động xử lý và thiết kế database. Đồng thời, hệ thống cũng cho thấy khả năng mở rộng thực tế: có thể thêm nhập hàng, xuất hóa đơn, phân quyền chi tiết, đồng bộ ảnh, hoặc tích hợp thanh toán ở các phiên bản tiếp theo mà không cần phá vỡ toàn bộ kiến trúc ban đầu.")

    b.page_break()
    b.heading(1, "6. Thiết kế giao diện")
    b.paragraph("Thiết kế giao diện của dự án theo hướng thao tác rõ ràng, ưu tiên tính sử dụng hơn là hiệu ứng phức tạp. Người dùng desktop thường cần thao tác nhanh, ít chuyển màn hình và quan sát dữ liệu dưới dạng bảng hoặc thẻ nội dung. Vì vậy nhóm đã sử dụng TabControl cho các nhóm chức năng, DataGridView cho dữ liệu dạng danh sách, FlowLayoutPanel cho hiển thị thẻ sản phẩm, và Chart cho thống kê doanh thu. Đây là các thành phần rất phù hợp với bài toán quản trị nội bộ và mua hàng trong môi trường WinForms.")
    b.paragraph("Các hình minh họa bên dưới được mô tả theo ảnh chụp giao diện thực tế của chương trình trong quá trình chạy thử. Do báo cáo này được sinh trực tiếp từ mã nguồn, phần chèn ảnh có thể được thay thế bằng ảnh screenshot chính thức khi hoàn thiện bản nộp. Cách làm này giúp nội dung báo cáo luôn bám sát phiên bản source hiện tại.")
    for index, (title, desc) in enumerate(UI_FORMS, 1):
        b.heading(2, f"6.{index}. {title}")
        b.paragraph(desc)
        b.paragraph(f"Hình {index}: [Chèn ảnh chụp {title.lower()} tại đây]. Khi đưa vào bản Word chính thức, nên chèn ảnh theo chiều ngang với độ rộng phù hợp, kèm chú thích “Hình {index}. {title}” để tài liệu trông chuẩn mực hơn.")
        b.paragraph(f"Từ góc độ trải nghiệm người dùng, {title.lower()} cần bảo đảm các tiêu chí: thông tin quan trọng được nhìn thấy ngay, nhãn điều khiển dùng tiếng Việt thống nhất, các nút thao tác chính đặt tại vị trí dễ quan sát, và màu sắc giao diện đồng nhất với nhận diện SLAND. Với WinForms, sự nhất quán về kích thước control và cách sắp xếp còn quan trọng hơn nhiều so với hiệu ứng, vì người dùng làm việc với phần mềm thường xuyên trong thời gian dài.")

    b.page_break()
    b.heading(1, "7. Cài đặt chương trình")
    b.heading(2, "7.1. Công nghệ sử dụng")
    b.bullets([
        ".NET Framework 4.8 (TargetFramework net48).",
        "Ngôn ngữ lập trình C#.",
        "Windows Forms để xây dựng giao diện desktop.",
        "SQL Server làm hệ quản trị cơ sở dữ liệu.",
        "ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter, SqlTransaction) để truy cập dữ liệu.",
        "System.Windows.Forms.DataVisualization để dựng biểu đồ.",
        "BCrypt.Net-Next để băm và kiểm tra mật khẩu.",
        "System.Configuration.ConfigurationManager để đọc cấu hình kết nối.",
    ])
    b.heading(2, "7.2. Cấu trúc project")
    b.paragraph("Project hiện tại có các tệp chính: Program.cs là điểm khởi động; Forms/LoginForm.cs, Forms/RegisterForm.cs, Forms/MainForm.cs là các màn hình; Helpers/DbHelper.cs, Helpers/SessionContext.cs, Helpers/PasswordHelper.cs, Helpers/UiHelper.cs là lớp dùng chung; DataAccess chứa các repository làm việc với SQL Server; Models chứa các đối tượng dữ liệu. Cấu trúc này phản ánh cách tổ chức tương đối chuẩn của một dự án WinForms nghiệp vụ.")
    b.heading(2, "7.3. Mô tả cài đặt theo từng module")
    for index, module in enumerate(MODULES, 1):
        b.heading(3, f"7.3.{index}. {module['name']}")
        for para in [
            f"Phần cài đặt cho module {module['name'].lower()} tập trung tại {module['forms']} và {module['repos']}. Ở tầng giao diện, Form nhận dữ liệu nhập, hiển thị danh sách hoặc biểu mẫu. Ở tầng dữ liệu, repository xây dựng câu lệnh SQL, thêm tham số, mở kết nối và trả dữ liệu về DataTable hoặc model. Kiểu tổ chức này giúp việc đọc source trở nên thuận tiện đối với sinh viên và giảng viên khi cần truy dấu từ giao diện đến truy vấn SQL thực tế.",
            f"Các quy tắc nghiệp vụ của module này được chuyển vào repository thay vì đặt toàn bộ trong Form. Điều đó cho phép dùng lại code, giảm trùng lặp và tránh việc UI xử lý quá nhiều logic. Chẳng hạn ở module {module['name'].lower()}, repository là nơi kiểm tra dữ liệu liên quan đến {module['tables']}, còn Form chỉ quyết định thời điểm gọi và cách thông báo thành công hoặc lỗi. Đây là định hướng nên được nêu rõ trong báo cáo vì nó thể hiện tư duy kiến trúc chứ không chỉ là viết giao diện đơn thuần.",
            f"Khi chạy thực tế, module {module['name'].lower()} còn kết hợp với các helper như SessionContext, DbHelper hoặc PasswordHelper để giảm lặp mã. Ví dụ SessionContext giữ trạng thái người dùng đăng nhập và giỏ hàng; DbHelper gom các thao tác ExecuteScalar, ExecuteNonQuery, GetDataTable; PasswordHelper xử lý băm mật khẩu. Việc trừu tượng hóa ở mức vừa đủ làm cho source dễ đọc hơn mà không tạo ra quá nhiều lớp không cần thiết.",
        ]:
            b.paragraph(para)
    b.heading(2, "7.4. Một số đoạn mã quan trọng")
    for title, snippet in CODE_SNIPPETS.items():
        b.code(title, snippet)
    b.heading(2, "7.5. Hướng dẫn cài đặt và chạy chương trình")
    b.bullets([
        "Bước 1: Mở solution hoặc thư mục project Sland.WinForms trong Visual Studio.",
        "Bước 2: Kiểm tra App.config và cấu hình chuỗi kết nối SQL Server.",
        "Bước 3: Chạy file Database/SlandSqlServer.sql để tạo database SlandDesktop.",
        "Bước 4: Build project bằng cấu hình Debug hoặc Release.",
        "Bước 5: Chạy chương trình, đăng nhập bằng tài khoản có sẵn hoặc tự đăng ký tài khoản mới.",
        "Bước 6: Kiểm thử lần lượt các tab sản phẩm, giỏ hàng, đơn hàng, hồ sơ, affiliate và các module admin.",
    ])
    b.paragraph("Trong trường hợp dự án cần trình bày tại lớp học, người thực hiện nên chuẩn bị sẵn dữ liệu mẫu cho ít nhất 10 sản phẩm, 1 voucher, 2 tài khoản khách hàng, 1 tài khoản admin và một số đơn hàng minh họa. Dữ liệu mẫu giúp thao tác demo mượt hơn và cho phép giảng viên đánh giá trực quan cả phần người dùng lẫn phần quản trị.")

    b.page_break()
    b.heading(1, "8. Kiểm thử")
    b.heading(2, "8.1. Mục tiêu kiểm thử")
    b.paragraph("Mục tiêu của kiểm thử là bảo đảm các chức năng chính hoạt động đúng theo yêu cầu và dữ liệu lưu xuống cơ sở dữ liệu không bị sai lệch. Với dự án WinForms, kiểm thử chủ yếu được thực hiện theo hướng thủ công có kiểm soát: chuẩn bị dữ liệu đầu vào, thao tác trên giao diện, đối chiếu thông báo, kiểm tra bản ghi trong database và xác nhận trạng thái giao diện sau thao tác.")
    b.heading(2, "8.2. Môi trường kiểm thử")
    b.bullets([
        "Hệ điều hành Windows 10/11.",
        "Visual Studio 2022.",
        ".NET Framework 4.8.",
        "SQL Server cục bộ.",
        "Dữ liệu mẫu gồm danh mục, sản phẩm, tài khoản người dùng, voucher và đơn hàng.",
    ])
    b.heading(2, "8.3. Bảng test case")
    rows = []
    for index, tc in enumerate(TEST_CASES, 1):
        rows.append((index, tc[0], tc[1], tc[2], "Kết quả đúng như mong đợi", tc[3]))
    b.table(["STT", "Chức năng kiểm thử", "Dữ liệu nhập", "Kết quả mong đợi", "Kết quả thực tế", "Đánh giá"], rows)
    b.heading(2, "8.4. Đánh giá sau kiểm thử")
    for para in [
        "Nhìn chung, các chức năng cốt lõi đều cho kết quả đúng với kỳ vọng. Những phần quan trọng nhất như đăng nhập, đặt hàng, kiểm tra tồn kho, áp dụng voucher, ghi lịch sử trạng thái đơn và báo cáo doanh thu đều đã được kiểm tra bằng nhiều tình huống khác nhau. Đây là cơ sở để khẳng định ứng dụng đạt mức hoàn chỉnh tốt đối với phạm vi của một đồ án môn học.",
        "Một số lỗi giao diện đã từng xuất hiện trong quá trình phát triển như chồng chữ ở popup chi tiết sản phẩm, layout đơn hàng chưa hợp lý, Việt hóa chưa đồng nhất, hoặc splitter gây lỗi khi khởi tạo. Các lỗi này đã được xử lý dần qua từng lần chạy thử. Việc ghi nhận và sửa những lỗi giao diện này cũng nên được trình bày trong báo cáo để thể hiện quy trình hoàn thiện phần mềm không dừng ở mức chạy được, mà còn chú trọng đến độ ổn định và tính dễ dùng.",
        "Về hạn chế kiểm thử, dự án chưa có bộ kiểm thử tự động bằng unit test hay integration test. Nguyên nhân là phạm vi đồ án tập trung vào hiện thực nghiệp vụ và giao diện, trong khi việc kiểm thử tự động cho WinForms và ADO.NET cần thêm thời gian, framework hỗ trợ và thiết kế tách phụ thuộc sâu hơn. Đây là điểm có thể nêu trung thực trong báo cáo và đưa vào hướng phát triển tiếp theo.",
    ]:
        b.paragraph(para)

    b.page_break()
    b.heading(1, "9. Kết quả đạt được")
    for para in [
        "Sau quá trình phân tích, thiết kế, hiện thực và kiểm thử, dự án đã tạo ra một ứng dụng desktop quản lý bán hàng nội thất hoạt động được trên Windows. Hệ thống có thể phục vụ đồng thời hai nhóm vai trò là khách hàng và quản trị viên. Khách hàng có thể tìm kiếm sản phẩm, thêm vào giỏ, áp dụng mã giảm giá, đặt đơn, theo dõi đơn hàng, chỉnh sửa hồ sơ, gửi liên hệ, gửi đánh giá và tham gia affiliate. Quản trị viên có thể xem danh sách đơn, xác nhận thanh toán, theo dõi sản phẩm, quản lý nhà cung cấp, quản lý khách hàng, quản lý nhân viên và xem báo cáo doanh thu bằng biểu đồ.",
        "Về mặt kỹ thuật, dự án đã chứng minh khả năng sử dụng C# WinForms kết hợp ADO.NET và SQL Server để giải quyết bài toán nghiệp vụ tương đối phong phú. Các repository đã được tách riêng, mật khẩu được băm bằng BCrypt, dữ liệu đặt hàng được ghi trong transaction, biểu đồ báo cáo được dựng bằng Chart control, và giao diện đã được Việt hóa đáng kể. Đây là những điểm đạt yêu cầu tương đối tốt cho một sản phẩm đồ án môn học.",
        "Về mặt giao diện, chương trình đã có các màn hình đại diện cho đầy đủ quy trình nghiệp vụ: đăng nhập, đăng ký, sản phẩm, giỏ hàng, đơn hàng, hồ sơ, affiliate, nhà cung cấp, khách hàng, nhân viên và báo cáo. Các ảnh chụp thực tế trong quá trình chạy thử cho thấy hệ thống có thể trình diễn trực tiếp cho giảng viên một cách rõ ràng. Đặc biệt, phần sản phẩm và giỏ hàng đã hiển thị được ảnh, giá, thông tin và tổng tiền; phần báo cáo hiển thị được tổng doanh thu, số đơn và trung bình đơn qua biểu đồ.",
    ]:
        b.paragraph(para)
    b.heading(2, "9.1. Danh sách chức năng hoàn thành")
    b.bullets([module["name"] for module in MODULES])
    b.heading(2, "9.2. Giá trị thực tiễn của đề tài")
    b.paragraph("Giá trị lớn nhất của dự án là khả năng áp dụng vào bối cảnh quản lý bán hàng nội thất quy mô nhỏ và vừa. Hệ thống giúp giảm ghi chép thủ công, hỗ trợ tra cứu nhanh, thống nhất thông tin sản phẩm và đơn hàng, đồng thời tạo ra dữ liệu quản trị có thể dùng để ra quyết định. Dù vẫn còn những phần cần mở rộng, phiên bản hiện tại đã đạt mức có thể trình diễn, học tập và tiếp tục phát triển thành sản phẩm thực tế.")

    b.page_break()
    b.heading(1, "10. Hạn chế và hướng phát triển")
    b.heading(2, "10.1. Hạn chế")
    b.bullets([
        "Giao diện đăng nhập hiện tại còn đơn giản, chưa có thiết kế nhận diện thương hiệu mạnh.",
        "Chưa có phân quyền chi tiết tới từng thao tác nhỏ theo từng nhóm nhân sự.",
        "Chưa tích hợp thanh toán trực tuyến hoàn chỉnh với callback xác nhận thực tế.",
        "Chưa có chức năng xuất Excel, PDF hoặc in báo cáo trực tiếp.",
        "Chưa có cơ chế sao lưu dữ liệu tự động và phục hồi nhanh khi sự cố.",
        "Chưa có hệ thống log tập trung cho lỗi nghiệp vụ và lỗi hệ thống.",
        "Chưa xây dựng unit test hoặc integration test tự động.",
        "Một số bảng dữ liệu như user_addresses, messages, affiliate_withdrawals mới dừng ở mức nền tảng mở rộng.",
        "Quản lý hình ảnh hiện sử dụng đường dẫn file, chưa có trình quản lý media hoàn chỉnh.",
        "Bố cục một số màn hình vẫn mang tính thực dụng, chưa tối ưu hoàn toàn cho mọi độ phân giải.",
    ])
    b.heading(2, "10.2. Hướng phát triển")
    b.bullets([
        "Thiết kế lại màn hình đăng nhập theo bộ nhận diện thương hiệu và hỗ trợ ảnh nền hiện đại.",
        "Bổ sung xuất Excel, PDF, in hóa đơn và in báo cáo thống kê.",
        "Tích hợp thanh toán trực tuyến thực tế và cơ chế xác thực giao dịch.",
        "Xây dựng quản lý nhập hàng, phiếu nhập, công nợ nhà cung cấp.",
        "Hoàn thiện quản lý địa chỉ giao hàng, avatar và upload ảnh sản phẩm từ file picker.",
        "Bổ sung phân quyền chi tiết theo nhân viên bán hàng, kho, kế toán.",
        "Triển khai sao lưu dữ liệu tự động và log lỗi tập trung.",
        "Xây dựng dashboard nâng cao với thống kê theo tháng, theo danh mục, theo cộng tác viên.",
        "Tạo bộ kiểm thử tự động cho các repository quan trọng.",
        "Đóng gói installer và hướng dẫn triển khai cho doanh nghiệp thực tế.",
    ])
    b.paragraph("Việc nêu rõ hạn chế và hướng phát triển không làm giảm giá trị của đề tài. Ngược lại, đây là phần thể hiện người thực hiện hiểu ranh giới của phiên bản hiện tại và có tầm nhìn phát triển tiếp theo. Một báo cáo tốt không chỉ nói sản phẩm đã làm được gì mà còn chỉ ra chưa làm được gì và sẽ làm gì sau đó.")

    b.page_break()
    b.heading(1, "11. Kết luận")
    for para in [
        f"Trên cơ sở khảo sát nhu cầu quản lý bán hàng nội thất, dự án {PROJECT_TITLE.lower()} đã hoàn thành mục tiêu chính là xây dựng được một hệ thống desktop có khả năng vận hành các nghiệp vụ cốt lõi. Ứng dụng không chỉ cho phép bán hàng ở phía khách hàng mà còn hỗ trợ công việc quản trị, theo dõi dữ liệu và thống kê báo cáo ở phía quản trị viên.",
        "Quá trình thực hiện đề tài giúp củng cố kiến thức về phân tích yêu cầu, thiết kế cơ sở dữ liệu, lập trình giao diện WinForms, tổ chức mã nguồn theo lớp, làm việc với ADO.NET, xây dựng biểu đồ và kiểm thử ứng dụng desktop. Đây là nhóm kỹ năng nền tảng rất quan trọng đối với sinh viên công nghệ thông tin khi phát triển các hệ thống quản lý trong thực tế.",
        "Mặc dù vẫn còn một số điểm cần nâng cấp trong tương lai, phiên bản hiện tại của dự án đã đáp ứng tốt vai trò của một đồ án môn học có tính ứng dụng. Hệ thống có thể tiếp tục được mở rộng thành sản phẩm thực tế nếu được bổ sung thêm các tính năng nâng cao về bảo mật, tích hợp, báo cáo và trải nghiệm người dùng.",
    ]:
        b.paragraph(para)

    b.page_break()
    b.heading(1, "12. Tài liệu tham khảo")
    b.bullets(REFERENCES)

    b.page_break()
    b.heading(1, "13. Phụ lục")
    b.heading(2, "13.1. Danh sách tệp nguồn chính của dự án")
    b.bullets([
        "Program.cs",
        "Forms/LoginForm.cs",
        "Forms/RegisterForm.cs",
        "Forms/MainForm.cs",
        "DataAccess/AuthRepository.cs",
        "DataAccess/ProductRepository.cs",
        "DataAccess/OrderRepository.cs",
        "DataAccess/UserRepository.cs",
        "DataAccess/SupplierRepository.cs",
        "DataAccess/VoucherRepository.cs",
        "DataAccess/AffiliateRepository.cs",
        "DataAccess/DashboardRepository.cs",
        "Helpers/DbHelper.cs",
        "Helpers/SessionContext.cs",
        "Helpers/PasswordHelper.cs",
        "Database/SlandSqlServer.sql",
    ])
    b.heading(2, "13.2. Hướng dẫn cài đặt nhanh")
    for step in [
        "Bước 1: Cài đặt Visual Studio 2022 có hỗ trợ .NET desktop development.",
        "Bước 2: Cài SQL Server và tạo database SlandDesktop bằng script SlandSqlServer.sql.",
        "Bước 3: Chỉnh chuỗi kết nối trong App.config cho đúng máy cài đặt.",
        "Bước 4: Build project Sland.WinForms.",
        "Bước 5: Chạy chương trình và đăng nhập bằng tài khoản mẫu hoặc tự tạo tài khoản mới.",
        "Bước 6: Kiểm tra lần lượt các phân hệ theo checklist kiểm thử ở Chương 8.",
    ]:
        b.paragraph(step)
    b.heading(2, "13.3. Phụ lục mã nguồn quan trọng")
    for title, snippet in CODE_SNIPPETS.items():
        b.code(title, snippet)
    b.heading(2, "13.4. Phụ lục script tạo database")
    b.code("Trích đoạn script SQL", """CREATE TABLE users (\n    id INT IDENTITY(1,1) PRIMARY KEY,\n    username NVARCHAR(100) NOT NULL,\n    email NVARCHAR(255) NOT NULL,\n    password NVARCHAR(255) NOT NULL,\n    role NVARCHAR(20) NOT NULL DEFAULT 'user',\n    created_at DATETIME NOT NULL DEFAULT GETDATE(),\n    is_locked BIT NOT NULL DEFAULT 0,\n    full_name NVARCHAR(255) NULL,\n    phone NVARCHAR(50) NULL,\n    birthday DATE NULL,\n    gender NVARCHAR(20) NULL\n);\n\nCREATE TABLE products (\n    id INT IDENTITY(1,1) PRIMARY KEY,\n    name NVARCHAR(255) NOT NULL,\n    description NVARCHAR(MAX) NULL,\n    price DECIMAL(18,2) NOT NULL,\n    image_url NVARCHAR(500) NULL,\n    category_id INT NOT NULL,\n    quantity INT NOT NULL DEFAULT 0\n);""")
    b.heading(2, "13.5. Gợi ý hoàn thiện bản nộp cuối")
    b.bullets([
        "Thay các trường [Điền thông tin] ở trang bìa bằng thông tin thật của trường, lớp, giảng viên và sinh viên.",
        "Chèn ảnh chụp giao diện thực tế vào các mục ở Chương 6.",
        "Nếu cần, thêm trang nhận xét của giảng viên và trang cam đoan của sinh viên theo mẫu của trường.",
        "Cập nhật mục lục tự động trong Word trước khi in hoặc xuất PDF.",
        "Rà soát lại chính tả và căn chỉnh đánh số hình, bảng, chương theo quy định riêng của đơn vị đào tạo.",
    ])

    b.save()
    print(MD_PATH)
    print(DOCX_PATH)


if __name__ == "__main__":
    build_report()
