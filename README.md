## Tạo solution + 2 microservices

mkdir MicroservicesDemo
cd MicroservicesDemo

dotnet new sln

1. Tạo 2 service

dotnet new webapi -n UserService
dotnet new webapi -n PostService

2. Add vào solution

dotnet sln add UserService
dotnet sln add PostService

## Cài package

1. UserService

cd UserService

dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package RabbitMQ.Client --version 6.4.0

2. PostService

cd PostService

dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package RabbitMQ.Client --version 6.4.0

## Tạo DB UserService

cd UserService

dotnet tool install --global dotnet-ef --version 8.0.2
dotnet ef migrations add Init
dotnet ef database update

## Tạo DB PostService

cd PostService

dotnet tool install --global dotnet-ef --version 8.0.2
dotnet ef migrations add Init
dotnet ef database update

## Chạy RabbitMQ

docker run -d -p 15672:15672 -p 5672:5672 --hostname my-rabbit --name some-rabbit rabbitmq:3-management

Mở http://localhost:15672

## Chạy hệ thống

cd UserService
dotnet run
http://localhost:5076//swagger
cd PostService
dotnet run

## Hướng dẫn cài đặt

1. Install .NET 8
2. Run RabbitMQ
   docker run -d -p 15672:15672 -p 5672:5672 --hostname my-rabbit --name some-rabbit rabbitmq:3-management
3. Run migration (UserService & PostService)
   dotnet ef database update
4. Run services (UserService & PostService)
   dotnet run

## Điều kiện chạy được

1. .Net 8
2. Docker Destop
