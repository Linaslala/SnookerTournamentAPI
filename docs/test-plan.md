# Test Plan: Snooker Tournament API

## 1. Purpose and scope

**Purpose:** To verify that the system meets the requirements, that errors do not crash the application, 
and that valid input gives the expected result.

**Scope:** The Snooker Tournament API and requirements KRAV-01 to KRAV-07: 
registering and viewing players, 
registering players for a tournament, 
preventing double registration, 
a maximum of 16 players, 
listing participants and drawing matches. 
Both existing and new functionality is tested.

**Out of scope:**
- Frontend
- Simultaneous registrations
- The response when listing players for a tournament that does not exist (known bug, reported but not fixed)
- Whether a tournament can be drawn twice (open question about the requirement)
- Whether first name, last name and email are mandatory (not stated in the requirements)

## 2. Test objects

- PlayerService
- TournamentService
- PlayersController
- TournamentsController
- Repositories and ApplicationDbContext (tested indirectly by the integration tests)

## 3. Test levels

**Unit tests:** Test the logic in the services. The repositories are mocked with Moq and return made-up test data. 
The tests are fast, need no database and are easy to debug with breakpoints.

**Integration tests:** HttpClient sends a request to the API, which is started with WebApplicationFactory. 
The request goes through the controller, service and repository to a test database. Only the database is replaced. 
These tests can find problems between the layers that unit tests cannot see.

**Manual tests:** four test cases without an automated API test were tested manually in Swagger. They are recorded in `docs/acceptance-assessment.md`.

## 4. Test environment

- Operating system: Microsoft Windows 11 Pro
- .NET version: .NET 8.0
- Database server: SQL Server 17.0.1165.4 (localhost)
- Address for manual testing: http://localhost:5233
- Test framework: xUnit 2.5.3
- Mocking: Moq 4.21.0
- Integration testing: WebApplicationFactory (Microsoft.AspNetCore.Mvc.Testing 8.0.34)
- Test database: SnookerMatchDb_Test, separate from SnookerMatchDb

SQL Server was chosen instead of SQLite so that the test database behaves like the real one. 
For example, the two handle upper and lower case differently.

## 5. Test cases

| Requirement | Test case | Test | Expected result |
|---|---|---|---|
| KRAV-01 | Email already exists | CreateAsync_EmailAlreadyExists_ReturnsNull | null, player is not saved |
| KRAV-01 | New email | CreateAsync_SaveNewEmail_ReturnsPlayer | Player is saved and returned |
| KRAV-01 | Duplicate email (API) | Create_ExistingPlayer_ReturnsConflict | 409 Conflict |
| KRAV-02 | Get all players | GetAllAsync_MockTwoPlayers_ReturnsList | List with both players |
| KRAV-02 | Get one player by Id | GetByIdAsync_MockPlayerId_ReturnsPlayer | The correct player |
| KRAV-02 | Id does not exist (API) | GetPlayer_NonExistingPlayerId_ReturnsNotFound | 404 Not Found |
| KRAV-03 | Registered player signs up | RegisterPlayerAsync_MockNewPlayer_ReturnsSuccess | Success |
| KRAV-03 | Player does not exist | RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound | PlayerNotFound |
| KRAV-03 | Player does not exist (API) | RegisterPlayer_NonExistingPlayer_ReturnsNotFound | 404 Not Found |
| KRAV-04 | Player already signed up | RegisterPlayerAsync_AlreadyRegisteredPlayer_ReturnsAlreadyRegistered | AlreadyRegistered |
| KRAV-04 | Double registration (API) | RegisterPlayer_DoubleRegistration_ReturnsConflict | 409 Conflict |
| KRAV-05 | 0 or 15 players registered | RegisterPlayer_TournamentNotFull_ReturnsSuccess | Success |
| KRAV-05 | 16 players registered | RegisterPlayer_TournamentIsFull_ReturnsTournamentFull | TournamentFull |
| KRAV-05 | Full tournament (API) | RegisterPlayer_TournamentFull_ReturnsConflict | 409 Conflict |
| KRAV-06 | Get participants | GetPlayersAsync_MockTwoPlayers_ReturnsList | List with both players |
| KRAV-06 | Registered player is listed (API) | GetPlayers_RegisteredPlayer_ReturnsListWithPlayer | The player is in the list |
| KRAV-07 | 8, 10, 12, 14 or 16 players | DrawMatchesAsync_DrawPairs_ReturnsSuccess | Success |
| KRAV-07 | 7 players | DrawMatchesAsync_SevenRegisteredPlayers_ReturnsNotEnoughPlayersForDraw | Draw is rejected |
| KRAV-07 | 9, 11, 13 or 15 players | DrawMatchesAsync_UnevenNumberOfPlayers_ReturnsNotAnEvenNumberOfPlayers | Draw is rejected |
| KRAV-07 | Each player appears once | DrawMatchesAsync_AssignPlayersToMatch_ReturnsSuccess | No player is missing or repeated |
| KRAV-07 | Random draw | DrawMatchesAsync_DrawTwice_ReturnsDifferentPairs | Two draws give different pairs |
| KRAV-07 | Eight players (API) | DrawMatches_EightPlayers_ReturnsOk | 200 OK |
| KRAV-07 | Too few players (API) | DrawMatches_ToFewPlayers_ReturnConflict | 409 Conflict |

This table lists the main automated tests per requirement. The full test cases, with preconditions and steps, and all test names are in `docs/acceptance-assessment.md`.

## 6. Test data

The unit tests use made-up data from mocked repositories. The integration tests create their own data in a separate test database, 
which is deleted after the test run. They belong to the same test collection so that they do not interfere with each other. 
The tests follow the FIRST principles.

## 7. Risks

| Risk | Consequence | How it is handled |
|---|---|---|
| Players cannot be registered | Nobody can sign up and no draw can be made | Unit tests of PlayerService and integration tests of POST /api/players |
| A business rule has been forgotten | A requirement is not met even though all tests pass | The acceptance assessment goes through KRAV-01 to KRAV-07 one by one |
| Overposting: the client sends an Id | The API responds with 500 | Known bug, not fixed. Could be solved with a DTO |
| Two registrations at exactly the same time | A tournament could get 17 players, which breaks KRAV-05 (race condition) | Not tested, found by reading the code |

## 8. Acceptance criteria

The system is approved when:
- all requirements KRAV-01 to KRAV-07 are assessed as accepted
- all unit tests and integration tests pass
- no known blocking bugs remain