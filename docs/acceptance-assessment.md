# Acceptance assessment: Snooker Tournament API

Date: 2026-12-18. This assessment covers KRAV-01 to KRAV-07 in the requirements specification. For each requirement there are acceptance criteria, test cases (precondition, steps, expected result) and an assessment with evidence. The summary at the end answers whether the system can be accepted.

All test data is made up (`@example.com`). The automated tests create their own data and do not depend on the seed data.

## Results at a glance

| Requirement | Result | Comment |
|---|---|---|
| KRAV-01 Register player | Accepted | A player can be registered, and duplicate emails are rejected (upper and lower case count as the same). Note: required fields are not enforced (remark 1). |
| KRAV-02 Show players | Accepted | All players, and a single player by id, can be retrieved. An unknown id returns `404`. |
| KRAV-03 Register for a tournament | Accepted | A registered player can be signed up. An unknown player or tournament returns `404`. |
| KRAV-04 Double registration | Accepted | A second registration of the same player is rejected with `409` and is not saved. |
| KRAV-05 Maximum number of participants | Accepted | The 16th player is accepted and the 17th is rejected with `409`. |
| KRAV-06 Show participants | Accepted | All and only the registered participants are listed, and an empty tournament gives an empty list. Note: an unknown tournament gives `200` and `[]` (remark 2). |
| KRAV-07 Draw | Accepted | A draw is allowed for 8 to 16 players (even number). Fewer than 8 or an odd number gives `409`. Players are shuffled and paired, each once. An unknown tournament gives `404`. Note: repeated draws are not prevented (remark 3). |

## Evidence per requirement

The evidence consists of the names of the automated tests. Four test cases (TC-15, TC-16, TC-19 and TC-22) had no automated test through the API. They were tested manually in Swagger on 2026-12-18 and are marked below.

| Requirement | Test cases | Automated tests (unit and API) |
|---|---|---|
| KRAV-01 | TC-01–04 | API: `CreatePlayer_NewPlayer_ReturnsCreatedAndSaved`, `Create_ExistingPlayer_ReturnsConflict`, `Create_EmailCharachterControl_ReturnsConflict`. Unit: `CreateAsync_SaveNewEmail_ReturnsPlayer`, `CreateAsync_EmailAlreadyExists_ReturnsNull`, `CreateAsync_EmailWithSpace_ReturnsNull`, `CreateAsync_TrimEmailWithSpace_ReturnsTrimmedEmail`, `CreateAsync_ConvertEmailToLower_ReturnsEmailToLower` |
| KRAV-02 | TC-05–07 | API: `GetPlayer_NonExistingPlayerId_ReturnsNotFound`. Unit: `GetAllAsync_MockTwoPlayers_ReturnsList`, `GetByIdAsync_MockPlayerId_ReturnsPlayer`, `GetByIdAsync_MockWithoutExistingId_ReturnsNull` |
| KRAV-03 | TC-08–10 | API: `RegisterPlayer_NewPlayer_ReturnsOk`, `RegisterPlayer_NonExistingPlayer_ReturnsNotFound`, `RegisterPlayer_TournamentNotExists_ReturnsNotFound`. Unit: `RegisterPlayerAsync_MockNewPlayer_ReturnsSuccess`, `RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound`, `RegisterPlayerAsync_NonExistingTournament_ReturnsTournamentNotFound` |
| KRAV-04 | TC-11 | API: `RegisterPlayer_DoubleRegistration_ReturnsConflict`. Unit: `RegisterPlayerAsync_AlreadyRegisteredPlayer_ReturnsAlreadyRegistered` |
| KRAV-05 | TC-12–13 | API: `RegisterPlayer_TournamentFull_ReturnsConflict`. Unit: `RegisterPlayer_TournamentIsFull_ReturnsTournamentFull`, `RegisterPlayer_TournamentNotFull_ReturnsSuccess` |
| KRAV-06 | TC-14–16 | API: `GetPlayers_RegisteredPlayer_ReturnsListWithPlayer`. Unit: `GetPlayersAsync_MockTwoPlayers_ReturnsList`. **Tested manually 2026-12-18:** TC-15 (player 1003 is registered but not signed up and is not in the list) and TC-16 (`200` and `[]`) |
| KRAV-07 | TC-17–22 | API: `DrawMatches_EightPlayers_ReturnsOk`, `DrawMatches_ToFewPlayers_ReturnConflict`. Unit: `DrawMatchesAsync_SevenRegisteredPlayers_ReturnsNotEnoughPlayersForDraw`, `DrawMatchesAsync_UnevenNumberOfPlayers_ReturnsNotAnEvenNumberOfPlayers`, `DrawMatchesAsync_NonExistingTournament_ReturnsTournamentNotFound`, `DrawMatchesAsync_DrawPairs_ReturnsSuccess`, `DrawMatchesAsync_PairsAreDrawn_ReturnsSuccess`, `DrawMatchesAsync_AssignPlayersToMatch_ReturnsSuccess`, `DrawMatchesAsync_AssignMatchesToTournament_ReturnsSuccess`, `DrawMatchesAsync_DrawTwice_ReturnsDifferentPairs`. **Tested manually 2026-12-18:** TC-19 (`409`, "Ojämnt antal spelare.") and TC-22 (`404`) |

## Summary assessment

**The system can be accepted.** All seven requirements are met, and each requirement has evidence in automated tests or in a manual test. None of the known shortcomings breaks anything the requirements specification actually states. They are still weighed into the assessment, because a system with 22 passing test cases may need to be rejected if the shortcomings concern something critical, and here they do not.

Remarks to raise with the client:
1. **Bug 16 (KRAV-01):** first name, last name and email are not required, and a player with an empty first name is saved. A check that the fields are not left empty is recommended, but it is not stated in the requirements: the requirement says that a player must "at least contain" the fields, but not that they must have values, so this is an ambiguity in the requirement (like bug 15) and not a defect against the requirement. The client should decide whether the fields should be mandatory. Severity: low, but it gives poorer data quality.
2. **Bug 13 (KRAV-06):** a tournament that does not exist returns `200` and an empty list instead of `404`. A user may believe that the tournament exists. Severity: medium. The defect is reported in `docs/bug-report.md`.
3. **Bug 15 (KRAV-07):** the requirement does not say that a tournament may only be drawn once. Today it can be drawn several times, and the matches are then saved again. This is an ambiguity in the requirement that the client should decide.

Known limitations outside the requirements: the database has no unique indexes for email or for (tournament, player), so the protection exists only in the service (bugs 3 and 4), and two simultaneous registrations at 15 registered players can give 17 (bug 8, race condition). This is outside the test plan.

---

# Test cases

All test data is made up (`@example.com`). Each test case creates its own data and does not depend on the seed data.

## KRAV-01: Register player

**Acceptance criteria**
1. Two players cannot be registered with the same email address. The attempt returns `409 Conflict` and the second player is not saved. Addresses that differ only in upper and lower case count as the same.
2. A new player is in the list of registered players (`GET api/players`) and can be retrieved by id.
3. It is possible to register a player with first name, last name and email.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-01 | 3 | The email address does not exist among the registered players | `POST api/players` with first name, last name and email | `201 Created`. The response contains an `id`, the same name and the same email. |
| TC-02 | 2 | The player from TC-01 is registered | `GET api/players`, then `GET api/players/{id}` with the id from TC-01 | `200 OK`. The player is in the list and can be retrieved by id. |
| TC-03 | 1 | A player with email X is registered | `POST api/players` with a different name but the same email X | `409 Conflict`. The second player is not saved: `GET api/players` shows only one player with X. |
| TC-04 | 1 | A player with the email `penna@example.com` is registered | `POST api/players` with `Penna@Example.com` | `409 Conflict`. The player is not saved. |

**Comment:** the system does not require the fields to be filled in. A player with an empty first name is saved with `201` (bug 16). The requirement says "at least contain" the fields, but not that they must have values.

---

## KRAV-02: Show players

**Acceptance criteria**
1. It is possible to retrieve all registered players.
2. A registered player can be retrieved by id.
3. If the id does not belong to any registered player, the system responds with `404 Not Found`, and not `200` or `500`.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-05 | 1 | A player created by the test is registered in the database | `GET api/players` | `200 OK`. The response is a list that contains the player created by the test (with id, name and email). |
| TC-06 | 2 | A player created by the test is registered in the database | `GET api/players/{id of the created player}` | `200 OK`. The response contains the player created by the test, with the id that was requested. |
| TC-07 | 3 | There is an id that no player has | `GET api/players/{a non-existing id}` | `404 Not Found`. No player object is returned. |

---

## KRAV-03: Register for a tournament

**Acceptance criteria**
1. A registered player can be signed up for a tournament, and the system responds with `200 OK`.
2. A player who is not registered cannot be signed up for a tournament, and the system responds with `404 Not Found`, not `500`.
3. If an attempt is made to sign up a player for a tournament that does not exist, the system responds with `404 Not Found`, and not `500`.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-08 | 1 | The test has created a player and a tournament | `POST api/tournaments/{id of the created tournament}/registrations` with the player's id in the body | `200 OK`. Afterwards `GET api/tournaments/{id of the created tournament}/players` returns a list that contains the player. |
| TC-09 | 2 | The test has created a tournament. No player has the id sent in the request | `POST api/tournaments/{id of the created tournament}/registrations` with a player id that no player has (for example `999`) in the body | `404 Not Found`, and not `500`. Afterwards `GET api/tournaments/{id}/players` returns an empty list: no registration was saved. |
| TC-10 | 3 | The test has created a player. No tournament has the id sent in the request | `POST api/tournaments/{an id that no tournament has, for example 999}/registrations` with the player's id in the body | `404 Not Found`, and not `500`. That no registration is saved is proven by the unit test `RegisterPlayerAsync_NonExistingTournament_ReturnsTournamentNotFound` (`Verify` with `Times.Never`). |

**Comment:** `GET api/tournaments/{id}/players` for a tournament that does not exist returns `200` with an empty list, not `404` (bug 13, reported in `docs/bug-report.md`, not fixed). The unit test is therefore used as evidence in TC-10.

---

## KRAV-04: Double registration

**Acceptance criteria**
1. If an attempt is made to sign up a player who is already signed up for the same tournament, it is rejected with `409 Conflict`, and not `200` or `500`.
2. The player appears only once in the tournament's participant list after the attempt.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-11 | 1 and 2 | The test has created a player and a tournament, and the player is already signed up for the tournament | `POST api/tournaments/{id of the created tournament}/registrations` with the id of the already registered player in the body | `409 Conflict`. Afterwards `GET api/tournaments/{id}/players` returns a list where the player appears once. |

---

## KRAV-05: Maximum number of participants

**Acceptance criteria**
1. A tournament accepts up to 16 players. Registration number 16 is accepted with `200 OK`.
2. When 16 players are registered, a further registration is rejected with `409 Conflict`, and not `200` or `500`.
3. A rejected registration does not add any player to the tournament's participant list.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-12 | 1 | The test has created a tournament with 15 registered players, and a 16th player who is not registered | `POST api/tournaments/{id}/registrations` with the 16th player's id in the body | `200 OK`. Afterwards `GET api/tournaments/{id}/players` returns a list that contains 16 players. |
| TC-13 | 2 and 3 | The test has created a tournament with 16 registered players, and a 17th player who is not registered | `POST api/tournaments/{id}/registrations` with the 17th player's id in the body | `409 Conflict`. Afterwards `GET api/tournaments/{id}/players` returns a list that contains 16 players and not the 17th. |

**Comment:** the boundary is tested on both sides (15 registered are let in, 16 are rejected). Simultaneous registrations at 15 registered players can give 17 (bug 8, race condition) and are outside the test plan.

---

## KRAV-06: Show participants

**Acceptance criteria**
1. All players who are signed up for a tournament are in the list, and the system responds with `200 OK`.
2. The list does not contain players who are not signed up for the tournament.
3. A tournament without registered players returns an empty list and `200 OK`.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-14 | 1 | The test has created its own tournament and signed up several players for it | `GET api/tournaments/{id}/players` | `200 OK`. The list contains all players that the test signed up. |
| TC-15 | 2 | The test has created its own tournament with at least one registered player, and a player who is registered but not signed up for the tournament | `GET api/tournaments/{id}/players` | `200 OK`. The list contains the registered player but not the one who is not signed up. |
| TC-16 | 3 | The test has created a tournament but no players are signed up | `GET api/tournaments/{id of the created tournament}/players` | `200 OK`. The response is an empty list (`[]`). |

**Comment:** for a tournament that does not exist, `GET api/tournaments/{id}/players` returns `200` with an empty list, where `404` is expected (bug 13, reported, not fixed). KRAV-06 sets no requirement for that case.

---

## KRAV-07: Draw

**Acceptance criteria**
1. A draw is allowed with 8, 10, 12, 14 and 16 registered players, and the system responds with `200 OK`.
2. A draw is rejected when fewer than 8 players are registered: `409 Conflict`, and not `200` or `500`.
3. A draw is rejected when the number of registered players is odd: `409 Conflict`, and not `200` or `500`.
4. The players are paired two by two, each player appears exactly once, and the number of matches is half the number of registered players.
5. The players are shuffled: two draws of the same players do not give the same pairs in the same order.
6. A draw of a tournament that does not exist returns `404 Not Found`, and not `500`.

| TC | Criterion | Precondition | Steps | Expected result |
|---|---|---|---|---|
| TC-17 | 1 | The test has created two tournaments, one with 8 and one with 16 registered players | `POST api/tournaments/{id}/draw`, once per tournament | `200 OK`. The response contains a list of matches (4 and 8 respectively). |
| TC-18 | 2 | The test has created a tournament with 7 registered players | `POST api/tournaments/{id}/draw` | `409 Conflict` with the message that there are not enough players, and not `200` or `500`. No draw was made. |
| TC-19 | 3 | The test has created a tournament with 9 registered players (above the limit of 8, so only the rule about an even number can reject the draw) | `POST api/tournaments/{id}/draw` | `409 Conflict` with the message "Ojämnt antal spelare" ("Odd number of players"), and not `200` or `500`. No draw was made. |
| TC-20 | 4 | The test has created a tournament with 8 registered players | `POST api/tournaments/{id}/draw` | `200 OK`. The response contains 4 matches (half of 8). Each of the 8 players appears exactly once among the matches. No match has the same player on both sides. |
| TC-21 | 5 | The test has created a tournament with 16 registered players | `POST api/tournaments/{id}/draw` is made twice against the same tournament | `200 OK` both times. The two responses are not equal: the list of pairs (`Player1Id`, `Player2Id`) in the same order differs between the first and the second draw. The test asserts no specific pairs in advance, because randomness would otherwise make it unstable (flaky). The risk that two shuffled draws of 16 players are equal is negligible. |
| TC-22 | 6 | No tournament has the id sent in the request (for example `999`) | `POST api/tournaments/{an id that no tournament has}/draw` | `404 Not Found` with the message "Turneringen finns inte." ("The tournament does not exist."), and not `500`. |

**Comment (KRAV-07):** the requirement says nothing about drawing the same tournament twice. Today it is possible, and the matches are then saved again (bugs 5 and 15, an open question for the client). TC-21 assumes it. The pairing rules (TC-20, TC-21) are proven at unit level and not through an API test: see the evidence table.