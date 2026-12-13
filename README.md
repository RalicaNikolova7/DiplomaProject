# Платформа за управление на детски лагери и школи

Дипломен проект. Уеб приложение, в което родители записват децата си
за лагери и школи, а организаторът управлява програмите и заявките.

## Технологии

- Сървър: ASP.NET Core Web API (.NET 10), Entity Framework Core, ASP.NET Core Identity
- Клиент: React, Vite
- База данни: Microsoft SQL Server 2022

## Структура

- `src/KidsPrograms.Core` – основни класове (програма, смяна, дете, записване)
- `src/KidsPrograms.Application` – DTO класове и интерфейси
- `src/KidsPrograms.Data` – връзка с базата, настройки и миграции
- `src/KidsPrograms.Infrastructure` – услуги с бизнес логиката
- `src/KidsPrograms.Web` – API контролери и стартиране
- `client` – React приложение

## Реализирани функционалности (етап 2)

- Регистрация, вход и изход
- Роли и права за достъп: родител и организатор
- Преглед на програмите без вход
- Добавяне и архивиране на програми от организатора
- Създаване и промяна на смени през API
- Добавяне на деца от родителя, който вижда само своите деца
- Подаване на заявка за записване с проверка на възраст, свободни места и повторение
- Одобряване и отказване на заявки от организатора
- Проверка на въведените данни в клиента и в сървъра

## Оставащи задачи

- Управление на смените и редактиране на програмите от сайта
- Групи и инструктори
- Отчитане на присъствия
- Плащания и финансови отчети
- Отказ от записване и списък на чакащите
- Автоматични тестове

## Стартиране

Нужни са .NET 10 SDK, Node.js 22 и SQL Server.

1. Настройки (паролите не се пазят в хранилището):

        dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<връзка към базата>" --project src/KidsPrograms.Web
        dotnet user-secrets set "Seed:OrganizerEmail" "<имейл>" --project src/KidsPrograms.Web
        dotnet user-secrets set "Seed:OrganizerPassword" "<парола>" --project src/KidsPrograms.Web

2. Създаване на базата:

        dotnet ef database update --project src/KidsPrograms.Data --startup-project src/KidsPrograms.Web

3. Сървър (http://localhost:5032/swagger):

        dotnet run --project src/KidsPrograms.Web --launch-profile http

4. Клиент (http://localhost:5173), в отделен терминал:

        cd client
        npm install
        npm run dev