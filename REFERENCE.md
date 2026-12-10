# Tervezési megfigyelések

A [Family Farm Merge áruházi oldalát](https://play.google.com/store/apps/details?id=com.roomperfect.global) és a 3 perc 29 másodperces felvétel teljes hosszán ötmásodpercenként vett képmintákat vizsgáltam. A mintákból az animációk pontos időzítése, a szerveroldali működés és a gazdaság számai nem igazolhatók. A felvétel és a referencia grafikai elemei nem részei a projektnek.

| Idősáv | Megfigyelés | Döntés a saját játékhoz |
|---|---|---|
| 0–20 mp | Illusztrált indítóképernyő, százalékos folyamatjelzés | A garázs és a robot később valós betöltési állapotot mutasson. A prototípus helyi erőforrásokkal indul. |
| 20–40 mp | Jutalom, napi naptár, párhuzamos jutalomsávok, eseményajánlat | Az első rendelést ne takarja felugró ablak. A későbbi napi jutalmak külön nézetbe kerülhetnek. |
| 40–65 mp | Sűrű tárgyrács, felül igények és erőforrások, alul kijelölési információ | A rendelés maradjon látható húzáskor. Az azonos darabok külön számítsanak. A láda energiát csak sikeres előállításkor vonjon le. |
| 65–125 mp | Térkép, építési feladatok és köztes építési látvány, külön eseménypanel | A későbbi város külön képernyőt kapjon. Az első változatban a teljesítés azonnal mezőt old fel. |
| 125–155 mp | Gyűjtemény, rejtett tételek, jutalombeváltás | Felfedezések megőrzése eladás és átadás után is. |
| 155–209 mp | Visszatérés a táblára, tárgyváltozások és eseményjutalmak | Rövid méretanimáció és érintési visszajelzés. A jutalom a tranzakcióval együtt mentődik. |

Az energia, az érme, az XP, a töltési idők és a rendelési feltételek a saját prototípus tesztértékei. A felvételből nem állapítható meg a pontos összevonási algoritmus, a ritka tárgyak esélye vagy az események teljes ciklusa.

