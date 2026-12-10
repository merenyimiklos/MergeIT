# IT Merge · Tech Empire

Magyar nyelvű, offline merge játék. A 0.1.0 változat az első játszható garázsműhely. A Unity projekt és a külön .NET Android alkalmazás ugyanazt a C# játékszabályt, felületet, grafikát és induló adatokat használja.

## Első rendelés

Húzd egymásra a felső sor két szürke routerét. A két sárga kábelt hagyd külön. Az **Átadás** 50 érmét, 10 XP-t és egy új mezőt ad. A narancssárga láda felváltva kábeleket és routereket, a kék számítógépeket ad. A ládák nyolc használat után 45 másodpercig töltődnek.

Koppintással kijelölhetsz egy tárgyat. A türkiz mezők az összevonható párokat mutatják. Az Elrak gombbal helyet szabadíthatsz fel, a Raktárban koppintással veheted vissza a tárgyat. Eladás után a következő tárgyművelet előtt visszavonhatod az eladást. A mentés a készüléken marad.

## Fejlesztés

- `Assets/WorkshopGame.cs` tartalmazza a szabályokat, az állapotot és a verziózott mentést. Az elsődleges fájl mellett egy korábbi érvényes állapot is megmarad.
- `Assets/WorkshopUI.cs` végzi a rajzolást és a gesztuskezelést 700 × 1240 tervezési egységen.
- `Assets/Resources/Workshop.png` a 4 × 4-es saját grafikai atlasz. Az 1–12. ikon három négyszintű láncot alkot, majd két generátor és két szereplő következik.
- `Assets/Resources/Balance.json` adja a gazdaság, a tábla és a hat ismétlődő rendelés alapértékeit. A rendelésekben az ikonok egytől számozott azonosítói szerepelnek. A méretek módosításakor a kezdőkészletet és a mentés kompatibilitását is ellenőrizd.
- `Assets/EmpirePlayer.cs` a Unity megjelenítő, `Android/MainActivity.cs` a külön Android Canvas megjelenítő. A mentési helyük eltérhet. A csomagazonosító azonos, különböző aláírókulcsokkal nem frissíthetők egymásra.

### Unity 6000.3.2f1

Aktív Editor-licenc, Android Build Support, kompatibilis SDK, NDK és JDK szükséges. A Unity Hubban a tároló gyökérmappáját nyisd meg. Az **IT Merge → Prepare** létrehozza az üres indítójelenetet és a JSON kezdeti értékeiből az EmpireConfig ScriptableObjectet. Ezután a Unity változatban a ScriptableObject értékei élnek. A Play mód indításkor automatikusan létrehozza a játékot. Álló Game nézetet és a klasszikus Input Managert használd. Az Android buildhez válts Android platformra, majd válaszd az **IT Merge → Build Android APK** menüt. A Bundle menü csak fejlesztői kiindulópont, kiadási aláírás nincs a tárolóban.

### Külön Android próbaváltozat

.NET 10 SDK, android workload, Android SDK 36 és JDK 21 szükséges. PowerShellben, a saját elérési útjaiddal futtasd.

```powershell
dotnet workload install android
dotnet build Android -t:SignAndroidPackage -p:AndroidSdkDirectory=C:\Sdk -p:JavaSdkDirectory=C:\jdk
adb install -r Android/bin/Debug/net10.0-android/hu.mergeit.techempire-Signed.apk
```

Android 8 vagy újabb, ARM64 vagy x86_64. Fejlesztői aláírású tesztcsomag.

### Ellenőrzés

`dotnet run --project Tests` a játékszabályokat és a mentést teszteli. A `Tests/UnityCheck.ps1` Windows alatt a Unity Roslyn fordítóját és helyi DLL-jeit használja. Az Editor útvonala az `-Editor` kapcsolóval adható meg. Ez a próba nem futtatja a Unity importálást vagy az IL2CPP buildet.

## Határok

Egy ügyfél, három család, két generátor, nyolc raktárhely és hat ismétlődő rendelés érhető el. A gyémánt és XP gyűlik, a költés és a szintlépés későbbi feladat. A város, építkezés, hálózatszimuláció, napi és szezonális rendszerek, teljes enciklopédia, animált nyitójelenet, letöltéskezelés, végleges tartalom és kiadási tesztek még hiányoznak. A prototípus minden erőforrását az alkalmazás tartalmazza.


## A 0.1.0 ellenőrzése

A .NET Android APK Pixel 5 API 31 x86_64 emulátoron teljesítette az első rendelést. A generálás, raktározás és kényszerített leállítás utáni újraindítás után megmaradt az 550 érme, 10 XP, 99 energia, 57 nyitott mező és az eltett kábel. 61 automatikus ellenőrzés sikerült. A Unity C# fordítás a helyi DLL-ekkel sikerült. A Unity Editor aktív licenc hiányában 198-as kóddal leállt, ezért Unity-build és fizikai készülékteszt még nincs.

![A műhely induló táblája](Gameplay.png)
