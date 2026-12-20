# web_noi_that
SLAND is a Windows desktop furniture store built with C# and Windows Forms. Customers can browse products, place and track orders, manage accounts and delivery addresses, and use vouchers. Admins can manage products, orders, users, suppliers, and affiliates, while reviewing sales dashboards and reports.

## Setup

1. Create the SQL Server database from `Sland.WinForms/Database/SlandSqlServer.sql`.
2. Update the `DefaultConnection` value in `Sland.WinForms/App.config` for your local SQL Server instance.
3. Set `ImageRoot` to a local or application-relative image directory when needed.
4. Create the first administrator account through the application or database provisioning process; the application does not ship with a fixed default password.
