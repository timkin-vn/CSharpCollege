/*-- Категории
alter table "Categories"
    add column if not exists "Description" text not null default '',
    add column if not exists "ImagePath"   text null,
    add column if not exists "IsActive"    boolean not null default true,
    add column if not exists "SortOrder"   integer not null default 0;

-- Товары
alter table "Products"
    add column if not exists "Sku"       varchar(64),
    add column if not exists "IsActive"  boolean   not null default true,
    add column if not exists "IsDeleted" boolean   not null default false,
    add column if not exists "CreatedAt" timestamp not null default now(),
    add column if not exists "UpdatedAt" timestamp not null default now();

update "Products" set "Sku" = 'SKU-' || lpad("Id"::text, 6, '0') where "Sku" is null;
alter table "Products" alter column "Sku" set not null;
create unique index if not exists "UX_Products_Sku" on "Products" (lower("Sku"));
create index if not exists "IX_Products_CategoryId" on "Products" ("CategoryId");

-- Роль администратора
alter table "Clients" add column if not exists "IsAdmin" boolean not null default false;

-- Изображения товара
create table if not exists "ProductImages" (
    "Id"        serial primary key,
    "ProductId" integer not null references "Products" ("Id") on delete cascade,
    "Path"      text    not null,
    "IsMain"    boolean not null default false,
    "SortOrder" integer not null default 0
);
create index if not exists "IX_ProductImages_ProductId" on "ProductImages" ("ProductId");

-- Характеристики товара
create table if not exists "ProductCharacteristics" (
    "Id"        serial primary key,
    "ProductId" integer       not null references "Products" ("Id") on delete cascade,
    "Name"      varchar(200)  not null,
    "Value"     varchar(500)  not null,
    "SortOrder" integer       not null default 0
);
create index if not exists "IX_ProductCharacteristics_ProductId" on "ProductCharacteristics" ("ProductId");

-- Защита истории заказов: товар, на который ссылается заказ, нельзя удалить из БД.
do $$
begin
    if to_regclass('"OrderProducts"') is not null
       and not exists (select 1 from pg_constraint where conname = 'FK_OrderProducts_Products_Restrict') then
        alter table "OrderProducts"
            add constraint "FK_OrderProducts_Products_Restrict"
            foreign key ("ProductId") references "Products" ("Id") on delete restrict;
    end if;
end $$;
/*