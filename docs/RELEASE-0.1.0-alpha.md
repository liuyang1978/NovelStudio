# NameStudio 0.1.0-alpha

Windows x64 portable self-contained .NET 9 preview. Extract the entire Actions artifact and launch NameStudio.Wpf.exe. Keep Data and native dependencies beside the executable.

Included: 26 culture catalogs, bilingual name generation, SQLite person storage, family generation, custom relationships, basic family and relationship graphs, world switching, settings and database backup.

Limitations: historical samples are not individually verified; culture-specific naming rules are simplified; graph layout and database restoration are incomplete. No code signing or installer. This is a testing build, not a production release. .NET 9 is out of support.

Local packaging:
```powershell
dotnet test NameStudio.sln -c Release
dotnet publish NameStudio.Wpf/NameStudio.Wpf.csproj -c Release -r win-x64 --self-contained true -p:Version=0.1.0-alpha -o publish
Compress-Archive -Path publish/* -DestinationPath NameStudio-v0.1.0-alpha-win-x64.zip
```

Data is stored under %LocalAppData%\NameStudio. Back up existing data before testing.
