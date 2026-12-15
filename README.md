# MergeIT · Tech Empire

Magyar nyelvű merge játék. A 0.11.0 változatban a garázsból nyolc fejezet alatt épül fel az Auróra informatikai központ. A Unity projekt és a külön .NET Android alkalmazás ugyanazt a C# játékszabályt, felületet, grafikát és induló adatokat használja.

## Eszköztár a 0.11.0-ban

A műhelyben a **Gépek** melletti **Eszközök** gombbal nyitható meg. Ha tárgyat jelöltél ki, a gomb helyén zöld chip látható. A tíz eszközből induláskor és régebbi mentés átvételekor is egy-egy darabot kapsz. A napi műhelyládák és a 20-as kombóláda felváltva adják a készlet következő darabját. Az eszköztár a 8-as mentésekkel együtt a korábbi 6-os és 7-es exportokat is beolvassa.

| Eszköz | Hatás |
|---|---|
| Olló | Két eggyel alacsonyabb szintű darabra bont, az egyik megőrzi a minőséget. |
| Klónozó | A tárgyat a minőségével együtt másolja egy szabad mezőre. |
| Joker | Az 1–4. szintű tárgyakat egy szinttel emeli. |
| Fejlesztőchip | Egy szintet ad, legfeljebb a 10. szintig. |
| Szuperjoker | Az 1–8. szintű tárgyakat két szinttel emeli. |
| Kapszula | A következő kivételig külön helyet biztosít a Raktárban. |
| Mágnes | A tárgyakat család, szint és minőség szerint rendezi, a gépeket a helyükön hagyja. |
| Gyorsító | Az összes éppen újratöltődő gépet feltölti. |
| Akkumulátor | 25 staminát ad, akár 100 fölé is. |
| Fagyasztó | Öt sikeres gyártás energiaköltségét fedezi. |

### Kiadási indításpróba

A 0.9.2 AAB-ban hiányzott a MainActivity indítási hídja. A feltöltés előtti gyors ellenőrzés a két támogatott architektúrát vizsgálja. A tényleges indításpróbát elkülönített, futó tesztemulátoron végezd. Az alábbi példa feltelepíti az AAB-ból helyben előállított tesztcsomagokat, majd kétszer ellenőrzi a hidegindítást. A helyi tesztaláírás eltér a Play aláírásától.

```powershell
python Tools/check_startup.py Builds/MergeIT-0.11.0-unsigned.aab
.\Tests\ReleaseStartup.ps1 -Bundle Builds\MergeIT-0.11.0-unsigned.aab -Serial emulator-5584
```

## Induláskori frissítés az Android-kiadásban

A 0.9.2-től a .NET Android alkalmazás induláskor legfeljebb 8 másodpercig vár a Google Play válaszára. Ha a Play új verziót kínál az adott játékosnak, a játék csak annak telepítése után folytatható. A Frissítés gomb az azonnali telepítést indítja, ha ez elérhető, egyébként az áruházi adatlapot nyitja meg. A szükséges verziókódot helyben megjegyzi, így a megszakított frissítés után offline is megmarad a zárolás. Ismert frissítés nélkül a játék offline is elindul.

A valódi folyamatot a Playről telepített 0.9.2-vel és ugyanannak a tesztelőnek elérhető magasabb verziókóddal lehet ellenőrizni. A GitHub APK más aláírást használ.

## Jutalmak

A Kerék naponta egyszer ingyen pörgethető. A nyolc egyforma esélyű mező egyikének jutalmát már a pörgetés elején elmentjük. A napi váltás éjfélkor, a heti hétfőn történik UTC szerint.

A **Heti és XP** lapon a gyártás, összevonás, rendelések és eseményfordulók számítanak. A szintjutalmakat a régebbi mentésekben összegyűjtött XP után is átveheted. Minden új ritkaság rendelésenként egy extra érmét ad. Ha mind a nyolc megvan, a következő ritkaság helyett öt gyémántot kapsz. A ládanyitást animáció kíséri.

![Napi kerék](Wheel.png) ![Heti feladatok](Weekly.png)

## Mentések átvitele Androidon

A **Beállítások → Felhőmentés** menüből kézzel menthetsz helyi fájlba vagy a telefon fájlválasztójában elérhető tárhelyre, például Drive-ra. A `.mit` fájlt az alkalmazás mappáján kívül őrizd meg. Betöltéskor ellenőrizd a felkínált állást, majd hagyd jóvá a cserét. Az előző állás külön visszaállítható. A fájl ellenőrzőösszege a sérülés észlelésére szolgál.

A Play Games mentés a tesztcsomagban nincs bekapcsolva. A külön Play Games Services projekthez engedélyezni kell a Saved Games funkciót, és a hu.mergeit.techempire csomaghoz a telepített alkalmazást aláíró tanúsítvány SHA-1 ujjlenyomatával kell Android-hitelesítő adatot társítani. A build parancshoz a `-p:PlayGamesId=<számszerű projektazonosító>` paramétert add meg. A mentés és betöltés itt is kézi. Teszteld két készüléken, engedélyezett tesztfiókkal a kiadás előtt.

## Állóképesség és napi műhelyládák

A 100 pontos sávból minden sikeres gyártás egy pontot használ. A gép töltete ettől külön fogy. Egy pont alapból két perc alatt tér vissza, az erőmű ezt gyorsítja. 100 ponttól szünetel az időzítő. 100 alá érve új teljes intervallum indul.

A **Jutalom** képernyőn a napi gyártás, összevonás és átadás számít. A bronzláda 5 pontot és 15 érmét, az ezüst 10 pontot és 30 érmét, az arany 20 pontot, 45 érmét és 2 gyémántot ad. A jutalmakkal 100 fölé is mehetsz. A korábbi tartalékot a játék egyszer hozzáadja az egyenleghez. A küldetések UTC éjfélkor váltanak.

| Értesítések | Napi műhelyláda |
|---|---|
| ![Értesítések](Alerts.png) | ![Láda](Chest.png) |

Az Android-alkalmazás induláskor megkérdezi, milyen jelzéseket kérsz. A **Ne kérdezd újra indításkor** a kérdést rejti el. A **Beállítások → Értesítések** menüben később módosíthatod a választást. A bekapcsolás után Android 13-tól a rendszer is engedélyt kérhet.

Az emlékeztetők helyben készülnek. Amikor háttérbe teszed a játékot, a kiválasztott kategóriákban a következő feltöltést, a következő napi és heti váltás utáni reggeli jelzést ütemezi. A napi és heti jelzés időpontja 08:00 UTC. A játék megnyitása törli a függő jelzéseket. A rendszer késleltetheti az érkezést. A telefon újraindítása után a játék következő használatakor ütemez újra.

## Lili oktatása

Új játékban a betöltés után 42 lépéses, interaktív bemutató indul. A türkiz keret jelzi, hol koppints vagy húzz. A magyarázatoknál a **Tovább** gombbal léphetsz. Az első átadás, a 120 érmés szervizépítés és az első PC a saját játékállásod része. Kilépés után onnan folytathatod, ahol abbahagytad.

Frissítéskor a játék egyszer felajánlja a gyakorlást. A **Beállítások → Oktatás újra** külön gyakorlótáblát indít. A gyakorlás nem módosítja a saját műhelyedet, és kilépéskor véget ér. Az **Átugrás** lezárja a bemutatót és kikapcsolja a későbbi tippeket. A **Beállítások → Tippek** kapcsolóval visszakapcsolhatod őket.

A fejezetek, az új rendelési szintek, az első eladás és fejlesztés, a megtelt tábla, a városi építkezés és a négy esemény saját útmutatót kapott. Androidon a kiemelésen kívül homályos és sötét a kép, a Unity-változatban sötétítés látható.

| Oktatás frissítés után | Az első összevonás |
|---|---|
| ![Gyakorlás](Practice.png) | ![Routerek összevonása](Tutorial.png) |

## Első rendelés

Húzd egymásra a felső sor két szürke routerét. A két sárga kábelt hagyd külön. Koppints Lili kártyáján a zöld Átadás sávra. A tárgyikonnal a forrásládát és a receptet, a portréval a teljes listát nézheted meg a tábla fölött. A súgó és a görgetés nem ad át tárgyakat. Az **Átadás** 50 érmét, 10 XP-t és egy új mezőt ad. A frissen teljesíthető rendelés az első helyre kerül. A többi kész megbízás közvetlenül utána látszik.

Koppintással kijelölhetsz egy tárgyat. A türkiz mezők az összevonható párokat mutatják. Az Elrak gombbal helyet szabadíthatsz fel, a Raktárban koppintással veheted vissza a tárgyat. Eladás után a következő tárgyművelet előtt visszavonhatod az eladást. A mentés a készüléken marad.

## Gépek, tárgyak és hang

| Generátorok a 8. fejezetben | Beállítások |
|---|---|
| ![Gépek](Generators.png) | ![Hang](Settings.png) |

A **Műhely → Gépek** menüben válassz generátort és tárgycsaládot, majd koppints a Gyártás gombra vagy a táblán lévő gépre. Egy gyártás egy energiát használ. A nyolc állomás külön kapacitással és töltési idővel működik. A 0.10.0-tól minden sikeres gyártás 1 gép-XP-t ad a 12. szintig. A következő szinthez az aktuális szint 12-szerese kell. Minden szint két töltetet ad és három másodperccel rövidíti az újratöltést, minimum egy másodpercig. Az XP csökkenti az azonnali fejlesztés árát. A tervrajz bármely feloldott gépet egy szinttel fejleszt. A 2. gépszinttől magasabb szintű alkatrészek is készülnek. A gyártás előtt látható a következő tárgy szintje, a maximum a 12. gépszinten 7.

### Minőség és kombók

A minőség független a tárgy szintjétől. A gyártási esélyek normál 79,75%, kiváló 15%, ritka 4%, epikus 1%, legendás 0,2%, mitikus 0,04%, kozmikus 0,01%. A csillagos darabok 10, 25, 50, 100, 150 vagy 200 százalékkal többet érnek. A rendelés az összetevők átlagos százalékos bónuszát fizeti ki, felfelé kerekítve. Összevonáskor a jobb minőség öröklődik, két azonos csillag eggyel magasabb minőséget ad a kozmikus fokozatig.

A **Gépek → Kombó** megmutatja a következő célokat. A műhelybeli összevonások száma szünet után is megmarad. A 3., 5., 10., 15., 20. és 30. lépés jutalma rendre 5 érme, 2 és 10 energia, a létrehozott tárgy normál másolata, kombóláda, végül egy tervrajz. Ha minden gép maximális szintű, a tervrajz helyett 5 kristály jár. A sorozat újraindul.

A 7-es mentési formátum a régi helyi állásokat és a 6-os exportokat beolvassa. Visszaváltás előtt tartsd meg a korábbi exportot, mert a régi alkalmazás nem ismeri az új mezőket.

A **Központ → Történet** építkezései nyitják meg a gépeket. Az Albumban csak a feloldott családok láthatók. A vevők minden kért tárgyát elő tudod állítani a már megnyitott gépekkel. A korábbi mentésből megmaradnak a tárgyak és a gépfejlesztések. A még zárolt gépek a saját fejezetükben térnek vissza. Ha nincs szabad mező, a Gépek menüből gyárthatsz, és később helyezheted el a gépet.

| Fejezet | Új gép | Új gyűjtemények |
|---|---|---|
| Garázsműhely | Hálózati doboz | Kábel, router |
| Számítógép-szerviz | IT-raktár | PC |
| Műhely és szaküzlet | Szerszámosláda | Szerszám, alkatrész és az IT-raktárban monitor, laptop, telefon |
| Hálózati iroda | PC-alkatrészek | Processzor, memória, alaplap és a hálózati dobozban switch, tűzfal |
| Szervercsarnok | Szerverterem | Szerver, merevlemez, SSD |
| Adatközpont | Fejlesztői gép | Adatbázis |
| Robotikai labor | Robotikai labor | Robot |
| Auróra IT-központ | AI-labor | Videókártya, AI-modul |

Mindegyik tárgycsalád tíz szintig fejleszthető. A magasabb szintek közös családikont használnak, a fokozatot szám jelzi. Az Albumban a nyilakkal lapozhatsz a családok között. A 216 korábbi rendelési recept mellé 8 garázsrendelés és 18 bevezető megbízás került. Az új receptek kezdetben legfeljebb kettes főtárgyat kérnek. Öt teljesítésenként további szint nyílik meg, negyven teljesítés után a tízes szint is elérhető.

A felső **Beállítások** gomb nyitja a nyelv, rezgés, háttérzene és effektek vezérlését. A két hangcsatorna külön kapcsolható, a csúszkák és a +/− gombok mentik a hangerőt. A helyi hangfájlokat a Tools/compose_audio.py állítja elő. A zene nyolcütemes, 104 BPM-es saját szerzemény. A beállítások kezdőértéke zenénél 35%, effekteknél 65%.

## Auróra város

A Központban elsőként a Város nyílik meg. Húzd a térképet egy ujjal, nagyíts két ujjal vagy a + és − gombokkal (55–185%). A házikó középre állítja a térképet. A heti rendezvény sátrára vagy a bal felső eseményjelzőre koppintva megnyílik a pályaválasztó. A központi épület a Történet lapra vezet.

A nyolc fix telek mindegyikén választhatsz típust a nyilakkal. Típusonként legfeljebb két épület lehet. Építés után az épület típusa és helye rögzített. A négy szint ára sorrendben 90, 180, 360 és 600 érme. Minden építkezés és fejlesztés 3 heti pontot ad. A bónuszok összeadódnak.

| Épület | Hatás szintenként |
|---|---|
| Szaküzlet | +2 érme átadásonként |
| Adótorony | +1 XP átadásonként |
| Robotlabor | 2 másodperccel rövidebb következő ládatöltés |
| Erőmű | 5 másodperccel gyorsabb energia-visszatöltés |

A WorkshopCity.cs kezeli a kamerát, a telkeket és a forgalmat. A Traffic.png és District.png négyoszlopos atlaszok. A WorkshopOrderHelp.cs kezeli az átadást és a tárgysúgót.

## Eseménypályák

A városi sátorból mind a négy játék elérhető. A WorkshopFestivals.cs kezeli a játékszabályokat, a WorkshopFestivalUI.cs a pályákat, a Festivals.png a 16 tárgyat. Mindegyik négy fordulós, külön mentett pálya. Nem igényelnek műhelyenergiát.

| Pálya | Feladat | Első forduló |
|---|---|---|
| LAN Party | Húzd össze az egyező tárgyakat, vagy koppints egymás után a párra. A döntőben két kupát készíts. | 60 érme, 10 XP |
| Retro PC | Keresd meg a lefordított eszközpárokat. | 30 érme, 25 XP |
| AI Expo | Ismételd meg a felvillanó ikonok sorrendjét. A bemutató újrajátszható. | 20 érme, 10 XP, 2 gyémánt |
| Fiber Fest | Koppintással forgasd a vezetékeket. Minden mezőt csatlakoztass a bal felső forráshoz. | 40 érme, 15 XP, 1 gyémánt |

A jutalom a forduló sorszámával szorzódik, a negyedik forduló további 3 gyémántot ad. A kiemelt pálya fordulónként 3, a többi 2 heti pontot ér. A pályák hétfőn 00:00 UTC-kor újraindulnak, a jóváírt jutalmak megmaradnak.

| Választó | Mintalabor | Optikai hálózat |
|---|---|---|
| ![Pályák](FestivalHub.png) | ![AI Expo](AIExpo.png) | ![Fiber Fest](FiberFest.png) |

## Központ és események

A felső sort húzd vízszintesen. Egyszerre nyolc megbízás él. A türkiz keret azt jelzi, hogy a kért eszköz a táblán van. A raktárból előbb vedd ki a tárgyakat. Az átadás csak az adott ügyfél kérését cseréli le. A felső Beállítások gomb minden játéknézetből elérhető.

A **Központ → Történet** lapon az első rendelés után 120 érméért nyithatsz szervizt. Az új épülethez szükséges rendelésszám összesített érték. Az építkezés 2 gyémántot, legfeljebb 10 energiát és 3 eseménypontot ad. A színes eseménysáv megnyitja a heti kihívást. Egy átadás 1 pontot ér. A ládák 5, 12 és 20 pontnál vehetők át.

A LAN Party, Retro PC, AI Expo és Fiber Fest ugyanazokat a pontszabályokat használja, más házigazdával. A hét hétfőn 00:00 UTC-kor vált. A napi ajándék és feladat éjfélkor (UTC) újul meg. A hét napos ajándéksor kihagyás után újraindul. A játék a készülék óráját használja.

| Műhely | Központ | Események |
|---|---|---|
| ![Rendelések az összes géppel](Gameplay.png) | ![Város](City.png) | ![Események](CityEvent.png) |

## Fejlesztés

- `Assets/WorkshopGame.cs` tartalmazza a szabályokat, az állapotot és a verziózott mentést. Az elsődleges fájl mellett egy korábbi érvényes állapot is megmarad.
- `Assets/WorkshopUI.cs` végzi a rajzolást és a gesztuskezelést 700 × 1240 tervezési egységen.
- `Assets/Resources/Workshop.png` a 4 × 4-es saját grafikai atlasz. Az 1–12. ikon három négyszintű láncot alkot, majd két generátor és két szereplő következik.
- `Assets/Resources/Balance.json` adja a gazdaság, a tábla és a tizenhat rendelés és az építkezés alapértékeit. A rendelésekben az ikonok egytől számozott azonosítói szerepelnek. A méretek módosításakor a kezdőkészletet és a mentés kompatibilitását is ellenőrizd.
- `Assets/EmpirePlayer.cs` a Unity megjelenítő, `Android/MainActivity.cs` a külön Android Canvas megjelenítő. A mentési helyük eltérhet. A csomagazonosító azonos, különböző aláírókulcsokkal nem frissíthetők egymásra.

A WorkshopCampaign.cs kezeli a megbízásokat, a naptárt és a jutalmakat. A WorkshopStory.cs rajzolja a kártyákat és a központot. A WorkshopIntro.cs három betöltési lépést jelenít meg. A Campus.png atlasz nyolc portrét és nyolc épületet tartalmaz.

### Unity 6000.3.2f1

Aktív Editor-licenc, Android Build Support, kompatibilis SDK, NDK és JDK szükséges. A Unity Hubban a tároló gyökérmappáját nyisd meg. Az **MergeIT → Prepare** létrehozza az üres indítójelenetet és a JSON kezdeti értékeiből az EmpireConfig ScriptableObjectet. A korábbi hat rendeléses EmpireConfig esetén a saját módosításaid mentése után hozd létre újra az assetet a friss Balance.json alapján. Ezután a Unity változatban a ScriptableObject értékei élnek. A Play mód indításkor automatikusan létrehozza a játékot. Álló Game nézetet és a klasszikus Input Managert használd. Az Android buildhez válts Android platformra, majd válaszd az **MergeIT → Build Android APK** menüt. A Bundle menü csak fejlesztői kiindulópont, kiadási aláírás nincs a tárolóban.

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

## Play-előkészítés

A Debug APK tesztaláírással frissíti a korábbi GitHub-kiadást. A kiadási csomag helyben a következő paranccsal állítható elő.

```powershell
dotnet build Android -c Release -p:AndroidSdkDirectory=C:\Sdk -p:JavaSdkDirectory=C:\jdk
```

A net10.0-android kimenetben a hu.mergeit.techempire.aab fájlt kell a megfelelő feltöltőkulccsal aláírni. A fejlesztői kulccsal automatikusan aláírt csomagot ne használd Play-kiadásra. A 0.9.0 célverziója API 36. A Play Console-ban a kiadás előtt még szükséges az adatvédelmi oldal, az adatbiztonsági és tartalmi nyilatkozatok, a korhatár és az áruházi adatlap ellenőrzése. A GitHub-tesztelők mentéseinek átviteléről az aláírásváltás előtt gondoskodni kell.

A 0.11.0 aláírásához másold az aláíratlan fájlt a `Builds/MergeIT-0.11.0-unsigned.aab` útvonalra. A `Tools/Sign-MergeIT.cmd` a C:\jdk vagy a JAVA_HOME JDK-ját használja. A már regisztrált mergeit-upload.p12 fájlt keresi a felhasználó .android mappájában. A JDK közvetlenül kéri a jelszót. A kulcsot és a jelszót külön, biztonságosan őrizd meg. Sikeres ellenőrzés után a kimenet `Builds/MergeIT-0.11.0-play.aab`.

## Tesztállapot és határok

Android 15 emulátoron ellenőriztem az értesítés engedélyezését, az újratöltött gép jelzését, a beállítás mentését, a kikapcsolást és a bronzláda jutalmát.

A 0.9.0-s APK-val Pixel 5 API 31 emulátoron sikerült a kerékpörgetés, a helyi export, az ellenőrzőösszeg független ellenőrzése és a visszatöltés. A visszatöltés előtti beállításokat a külön mentés megőrizte. Drive és Play Games fiókkal még nem történt próba.

2786 sikeres automatikus ellenőrzés, köztük mind a 16 forduló megoldása és a rajzolási kód futtatása. Pixel 5 API 31 x86_64 emulátoron ellenőriztem a 0.6.0 mentésének átvételét, az oktatást, a folytatást a 10. lépéstől az alkalmazás leállítása után, valamint a gyakorlás átugrását. A játék helyi fájlokból indul és offline használható. Az indítóképernyő a grafika, majd a konfiguráció és a mentés betöltését mutatja, lépésenként 400 ms szünettel.

Az APK a .NET Android változat. A Unity-forrás helyi Editor DLL-ekkel lefordult. Unity futáspróba, fizikai telefonos teszt és Play-kiadás még nincs. Az APK-t eltávolítás nélkül telepítsd az előző GitHub-verzióra. A későbbi Play-kiadás külön aláírása miatt eltávolítás előtt exportáld a mentést.

## Zárt Play-teszt

A [MergeIT Play Alpha](https://github.com/merenyimiklos/MergeIT/actions/workflows/play-alpha.yml) munkafolyamat a main ágról indítható. Csak az Alpha tesztcsatornát kezeli. Az aláírókulcs és a jelszó a helyi gépen marad. A GitHub OIDC és a Google Workload Identity Federation rövid ideig érvényes hozzáférést biztosít a kiadási feladatnak. A szolgáltatásfiók a fejlesztői fióktól további jogosultságokat örököl, ezért a workflow módosítását kezeld kiemelt figyelemmel.

1. Emeld az ApplicationVersion értékét az Android/MergeIT.csproj fájlban. A Play minden új feltöltéshez új verziókódot vár. Frissítsd az ApplicationDisplayVersion értékét és a Play/notes/whatsnew-hu-HU kiadási jegyzetet. A változtatásokat küldd a main ágra.
2. Fordíts helyben vagy indítsd a **build** módot. A letöltött aláíratlan fájlt mentsd Builds/MergeIT-VERZIÓ-unsigned.aab néven. Használd a kijelzett verziót, például 0.11.0. A fájl sose legyen a fejlesztői kulccsal automatikusan aláírt változat.
3. Futtasd a Tools/Sign-MergeIT.cmd fájlt a már regisztrált MergeIT kulccsal. A kulcs elvesztése esetén a Play Console-ban kérj feltöltőkulcs-visszaállítást.
4. Indítsd el a Tools/Play-Alpha.cmd fájlt, vagy húzd rá a helyileg aláírt AAB-t. A programhoz Python 3, JDK, .NET Android SDK és a repóhoz írási joggal bejelentkezett GitHub CLI szükséges. A fájl egy nem publikált GitHub Release-piszkozatba kerül. Ezt a piszkozatot hagyd nem nyilvánosan.
5. Az **1 / check** a korábban előkészített csomagot összeveti a Play könyvtárával, a tesztcsatorna módosítása nélkül. A **2 / draft** új Play-piszkozatot hoz létre, amelyet a Console-ban kell befejezni. A **3 / completed** közvetlenül a zárt tesztre küldi az új csomagot. Ez Google-felülvizsgálatot indíthat. Ugyanazzal a kóddal ne indítsd mindkét feltöltést. Az indításkor megjelenő GitHub-hivatkozáson ellenőrizd az eredményt.

A GitHub weboldalán a kézi futtatáshoz az indító által kiírt asset_id és SHA-256 szükséges. A workflow az aláírást és az ujjlenyomatot is ellenőrzi. Az API-művelet előtt fejezd be a kézi szerkesztést a Play Console-ban.
