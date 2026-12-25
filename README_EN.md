[Türkçe](README.md)

---

# Garden Supplies Automation (C# WinForms & SQL Server)

A garden supplies sales and order management desktop application built with C# Windows Forms and Microsoft SQL Server.

## Technologies Used
* **Programming Language:** C# (.NET Windows Forms)
* **Database:** Microsoft SQL Server (local `.mdf` database connection)
* **IDE:** Visual Studio

## Database Schema
The application operates on the following relational tables:
* `Müşteriler` (Customers)
* `Çalışanlar` (Employees)
* `Nakliyeciler` (Shippers)
* `Ürünler` (Products)
* `Kategoriler` (Categories)
* `Satıcılar` (Suppliers)
* `Siparişler` (Orders)
* `Sipariş Detayları` (Order Details)

## Features
* **CRUD Operations:** Add, update, delete, and list records across all tables via a reusable `CrudPanel` component.
* **New Order Interface:** Customer/employee/shipper selection, stock checking, quantity and discount calculations with a live cart grid.
* **Custom UI:** Styled interface with custom palette (`Tema`), grid/button helpers (`Ui`), and tabbed navigation (`TabControl`).

## Setup and Running
1. Clone the repository:
   ```bash
   git clone [https://github.com/10develop/BahceIsleriOtomasyon.git](https://github.com/10develop/BahceIsleriOtomasyon.git)
