-- Dev/QA Seed Data (idempotent)
-- Tạo tài khoản test chuẩn cho QA/Sprint Review.

INSERT INTO "user" (
    "id", "username", "password", "character", "lock", "role", "ban",
    "online", "vnd", "tongnap", "diemtichnap", "sv_port", "logout_time", "last_ip", "is_login"
)
VALUES
    (90001, 'qa_admin', 'qa_admin_123', 0, 0, 1, 0, 0, 1000000, 1000000, 0, 14445, 0, '127.0.0.1', 0),
    (90002, 'qa_player1', 'qa_player_123', 0, 0, 0, 0, 0, 50000, 0, 0, 14445, 0, '127.0.0.1', 0)
ON CONFLICT ("id") DO NOTHING;

SELECT setval(pg_get_serial_sequence('"user"', 'id'), COALESCE((SELECT MAX("id") FROM "user"), 1));
