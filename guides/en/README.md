# Yellow Pages of El Corte Inglés Company

## Overview
This program allows searching for contact data and reference persons of the Grupo El Corte Inglés company and its subsidiaries through business directories (Yellow Pages).

## Features
- Contact data search (phone, email, address)
- Reference persons search (name, position, phone)
- Compatible with all Grupo El Corte Inglés subsidiaries
- Generates JSON files with results
- Intuitive command-line interface

## Prerequisites

### Windows (.NET) Version
- .NET 8 SDK or higher
- Windows 10/11 operating system

### Linux (Java) Version
- Java Development Kit (JDK) 17 or higher
- Maven (optional, for compilation)
- Linux operating system (tested on Ubuntu/Debian/Fedora)

## Installation

### Windows (.NET) Version
1. Download or clone the repository
2. Run: `dotnet run` from the `net/PaginasAmarillasElCorteIngles` folder
3. Or build and run: `dotnet build` followed by `dotnet run`

### Linux (Java) Version
1. Download or clone the repository
2. Enter the folder: `cd java/PaginaAmarillasElCorteIngles`
3. Compile: `mvn compile`
4. Run: `mvn exec:java`

## Usage
When running the program, the following options will be displayed:

1. **Search contact data** - Gets phone numbers, emails and addresses
2. **Search reference persons** - Gets names and positions of contacts
3. **Search both** - Runs both searches
4. **Exit** - Closes the program

Results will be automatically saved in the `results` folder with a filename including the date and time.

## Included Companies
The program searches in the following Grupo El Corte Inglés subsidiaries:
- El Corte Inglés
- El Corte Inglés Travels
- El Corte Inglés Technology
- El Corte Inglés Fashion
- El Corte Inglés Home
- El Corte Inglés Food
- Cash & Carry
- Compondo
- Médica go
- FloraQueen

## Notes
- The current search uses simulated data. For real integration with Yellow Pages, it is necessary to implement web APIs or scraping services.
- It is recommended to have a pause between searches to avoid rate limits on the service.
- Results are saved in JSON format for easier subsequent processing.

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
