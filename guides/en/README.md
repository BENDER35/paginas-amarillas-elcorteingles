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