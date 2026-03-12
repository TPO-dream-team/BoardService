CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'boardservice') THEN
        CREATE SCHEMA boardservice;
    END IF;
END $EF$;

CREATE TABLE boardservice.board (
    id uuid NOT NULL,
    expiry_date date NOT NULL,
    user_id uuid NOT NULL,
    mountain_id uuid NOT NULL,
    tour_time integer NOT NULL,
    difficulty integer NOT NULL,
    CONSTRAINT "PK_board" PRIMARY KEY (id),
    CONSTRAINT ck_board_difficulty_range CHECK (difficulty BETWEEN 1 AND 5),
    CONSTRAINT ck_board_tour_time_positive CHECK (tour_time > 0)
);

CREATE TABLE boardservice.board_chat (
    id uuid NOT NULL,
    user_id uuid NOT NULL,
    board_id uuid NOT NULL,
    message text,
    timestamp timestamp without time zone NOT NULL,
    CONSTRAINT "PK_board_chat" PRIMARY KEY (id),
    CONSTRAINT "FK_board_chat_board_board_id" FOREIGN KEY (board_id) REFERENCES boardservice.board (id) ON DELETE CASCADE
);

CREATE INDEX "IX_board_chat_board_id" ON boardservice.board_chat (board_id);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260311215951_InitialCreate', '10.0.4');

COMMIT;

