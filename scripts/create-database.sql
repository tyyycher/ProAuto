-- Создание базы данных ProAuto для MySQL

DROP DATABASE IF EXISTS ProAuto;
CREATE DATABASE ProAuto CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ProAuto;

-- Таблица Categories
CREATE TABLE Categories (
    ID_Categories INT NOT NULL PRIMARY KEY,
    Title VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Manufacturer
CREATE TABLE Manufacturer (
    ID_Manufacturer INT NOT NULL PRIMARY KEY,
    Company_Name VARCHAR(50) NOT NULL,
    StartDate DATE NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Client
CREATE TABLE Client (
    ID_Client INT NOT NULL PRIMARY KEY,
    Surname VARCHAR(50) NOT NULL,
    Name VARCHAR(50) NOT NULL,
    Gender CHAR(1) NOT NULL CHECK (Gender IN ('M', 'F')),
    Phone_Number VARCHAR(20) NOT NULL,
    Email VARCHAR(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Staff
CREATE TABLE Staff (
    ID_Staff INT NOT NULL PRIMARY KEY,
    Surname VARCHAR(50) NOT NULL,
    Name VARCHAR(50) NOT NULL,
    Email VARCHAR(50) NOT NULL,
    Number VARCHAR(12) NOT NULL,
    Password VARCHAR(30) NOT NULL,
    Login VARCHAR(30) NOT NULL,
    Position VARCHAR(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Products
CREATE TABLE Products (
    ID_Product INT NOT NULL PRIMARY KEY,
    Title VARCHAR(50) NOT NULL,
    ID_Manufacturer INT NOT NULL,
    ID_Categories INT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Products_Categories FOREIGN KEY (ID_Categories) REFERENCES Categories(ID_Categories),
    CONSTRAINT FK_Products_Manufacturer FOREIGN KEY (ID_Manufacturer) REFERENCES Manufacturer(ID_Manufacturer)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Orders
CREATE TABLE Orders (
    ID_Order INT NOT NULL PRIMARY KEY,
    ID_Client INT NOT NULL,
    ID_Staff INT NOT NULL,
    Date_Orders DATETIME NOT NULL,
    General_sume DECIMAL(10, 2) NOT NULL,
    Status VARCHAR(20) NOT NULL,
    CONSTRAINT FK_Orders_Client FOREIGN KEY (ID_Client) REFERENCES Client(ID_Client),
    CONSTRAINT FK_Orders_Staff FOREIGN KEY (ID_Staff) REFERENCES Staff(ID_Staff)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица Details_Order
CREATE TABLE Details_Order (
    ID_Order_Detail INT NOT NULL PRIMARY KEY,
    ID_Order INT NOT NULL,
    ID_Product INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Total_price DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Details_Order_Orders FOREIGN KEY (ID_Order) REFERENCES Orders(ID_Order),
    CONSTRAINT FK_Details_Order_Products FOREIGN KEY (ID_Product) REFERENCES Products(ID_Product)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Вставка данных

-- Категории
INSERT INTO Categories (ID_Categories, Title) VALUES
(1, 'Масла и технические жидкости'),
(2, 'Фильтры'),
(3, 'Тормозные системы'),
(4, 'Аккумуляторы'),
(5, 'Шины и диски');

-- Производители
INSERT INTO Manufacturer (ID_Manufacturer, Company_Name, StartDate) VALUES
(1, 'Castrol', '1906-01-01'),
(2, 'Bosch', '1886-11-15'),
(3, 'Brembo', '1961-01-01'),
(4, 'Varta', '1888-01-01'),
(5, 'Michelin', '1889-05-28');

-- Клиенты
INSERT INTO Client (ID_Client, Surname, Name, Gender, Phone_Number, Email) VALUES
(1, 'Иванов', 'Алексей', 'M', '+79001234567', 'ivanov@mail.ru'),
(2, 'Петрова', 'Мария', 'F', '+79012345678', 'petrova@gmail.com'),
(3, 'Сидоров', 'Дмитрий', 'M', '+79023456789', 'sidorov@yandex.ru');

-- Сотрудники
INSERT INTO Staff (ID_Staff, Surname, Name, Email, Number, Password, Login, Position) VALUES
(1, 'Кузнецов', 'Сергей', 'kuznetsov@proauto.ru', '79001112233', 'pass123', 'kuznetsov_s', 'Механик'),
(2, 'Морозова', 'Елена', 'morozova@proauto.ru', '79002223344', 'qwerty', 'morozova_e', 'Менеджер по продажам'),
(3, 'Волков', 'Андрей', 'volkov@proauto.ru', '79003334455', 'admin123', 'volkov_a', 'Администратор');

-- Товары
INSERT INTO Products (ID_Product, Title, ID_Manufacturer, ID_Categories, Price) VALUES
(1, 'Моторное масло Castrol 5W-30', 1, 1, 850.00),
(2, 'Масляный фильтр Bosch 3323', 2, 2, 320.00),
(3, 'Тормозные колодки Brembo P85044', 3, 3, 2400.00),
(4, 'Аккумулятор Varta Blue 60Ah', 4, 4, 5200.00),
(5, 'Летняя шина Michelin Pilot Sport 4', 5, 5, 8900.00);

-- Заказы
INSERT INTO Orders (ID_Order, ID_Client, ID_Staff, Date_Orders, General_sume, Status) VALUES
(1, 1, 1, '2025-03-10 14:30:00', 3220.00, 'Выполнен'),
(2, 2, 2, '2025-03-12 10:15:00', 5200.00, 'В обработке'),
(3, 3, 1, '2025-03-15 16:45:00', 11300.00, 'Ожидает оплаты');

-- Детали заказов
INSERT INTO Details_Order (ID_Order_Detail, ID_Order, ID_Product, Quantity, Price, Total_price) VALUES
(1, 1, 1, 1, 850.00, 850.00),
(2, 1, 2, 1, 320.00, 320.00),
(3, 2, 4, 1, 5200.00, 5200.00),
(4, 3, 5, 1, 8900.00, 8900.00),
(5, 3, 3, 1, 2400.00, 2400.00);

SELECT 'База данных ProAuto успешно создана и заполнена тестовыми данными!' AS Result;
