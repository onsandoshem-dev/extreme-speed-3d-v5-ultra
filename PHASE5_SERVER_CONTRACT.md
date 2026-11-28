# Phase 5 backend contract (implementation required on a server)

Base URL must be HTTPS. Suggested endpoints:

- `POST /scores` — authenticated score submission. Validate player identity, race duration, event, finish position and anti-cheat constraints server-side.
- `GET /scores?limit=20` — return public leaderboard rows sorted by server-validated score.
- `POST /sessions` — create matchmaking session.
- `POST /sessions/{id}/join` — join a session.
- `GET /sessions/{id}` — session state / participant roster.
- WebSocket `/sessions/{id}/realtime` — authoritative race-state exchange or relay.

Do not trust client-reported results as authoritative. Use server-issued session IDs, authenticated accounts, rate limits and replay/telemetry validation. Live multiplayer requires synchronized simulation, latency handling, reconnects and authoritative or server-validated race outcomes; none of these are supplied by the Unity client package alone.
