# Lab01 — AlarmClock

**Change vs course template:** completely different UI — dark digital dashboard with live clock, countdown, progress-to-alarm bar, status line; wake dialog with **Отложить +5 мин**; **Проверить сейчас** for demo without waiting.

**Startup project:** `AlarmClock.App` (WinExe). `AlarmClock.Core` is a class library — do **not** start it.

## Как открыть в Visual Studio (Windows, диск C:)

1. Установите **.NET 8 SDK** и рабочую нагрузку **Desktop / Windows Forms**:  
   https://dotnet.microsoft.com/download/dotnet/8.0  
   (жёлтая полоса «required .NET version not installed» = SDK 8 не установлен или нет Desktop workload).
2. Распакуйте `csharp-retake-labs.zip` на рабочий стол, например  
   `C:\Users\<имя>\Desktop\csharp-retake\`.
3. Откройте файл решения:  
   `Labs\Lab01-AlarmClock\AlarmClock.sln`  
   (в решении **первым** идёт `AlarmClock.App` — его и нужно запускать).
4. В **Обозревателе решений** щёлкните правой кнопкой по **AlarmClock.App** →  
   **Назначить запускаемым проектом** / **Set as Startup Project**.
5. Нажмите **F5** (или зелёный ▶ «AlarmClock.App»).

Если снова выбрана библиотека Core: снова ПКМ по **AlarmClock.App** → назначить запускаемым.  
Не запускайте `AlarmClock.Core` — появится ошибка «A project with an Output type of Class Library cannot be started directly».

Альтернатива без VS: двойной щелчок по `run-app.bat` или в PowerShell:

```powershell
cd Labs\Lab01-AlarmClock
dotnet run --project AlarmClock.App
```

## Put on Windows Desktop (C:)

1. Copy `csharp-retake-labs.zip` from Project docs (`docs/csharp-retake/`).
2. Extract on the Windows PC to Desktop, e.g. `C:\Users\<you>\Desktop\csharp-retake\`.
3. Open `Labs\Lab01-AlarmClock\AlarmClock.sln` in Visual Studio 2022.

Cloud agents cannot write to `C:\Users\...\Desktop` until Cursor is connected on that Windows PC.

## Requirements

- Windows 10/11
- Visual Studio 2022 **or** .NET 8 SDK
- Target: `net8.0-windows` (WinForms) — needs **.NET 8 Desktop** runtime/SDK  
  Install: https://dotnet.microsoft.com/download/dotnet/8.0

## Demo checklist

1. Window opens with dark UI and current time.
2. Click **Проверить сейчас** (or wait for the set alarm minute).
3. Wake dialog: **Выключить** or **Отложить +5 мин**.
4. Closing wake with ✕ also dismisses the signal.

## Interactive note

GUI must run on **Windows**. Linux cloud can only build (with `EnableWindowsTargeting`).
