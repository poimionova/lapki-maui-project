# MAUI-проект «Лапки»

Технологии: C#, .NET MAUI, XAML. Целевые платформы: Android и Windows.

Требования: .NET 10 SDK, Visual Studio 2022 с workload «.NET Multi-platform App UI development», Android SDK/эмулятор для Android.

Запуск: открыть `MauiShelterApp.csproj` в Visual Studio, дождаться восстановления пакетов, выбрать Android Emulator или Windows Machine и нажать Run.

Через терминал:
```bash
dotnet workload install maui
dotnet restore
dotnet build -f net10.0-android
```

Данные сохраняются локально в Preferences в виде JSON. Серверной базы и синхронизации между устройствами нет.
