CREATE UNIQUE INDEX IF NOT EXISTS "UX_Login" ON "Clients" ("Login");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_StatusValue" ON "Statuses" ("Value");
CREATE INDEX IF NOT EXISTS "IX_LastStock" ON "ProductCounts" ("ProductId","Date" DESC,"Id" DESC);
CREATE INDEX IF NOT EXISTS "IX_LastPrice" ON "ProductPrices" ("ProductId","Date" DESC,"Id" DESC);

INSERT INTO "Statuses" ("Value","StatusDescription")
VALUES (1,'Создан'),(2,'Поступил в обработку'),(3,'Подтверждён'),(4,'Выставлен счёт'),
       (5,'Оплачен'),(6,'Отказ от оплаты'),(7,'Запланирована доставка'),(8,'Доставляется'),
       (9,'Доставлен'),(10,'Отменён'),(11,'Закрыт') ON CONFLICT DO NOTHING;

INSERT INTO "Categories" ("Name")
SELECT label FROM unnest(ARRAY['Наушники','Ноутбуки','Мобильные телефоны','Телевизоры','Холодильники','Кондиционеры']) AS label
WHERE NOT EXISTS (SELECT FROM "Categories" WHERE "Name"=label);

-- Seed once. Never reset a stock level when the app restarts.
DO $$
DECLARE item record; pid int;
BEGIN
    IF EXISTS (SELECT FROM "Clients" WHERE "Login"='demo') THEN RETURN; END IF;
    INSERT INTO "Clients" ("Login","FirstName","LastName","Address")
    VALUES ('demo','Алексей','Орлов','Нижний Новгород'),('guest','Елена','Волкова','Казань')
    ON CONFLICT DO NOTHING;

    FOR item IN SELECT * FROM (VALUES
        ('Наушники','Mini Jack','Проводные, 3.5 мм',350,5),
        ('Наушники','Air 2','Беспроводные, до 24 часов',2890,9),
        ('Наушники','Studio 50','Полноразмерные, закрытые',6150,0),
        ('Мобильные телефоны','Nova 8','128 ГБ, экран 6.1″',15990,4),
        ('Мобильные телефоны','Nova 8 Pro','256 ГБ, экран 6.5″',23990,3),
        ('Ноутбуки','Line 14','14″, 16 ГБ, SSD 512 ГБ',53990,7),
        ('Телевизоры','Vision 43','43″, 4K UHD',32900,2),
        ('Холодильники','Nord 310','310 л, две камеры',41300,6),
        ('Кондиционеры','Breeze 20','Для помещений до 20 м²',25000,2)
    ) AS v(category,title,details,price,qty) LOOP
        INSERT INTO "Products" ("CategoryId","Name","Description")
        VALUES ((SELECT min("Id") FROM "Categories" WHERE "Name"=item.category),item.title,item.details)
        RETURNING "Id" INTO pid;
        INSERT INTO "ProductPrices" ("ProductId","Price","Date") VALUES (pid,item.price,current_date);
        INSERT INTO "ProductCounts" ("ProductId","Count","Date","ChangeReason")
        VALUES (pid,item.qty,clock_timestamp(),'Первая поставка');
    END LOOP;
END $$;
