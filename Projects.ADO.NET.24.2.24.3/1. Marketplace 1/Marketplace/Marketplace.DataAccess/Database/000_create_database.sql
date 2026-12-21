/*create table "Clients" (
    "Id"        serial primary key,
    "Login"     varchar(100) not null,
    "FirstName" varchar(100) not null default '',
    "LastName"  varchar(100) not null default '',
    "Address"   varchar(300) not null default '',
    "IsAdmin"   boolean      not null default false
);
create unique index "UX_Clients_Login" on "Clients" (lower("Login"));

create table "Categories" (
    "Id"          serial primary key,
    "Name"        varchar(100) not null,
    "Description" text         not null default '',
    "ImagePath"   text         null,
    "IsActive"    boolean      not null default true,
    "SortOrder"   integer      not null default 0
);

create table "Products" (
    "Id"          serial primary key,
    "Name"        varchar(200) not null,
    "Sku"         varchar(64)  not null,
    "Description" text         not null default '',
    "CategoryId"  integer      not null references "Categories" ("Id") on delete restrict,
    "IsActive"    boolean      not null default true,
    "IsDeleted"   boolean      not null default false,
    "CreatedAt"   timestamp    not null default now(),
    "UpdatedAt"   timestamp    not null default now()
);
create unique index "UX_Products_Sku" on "Products" (lower("Sku"));
create index "IX_Products_CategoryId" on "Products" ("CategoryId");

create table "ProductPrices" (
    "Id"        serial primary key,
    "ProductId" integer       not null references "Products" ("Id"),
    "Price"     numeric(12,2) not null,
    "Date"      timestamp     not null default now()
);
create index "IX_ProductPrices_ProductId" on "ProductPrices" ("ProductId");

create table "ProductCounts" (
    "Id"           serial primary key,
    "ProductId"    integer      not null references "Products" ("Id"),
    "Count"        integer      not null,
    "Date"         timestamp    not null default now(),
    "ChangeReason" varchar(300) not null default ''
);
create index "IX_ProductCounts_ProductId" on "ProductCounts" ("ProductId");

create table "ProductImages" (
    "Id"        serial primary key,
    "ProductId" integer not null references "Products" ("Id") on delete cascade,
    "Path"      text    not null,
    "IsMain"    boolean not null default false,
    "SortOrder" integer not null default 0
);
create index "IX_ProductImages_ProductId" on "ProductImages" ("ProductId");

create table "ProductCharacteristics" (
    "Id"        serial primary key,
    "ProductId" integer      not null references "Products" ("Id") on delete cascade,
    "Name"      varchar(200) not null,
    "Value"     varchar(500) not null,
    "SortOrder" integer      not null default 0
);
create index "IX_ProductCharacteristics_ProductId" on "ProductCharacteristics" ("ProductId");

create table "Orders" (
    "Id"        serial primary key,
    "ClientId"  integer       not null references "Clients" ("Id"),
    "Date"      timestamp     not null default now(),
    "TotalCost" numeric(12,2) not null default 0
);

-- Защита истории заказов: товар из заказа нельзя удалить из БД (restrict).
create table "OrderProducts" (
    "Id"        serial primary key,
    "OrderId"   integer       not null references "Orders" ("Id") on delete cascade,
    "ProductId" integer       not null references "Products" ("Id") on delete restrict,
    "Price"     numeric(12,2) not null,
    "Count"     integer       not null
);
create index "IX_OrderProducts_ProductId" on "OrderProducts" ("ProductId");

create table "OrderStatuses" (
    "Id"       serial primary key,
    "OrderId"  integer   not null references "Orders" ("Id") on delete cascade,
    "StatusId" integer   not null,
    "Date"     timestamp not null default now()
);

-- ---------- Тестовые данные ----------
insert into "Clients" ("Login", "FirstName", "LastName", "Address", "IsAdmin") values
    ('admin',  'Админ',  'Админов', 'Нижний Новгород', true),
    ('client', 'Иван',   'Иванов',  'Нижний Новгород', false);

insert into "Categories" ("Name", "Description", "SortOrder") values
    ('Телефоны',  'Смартфоны и аксессуары', 1),
    ('Ноутбуки',  'Ноутбуки и ультрабуки',  2),
    ('Аксессуары', 'Чехлы, кабели, зарядки', 3);

insert into "Products" ("Name", "Sku", "Description", "CategoryId") values
    ('Смартфон Alpha', 'PHONE-001', 'Тестовый смартфон', 1),
    ('Ноутбук Beta',   'LAPTOP-001', 'Тестовый ноутбук', 2),
    ('Кабель USB-C',   'CABLE-001', 'Кабель 1 м', 3);

insert into "ProductPrices" ("ProductId", "Price") values (1, 29990), (2, 64990), (3, 490);
insert into "ProductCounts" ("ProductId", "Count", "ChangeReason") values
    (1, 12, 'Начальный остаток'), (2, 3, 'Начальный остаток'), (3, 40, 'Начальный остаток');
    /*