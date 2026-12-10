# IT Merge · Tech Empire

Magyar nyelvű, offline merge játék. A 0.2.0 változatban a garázsból nyolc fejezet alatt épül fel az Auróra informatikai központ. A Unity projekt és a külön .NET Android alkalmazás ugyanazt a C# játékszabályt, felületet, grafikát és induló adatokat használja.

## Első rendelés

Húzd egymásra a felső sor két szürke routerét. A két sárga kábelt hagyd külön. Koppints Lili kártyájára. Az **Átadás** 50 érmét, 10 XP-t és egy új mezőt ad. A narancssárga láda felváltva kábeleket és routereket, a kék számítógépeket ad. A ládák nyolc használat után 45 másodpercig töltődnek.

Koppintással kijelölhetsz egy tárgyat. A türkiz mezők az összevonható párokat mutatják. Az Elrak gombbal helyet szabadíthatsz fel, a Raktárban koppintással veheted vissza a tárgyat. Eladás után a következő tárgyművelet előtt visszavonhatod az eladást. A mentés a készüléken marad.

## Központ és események

A felső sort húzd vízszintesen. Egyszerre nyolc megbízás él. A türkiz keret azt jelzi, hogy a kért eszköz a táblán van. A raktárból előbb vedd ki a tárgyakat. Az átadás csak az adott ügyfél kérését cseréli le. A robotnál találod a beállításokat.

A **Központ → Építkezés** lapon az első rendelés után 120 érméért nyithatsz szervizt. Az új épülethez szükséges rendelésszám összesített érték. Az építkezés 2 gyémántot, legfeljebb 10 energiát és 3 eseménypontot ad. A színes eseménysáv megnyitja a heti kihívást. Egy átadás 1 pontot ér. A ládák 5, 12 és 20 pontnál vehetők át.

A LAN Party, Retro PC, AI Expo és Fiber Fest ugyanazokat a pontszabályokat használja, más házigazdával. A hét hétfőn 00:00 UTC-kor vált. A napi ajándék és feladat éjfélkor (UTC) újul meg. A hét napos ajándéksor kihagyás után újraindul. A játék a készülék óráját használja.

| Műhely | Központ | Események |
|---|---|---|
| ![Rendelések](Gameplay.png) | ![Építkezés](Campus.png) | ![Események](Events.png) |

## Fejlesztés

- `Assets/WorkshopGame.cs` tartalmazza a szabályokat, az állapotot és a verziózott mentést. Az elsődleges fájl mellett egy korábbi érvényes állapot is megmarad.
- `Assets/WorkshopUI.cs` végzi a rajzolást és a gesztuskezelést 700 × 1240 tervezési egységen.
- `Assets/Resources/Workshop.png` a 4 × 4-es saját grafikai atlasz. Az 1–12. ikon három négyszintű láncot alkot, majd két generátor és két szereplő következik.
- `Assets/Resources/Balance.json` adja a gazdaság, a tábla és a tizenhat rendelés és az építkezés alapértékeit. A rendelésekben az ikonok egytől számozott azonosítói szerepelnek. A méretek módosításakor a kezdőkészletet és a mentés kompatibilitását is ellenőrizd.
- `Assets/EmpirePlayer.cs` a Unity megjelenítő, `Android/MainActivity.cs` a külön Android Canvas megjelenítő. A mentési helyük eltérhet. A csomagazonosító azonos, különböző aláírókulcsokkal nem frissíthetők egymásra.

A WorkshopCampaign.cs kezeli a megbízásokat, a naptárt és a jutalmakat. A WorkshopStory.cs rajzolja a kártyákat és a központot. A WorkshopIntro.cs három betöltési lépést jelenít meg. A Campus.png atlasz nyolc portrét és nyolc épületet tartalmaz.

### Unity 6000.3.2f1

Aktív Editor-licenc, Android Build Support, kompatibilis SDK, NDK és JDK szükséges. A Unity Hubban a tároló gyökérmappáját nyisd meg. Az **IT Merge → Prepare** létrehozza az üres indítójelenetet és a JSON kezdeti értékeiből az EmpireConfig ScriptableObjectet. A korábbi hat rendeléses EmpireConfig esetén a saját módosításaid mentése után hozd létre újra az assetet a friss Balance.json alapján. Ezután a Unity változatban a ScriptableObject értékei élnek. A Play mód indításkor automatikusan létrehozza a játékot. Álló Game nézetet és a klasszikus Input Managert használd. Az Android buildhez válts Android platformra, majd válaszd az **IT Merge → Build Android APK** menüt. A Bundle menü csak fejlesztői kiindulópont, kiadási aláírás nincs a tárolóban.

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

## Tesztállapot és határok

408 ellenőrzés futott le. Pixel 5 API 31 x86_64 emulátoron kipróbáltuk a 0.1.0 mentésének átvételét, az építést, a görgetést, az eseménysávot, az átadást és a napi ajándékot. A v2 mentés a régi tábla, pénznemek, raktár, teljesítések és aktuális első rendelés adataiból indul. A heti célok az új verzióban kezdődnek. Ne távolítsd el a régi alkalmazást a frissítéshez.

A kiadott APK a .NET Android változat. A Unity C# kódot a helyi Editor DLL-ekkel fordítottuk, aktív Editor-licenc híján Unity futáspróba nem történt. Fizikai készülékteszt és Play-kiadás még nincs.

A központ egyetlen, fokozatosan fejlődő telephely. A szabad városépítés, az önálló eseménypályák, a hálózatszimuláció és a bővebb tárgykészlet későbbi feladat. Jelenleg három tárgycsalád és két generátor van.
