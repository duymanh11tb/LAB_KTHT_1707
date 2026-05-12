# Lab 2 - Student Manager with MongoDB

Project console C# quan ly sinh vien, luu du lieu bang MongoDB.

## Cau hinh MongoDB

Mac dinh chuong trinh ket noi toi MongoDB local:

```text
mongodb://localhost:27017
```

Database: `studentmanager`

Collection: `students`

## Dung MongoDB Atlas

Khong nen luu username/password truc tiep trong source code. Hay dat connection string bang bien moi truong truoc khi chay app.

Vi du password co ky tu `@` thi phai doi thanh `%40`.

```powershell
$env:MONGODB_CONNECTION_STRING="mongodb+srv://manhduy:manhduy11%40@studentmanager.xcfnxen.mongodb.net/?appName=studentmanager"
dotnet run
```

## Chay chuong trinh

```powershell
dotnet restore
dotnet run
```
