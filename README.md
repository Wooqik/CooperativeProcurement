# CooperativeProcurement

Учебный веб‑API для заявок на закупку потребительского кооператива. API создаёт заказ, рассчитывает сумму, показывает заказы и обновляет их статус. Заказы хранятся в локальном JSON-файле `orders.json`.

## Архитектура

| Проект | Назначение |
| --- | --- |
| Core | Доменные модели, бизнес-правила и интерфейс репозитория |
| Infrastructure | Реализация JSON-репозитория |
| WebAPI | HTTP-контроллер, Swagger и настройка DI |
| Analyzers | Синтаксический и семантический анализ на Roslyn |
| Tests | Модульные тесты xUnit с Moq, FluentAssertions и Coverlet |

## Запуск

Для локального запуска нужен .NET SDK 8.0. Из корня репозитория:

```powershell
dotnet restore
dotnet run --project CooperativeProcurement.WebAPI --no-launch-profile -- --environment Development --urls http://localhost:8080
```

Для запуска в Docker:

```powershell
docker build -t cooperativeprocurement:latest .
docker run --rm --name coop-api -p 127.0.0.1:8080:8080 -e ASPNETCORE_ENVIRONMENT=Development cooperativeprocurement:latest
```

Swagger UI доступен по адресу [http://localhost:8080/swagger/index.html](http://localhost:8080/swagger/index.html). Для долговременного хранения при пересоздании контейнера требуется сохранять файл данных вне контейнера.

## API

| Метод | Маршрут | Результат |
| --- | --- | --- |
| GET | `/api/PurchaseOrder` | Список заказов |
| GET | `/api/PurchaseOrder/{id}` | Заказ по идентификатору или 404 |
| POST | `/api/PurchaseOrder` | Создание заказа, ответ содержит `id` |
| PATCH | `/api/PurchaseOrder/{id}/status` | Изменение статуса |

Пример тела POST:

```json
{"supplierName":"ООО Ромашка","items":[{"name":"Чай","quantity":2,"unitPrice":75.50}]}
```

Пример тела PATCH для статуса Processing:

```json
{"status":1}
```

Коды статусов идут от 0 до 4 в порядке New, Processing, Shipped, Delivered, Cancelled. Доставленный или отменённый заказ нельзя перевести в другой статус.

## Проверки

```powershell
dotnet test CooperativeProcurement.sln -c Release --collect "XPlat Code Coverage" --results-directory TestResults
dotnet format CooperativeProcurement.sln --severity error --verify-no-changes
```

Cobertura XML сохраняется в `TestResults/**/coverage.cobertura.xml`. Чек-лист инспекции расположен в [docs/inspection.md](docs/inspection.md).

GitHub Actions при push и pull request для `main` и `master` восстанавливает зависимости, собирает решение, запускает тесты с покрытием и проверяет форматирование. Затем workflow собирает Docker-образ, запускает контейнер и проверяет Swagger и HTTP API. GitHub сохраняет отчёт Cobertura как артефакт запуска.

## Автор

[Wooqik](https://github.com/Wooqik)
