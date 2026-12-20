CREATE DATABASE SlandDesktop;
GO
USE SlandDesktop;
GO

CREATE TABLE categories (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL
);

CREATE TABLE suppliers (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL,
    phone NVARCHAR(50) NULL,
    email NVARCHAR(255) NULL,
    address NVARCHAR(500) NULL,
    note NVARCHAR(MAX) NULL,
    is_active BIT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    updated_at DATETIME NULL
);

CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(100) NOT NULL,
    email NVARCHAR(255) NOT NULL,
    password NVARCHAR(255) NOT NULL,
    role NVARCHAR(20) NOT NULL DEFAULT 'user',
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    reset_token NVARCHAR(255) NULL,
    reset_expire DATETIME NULL,
    is_locked BIT NOT NULL DEFAULT 0,
    full_name NVARCHAR(255) NULL,
    phone NVARCHAR(50) NULL,
    birthday DATE NULL,
    gender NVARCHAR(20) NULL,
    avatar NVARCHAR(500) NULL,
    updated_at DATETIME NULL,
    referred_by NVARCHAR(50) NULL
);

CREATE TABLE products (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL,
    description NVARCHAR(MAX) NULL,
    price DECIMAL(18,2) NOT NULL,
    old_price DECIMAL(18,2) NULL,
    image_url NVARCHAR(500) NULL,
    category_id INT NOT NULL,
    material NVARCHAR(255) NULL,
    dimensions NVARCHAR(255) NULL,
    warranty NVARCHAR(255) NULL,
    quantity INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_products_categories FOREIGN KEY(category_id) REFERENCES categories(id)
);

CREATE TABLE contacts (
    id INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(255) NOT NULL,
    phone NVARCHAR(50) NOT NULL,
    message NVARCHAR(MAX) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    status NVARCHAR(50) NOT NULL DEFAULT 'new'
);

CREATE TABLE vouchers (
    id INT IDENTITY(1,1) PRIMARY KEY,
    code NVARCHAR(50) NOT NULL,
    discount_type NVARCHAR(20) NOT NULL,
    discount_value DECIMAL(18,2) NOT NULL,
    min_order DECIMAL(18,2) NOT NULL DEFAULT 0,
    max_uses INT NOT NULL DEFAULT 0,
    used_count INT NOT NULL DEFAULT 0,
    expires_at DATE NULL,
    is_active BIT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE orders (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    fullname NVARCHAR(255) NOT NULL,
    phone NVARCHAR(50) NOT NULL,
    address NVARCHAR(MAX) NOT NULL,
    payment_method NVARCHAR(50) NOT NULL,
    payment_status NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán',
    paid_at DATETIME NULL,
    payment_note NVARCHAR(500) NULL,
    payment_proof_image NVARCHAR(500) NULL,
    voucher_code NVARCHAR(50) NULL,
    discount_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    total_money DECIMAL(18,2) NOT NULL,
    status NVARCHAR(100) NOT NULL,
    momo_order_id NVARCHAR(100) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    estimated_delivery DATE NULL,
    delivery_note NVARCHAR(500) NULL,
    ref_code NVARCHAR(50) NULL,
    CONSTRAINT FK_orders_users FOREIGN KEY(user_id) REFERENCES users(id)
);

CREATE TABLE order_details (
    id INT IDENTITY(1,1) PRIMARY KEY,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    product_name NVARCHAR(255) NOT NULL,
    price DECIMAL(18,2) NOT NULL,
    quantity INT NOT NULL,
    CONSTRAINT FK_order_details_orders FOREIGN KEY(order_id) REFERENCES orders(id),
    CONSTRAINT FK_order_details_products FOREIGN KEY(product_id) REFERENCES products(id)
);

CREATE TABLE order_status_history (
    id INT IDENTITY(1,1) PRIMARY KEY,
    order_id INT NOT NULL,
    status NVARCHAR(100) NOT NULL,
    note NVARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_order_status_history_orders FOREIGN KEY(order_id) REFERENCES orders(id)
);

CREATE TABLE reviews (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    content NVARCHAR(MAX) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    rating INT NOT NULL,
    CONSTRAINT FK_reviews_users FOREIGN KEY(user_id) REFERENCES users(id)
);

CREATE TABLE user_addresses (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    full_name NVARCHAR(255) NOT NULL,
    phone NVARCHAR(50) NOT NULL,
    province NVARCHAR(255) NOT NULL,
    district NVARCHAR(255) NOT NULL,
    ward NVARCHAR(255) NOT NULL,
    address_line NVARCHAR(MAX) NOT NULL,
    is_default BIT NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_user_addresses_users FOREIGN KEY(user_id) REFERENCES users(id)
);

CREATE TABLE affiliates (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    ref_code NVARCHAR(50) NOT NULL,
    commission_rate DECIMAL(18,2) NOT NULL DEFAULT 5,
    total_earned DECIMAL(18,2) NOT NULL DEFAULT 0,
    total_withdrawn DECIMAL(18,2) NOT NULL DEFAULT 0,
    balance DECIMAL(18,2) NOT NULL DEFAULT 0,
    bank_name NVARCHAR(255) NOT NULL,
    bank_account NVARCHAR(100) NOT NULL,
    bank_owner NVARCHAR(255) NOT NULL,
    status NVARCHAR(50) NOT NULL DEFAULT 'pending',
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_affiliates_users FOREIGN KEY(user_id) REFERENCES users(id)
);

CREATE TABLE affiliate_commissions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    affiliate_id INT NOT NULL,
    order_id INT NOT NULL,
    buyer_id INT NOT NULL,
    order_amount DECIMAL(18,2) NOT NULL,
    commission_rate DECIMAL(18,2) NOT NULL,
    commission_amt DECIMAL(18,2) NOT NULL,
    type NVARCHAR(50) NOT NULL,
    status NVARCHAR(50) NOT NULL,
    note NVARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_affiliate_commissions_affiliates FOREIGN KEY(affiliate_id) REFERENCES affiliates(id),
    CONSTRAINT FK_affiliate_commissions_orders FOREIGN KEY(order_id) REFERENCES orders(id)
);

CREATE TABLE affiliate_withdrawals (
    id INT IDENTITY(1,1) PRIMARY KEY,
    affiliate_id INT NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    bank_name NVARCHAR(255) NOT NULL,
    bank_account NVARCHAR(100) NOT NULL,
    bank_owner NVARCHAR(255) NOT NULL,
    note NVARCHAR(500) NULL,
    status NVARCHAR(50) NOT NULL,
    admin_note NVARCHAR(500) NULL,
    processed_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_affiliate_withdrawals_affiliates FOREIGN KEY(affiliate_id) REFERENCES affiliates(id)
);

CREATE TABLE messages (
    id INT IDENTITY(1,1) PRIMARY KEY,
    sender_id INT NOT NULL,
    receiver_id INT NOT NULL,
    message NVARCHAR(MAX) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE INDEX IX_products_category_id ON products(category_id);
CREATE INDEX IX_orders_user_id ON orders(user_id);
CREATE INDEX IX_order_details_order_id ON order_details(order_id);
CREATE INDEX IX_reviews_user_id ON reviews(user_id);
CREATE INDEX IX_affiliates_ref_code ON affiliates(ref_code);
GO
