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