# Climate Measurement System

Mievan väderinformation är tjänst som visar senaste värdet för utomhustemperatur, inomhustemperatur och luftfuktighet inomhus i Vega på en webbsida. Värdena uppdateras var 10:e minut. 

## Kom igång

Instruktioner för att starta backend och dashboard

1. Öppna lösningen i Visual Studio.
2. Starta backend-projektet.
3. Kontrollera att API:et är tillgängligt via Scalar.
4. Starta dashboarden.
5. Starta relay-applikationen och konfigurera den att skicka utomhustemperatur data till API-endpoints `.\ClimateRelay.exe -type outside-temp -url "https://localhost:8000/api/measurements/outside/temperature"`
6. Starta relay-applikationen och konfigurera den att skicka inomhustemperatur data till API-endpoints `.\ClimateRelay.exe -type inside-temp -url "https://localhost:8000/api/measurements/inside/temperature"`
7. Starta relay-applikationen och konfigurera den att skicka luftfuktighet inomhus data till API-endpoints `.\ClimateRelay.exe -type inside-humidity -url "https://localhost:8000/api/measurements/inside/humidity"`
8. Verifiera att mätvärden visas och uppdateras i dashboarden.

## Endpoint-adresser

| Mätområde | Ta emot mätvärde | Hämta mätvärde |
| :--- | :--- | :--- |
| Utomhustemperatur | POST /api/measurements/outside/temperature | GET /api/measurements/outside/temperature/latest |
| Inomhustemperatur | POST /api/measurements/inside/temperature | GET /api/measurements/inside/temperature/latest |
| Luftfuktighet inomhus	| POST /api/measurements/inside/humidity | GET /api/measurements/inside/humidity/latest | 

## System

Systemet tar emot klimatdata från sensorenheter, validerar och exponerar senaste mätvärden via ett REST API samt presenterar dem i en dashboard som uppdateras automatiskt.
 
## Dataflöde

`Datakällor → MQTT-broker → Relay-applikation → ASP.NET Core API → Dashboard`
 
- **Datakällor & relay:** Lärarens relay-applikation hämtar mätdata från datakällorna och skickar den vidare via HTTP `POST` till respektive endpoint i vårt API.
- **Backend (modulär monolit):** En gemensam ASP.NET Core-applikation (`ClimateMeasurementSystem.Api`) uppdelad i gemensamma modeller/statuskoder (`Shared`) och avgränsade moduler per mätområde (`Modules`). Varje modul delar upp ansvaret i endpoints (HTTP), service (validering och affärsregler) samt lagring/repository, kopplade med Dependency Injection.
- **Dashboard:** En enkel webbdashboard i HTML, CSS och JavaScript som hämtar senaste mätvärden via API:ets `GET`-endpoints med automatisk uppdatering och visar tydlig status om data saknas eller API:et inte nås.

## Ansvarsfödelning

| Gruppmedlem | Ansvarsområde |
| :--- | :--- |
| Evgenios K. | Utomhustemperatur (OutsideTemperature) |
| Anikó S.	| Inomhustemperatur (InsideTemperature) |
| Mikaela M. | Luftfuktighet inomhus (InsideHumidity) |

## Tekniska val, AI-användning och begränsningar

Backenden är utvecklad i C# med ASP.NET Core Minimal API och är strukturerad som en modulär monolit. Varje mätområde är implementerat som en separat modul med egna endpoints, services och repositories. Mätvärden lagras i minnet under applikationens körning. Dashboarden hämtar den senaste mätdata från API:et och uppdateras automatiskt med jämna mellanrum.

AI har använts som stöd vid framtagning av kodstruktur, valideringslogik, testfall, dokumentation och dashboard-kod. All AI-genererad kod har granskats, anpassats och testats av gruppmedlemmarna innan den inkluderades i projektet.

Mätvärden lagras endast i minnet och försvinner när applikationen startas om. Lösningen använder för närvarande ingen databas. Dashboarden visar endast den senaste mätningen för varje mätområde.

Alla modulen tar emot, validerar och lagrar mätningsvärdena. Inomhustemperatur-modulen säkerställer att temperaturvärdet är giltigt, att enheten är °C, att platsen är "inside" och att negativa temperaturer inte accepteras. Luftfuktighet inomhus modulen säkerställer att luftfuktighetsvärdet är giltigt, att enheten är %, att platsen är "inside" och att värden untanför 0 till 100 inte accepteras.
