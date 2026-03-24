USE master;
GO

-- 1. Tạo Database mới
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'fashion_db')
BEGIN
    CREATE DATABASE fashion_db;
END
GO

USE fashion_db;
GO

-- 2. Khởi tạo bảng lịch sử Migration (EF Core)
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

-- 3. Tạo bảng Danh mục (Categories) - Có quan hệ đệ quy (Cha-Con)
CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Slug] nvarchar(150) NOT NULL,
    [ParentId] int NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Categories_Categories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Categories] ([Id])
);
GO

-- 4. Tạo bảng Người dùng (Users)
CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(255) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(50) NOT NULL,
    [FullName] nvarchar(100) NULL,
    [Phone] nvarchar(20) NULL,
    [Address] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UpdatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

-- 5. Tạo bảng Sản phẩm (Products)
CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(max) NULL,
    [BasePrice] decimal(18,2) NOT NULL,
    [SalesCount] int NOT NULL DEFAULT 0,
    [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UpdatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
);
GO

-- 6. Tạo bảng Đơn hàng (Orders)
CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [ShippingAddress] nvarchar(500) NOT NULL,
    [ShippingPhone] nvarchar(20) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UpdatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
);
GO

-- 7. Tạo bảng Biến thể sản phẩm (Size, Màu...)
CREATE TABLE [ProductVariants] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Color] nvarchar(50) NOT NULL,
    [Size] nvarchar(20) NOT NULL,
    [Sku] nvarchar(100) NOT NULL,
    [StockQuantity] int NOT NULL,
    [PriceModifier] decimal(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT [PK_ProductVariants] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductVariants_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO

-- 8. Tạo bảng Thanh toán (Payments)
CREATE TABLE [Payments] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [PaymentMethod] nvarchar(20) NOT NULL,
    [TransactionId] nvarchar(100) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UpdatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Payments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);
GO

-- 9. Tạo bảng Chi tiết đơn hàng (OrderItems)
CREATE TABLE [OrderItems] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [VariantId] int NOT NULL,
    [Quantity] int NOT NULL,
    [PriceAtPurchase] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([Id]) ON DELETE CASCADE
);
GO

-- 10. Tạo bảng Hình ảnh sản phẩm (ProductImages)
CREATE TABLE [ProductImages] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [VariantId] int NULL,
    [ImageUrl] nvarchar(1000) NOT NULL,
    [IsPrimary] bit NOT NULL DEFAULT 0,
    [SortOrder] int NOT NULL DEFAULT 0,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductImages_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([Id]),
    CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO

-- 11. Tạo các Index để tối ưu tìm kiếm
CREATE INDEX [IX_Categories_ParentId] ON [Categories] ([ParentId]);
CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
CREATE INDEX [IX_OrderItems_VariantId] ON [OrderItems] ([VariantId]);
CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
CREATE INDEX [IX_Payments_OrderId] ON [Payments] ([OrderId]);
CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
CREATE INDEX [IX_ProductImages_VariantId] ON [ProductImages] ([VariantId]);
CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
CREATE INDEX [IX_ProductVariants_ProductId] ON [ProductVariants] ([ProductId]);
CREATE UNIQUE INDEX [IX_ProductVariants_Sku] ON [ProductVariants] ([Sku]);
CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO

-- 12. Ghi nhận Migration thành công
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321072645_InitialCreate', N'7.0.20');
GO

COMMIT;
GO