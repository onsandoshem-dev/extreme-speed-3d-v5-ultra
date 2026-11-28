# EXTREME SPEED 3D — Phase 5

## Included
- Improved AI racers with lane selection, nearby-opponent avoidance, variable lane changes and mild catch-up balancing.
- Race-wide AI difficulty director.
- Global leaderboard client adapter with local offline score history.
- HTTPS score submission adapter. Scores are saved locally first; if the service is unavailable, local records remain intact.
- Multiplayer foundation state indicating that online matchmaking needs a deployed real-time server.
- Race result screen reports whether a score was saved locally or submitted online.

## Important multiplayer distinction
This package does **not** claim to provide live player-vs-player networking or a public global leaderboard server. It prepares the client integration point. A deployed backend is required for public leaderboard data, identity/authentication, validation and real-time matchmaking. No server URL or credentials are fabricated or embedded.

## Configure leaderboard endpoint
After deploying a compatible HTTPS backend, configure the game at runtime from a future settings screen or call:

`GlobalLeaderboard.Instance.Configure("PlayerName", "https://your-domain.example/api/leaderboard");`

The client posts JSON to `POST {baseUrl}/scores` with:
- `playerName`
- `carName`
- `raceTime`
- `finishPosition`
- `score`
- `createdUtc`

Expected response: any successful 2xx response. The current client keeps the best 20 local scores in PlayerPrefs. A production backend should authenticate players, validate times and positions server-side, rate-limit submissions and return sanitized leaderboard records.

## Build
1. Install the Unity Editor version shown in `ProjectSettings/ProjectVersion.txt` using Unity Hub.
2. For Android, include Android Build Support, Android SDK & NDK Tools and OpenJDK.
3. Run `BUILD_ALL.bat` from this project root.
4. Build outputs are written to `Builds/Windows` and `Builds/Android`.

## Testing status
Source-level checks and archive validation only. Unity Editor compilation, Windows execution, Android device testing, online backend integration and live multiplayer tests must still be performed on a machine with Unity and the required backend.
