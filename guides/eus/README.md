# Páginas Amarillas de la Empresa El Corte Inglés

Ikaskia ganbara
Grupo El Corte Ingles eta bere filialen kontaktu datuak eta preferencek ezkontra accessing dizkidunak.

Karakteristikoak
- Kontaktuen busca (telefonoa, epostua, dagoerena)
- Preferenceariaren busca (izena, funtseketa, telefonoa)
- Grupo El Corte Ingles-ren aldizko filialak suptatzen ditu
- JSON fitxategian geratzketa kodea sortzen du
- Lepas informatiko interfaz oso eraginkorra

Preregistüengabeasketak

### Windows (.NET) banaketa
- .NET 8 SDK edo handiagoa
- Windows 10/11 operative system

### Linux (Java) banaketa
- Java Development Kit (JDK) 17 edo handiagoa
- Maven (ezkontra, kodean kompilatzeagatik)
- Linux operative system (Ubuntu/Debian/Fedora-testearen inguruan)

Instalazioa

### Windows (.NET) banaketa
1. Klonbidea descargatu edo repolizorioa
2. Errenzgataratzi: `dotnet run` `net/PaginasAmarillasElCorteIngles` mailean
3. edo build etajalan: `dotnet build` ondoren `dotnet run`

### Linux (Java) banaketa
1. Klonbidea descargatu edo repolizorioa
2. Mailean sakatuta: `cd java/PaginaAmarillasElCorteIngles`
3. Kompilatuz: `mvn compile`
4. Exekutatuz: `mvn exec:java`

Gunakortasunea
Emaitzetak programak ezaginak erakizkete:

1. **Kontaktuen busca** - Telefonoak, epostak eta dagoerak jaso ditut
2. **Preferenceariaren busca** - Izena eta funtseketak jaso ditut
3. **Bi biltzen** - Bi busca hauek egiteko
4. **Irten** - Programak itzali

Emaitza kopiak `results` mailetik artikuluko izena eta Data-eta-orria duen ohorekin gorde armaiten du.

Ikan aktuak
Grupo El Corte Inglesren followingetik:
- El Corte Inglés
- El Corte Inglés Travels
- El Corte Ingles Technology
- El Corte Ingles Fashion
- El Corte Ingles Home
- El Corte Ingles Food
- Cash & Carry
- Compondo
- Médica go
- FloraQueen

Balioak
- Basque abizena. Orrialde osoa. Páginas Amarillas real integration atzerako API webekin edo scraping servisiak aplikatu behar dira.
- Buskera arteko perlartasuna ikasketarako esaten da.
- Emaitzak JSON bilera bezala gordetzeko, horiekin gutxian iteratzi etiketzeko.

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
