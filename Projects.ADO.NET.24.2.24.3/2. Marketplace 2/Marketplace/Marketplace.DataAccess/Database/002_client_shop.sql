/*-- Профиль и вход клиента. PasswordHash: только хеш, пароль в открытом виде не хранить.
alter table "Clients"
    add column if not exists "Email"        varchar(254) not null default '',
    add column if not exists "Phone"        varchar(20)  not null default '',
    add column if not exists "PasswordHash" text         null;
create unique index if not exists "UX_Clients_Email"
    on "Clients" (lower("Email")) where "Email" <> '';

-- Корзина: хранится в БД, поэтому переживает выход из учётной записи.
-- Price фиксируется в момент добавления.
create table if not exists "CartItems" (
    "Id"        serial primary key,
    "ClientId"  integer       not null references "Clients" ("Id") on delete cascade,
    "ProductId" integer       not null references "Products" ("Id") on delete cascade,
    "Price"     numeric(12,2) not null check ("Price" >= 0),
    "Count"     integer       not null check ("Count" > 0),
    "AddedAt"   timestamp     not null default now(),
    unique ("ClientId", "ProductId")
);

-- История изменений зафиксированной цены (не пропадает при удалении позиции).
create table if not exists "CartPriceHistory" (
    "Id"        serial primary key,
    "ClientId"  integer       not null references "Clients" ("Id") on delete cascade,
    "ProductId" integer       not null references "Products" ("Id") on delete cascade,
    "OldPrice"  numeric(12,2) not null,
    "NewPrice"  numeric(12,2) not null,
    "Date"      timestamp     not null default now()
);

-- Заказы
alter table "Orders"
    add column if not exists "Date"            timestamp     not null default now(),
    add column if not exists "TotalCost"       numeric(12,2) not null default 0,
    add column if not exists "DeliveryAddress" varchar(300)  not null default '',
    add column if not exists "Status"          integer       not null default 1; -- 1 = Created
create index if not exists "IX_Orders_ClientId" on "Orders" ("ClientId", "Date" desc);

-- Позиции: Price = цена за единицу с учётом скидки, Discount = скидка на единицу.
alter table "OrderProducts"
    add column if not exists "Price"    numeric(12,2) not null default 0,
    add column if not exists "Count"    integer       not null default 1,
    add column if not exists "Discount" numeric(12,2) not null default 0;
create index if not exists "IX_OrderProducts_OrderId" on "OrderProducts" ("OrderId");

create table if not exists "OrderStatuses" (
    "Id"       serial primary key,
    "OrderId"  integer   not null references "Orders" ("Id") on delete cascade,
    "StatusId" integer   not null,
    "Date"     timestamp not null default now()
);
*/