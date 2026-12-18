# GET api/tournaments/{id}/players returns 200 OK with an empty list [] for a tournament that does not exist, should return 404

## Description
When the server receives a request for the list of players in a tournament that does not exist, 
it returns an empty list instead of saying that the tournament does not exist. 
This can lead the client to believe that the tournament exists and that the empty list means there are no registrations yet.

## Preconditions
- The API is running
- The database is `SnookerMatchDb`
- There is no tournament with id `999` in the database

## Steps to reproduce
1. Start the application
2. Open the file `SnookerTournamentAPI.http`
3. Send `GET {{SnookerTournamentAPI_HostAddress}}/api/tournaments/999/players/`
4. Check the status code and the body in the response window

## Expected result
`404 Not Found`, body: `Turneringen finns inte.`

## Actual result
`200 OK`, body: `[]`

## Frequency
Always.

## System information
- Operating system: Microsoft Windows 11 Pro
- .NET version: .NET 8.0
- Database server: SQL Server 17.0.1165.4 (localhost)
- Address: `http://localhost:5233`

## Assessment
- **Severity: Medium.** Nothing crashes and no data is saved incorrectly, but the API gives a misleading response: 
a tournament that does not exist appears to exist with no registered players.
- **Priority: High.** This is a small bug that is easy to fix, 
and it has real consequences for a user who believes that a tournament exists when it does not.