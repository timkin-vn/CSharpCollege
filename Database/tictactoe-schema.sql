-- Схема БД для "9. Game DB / Tic-Tac-ToeBD" (группа 24.3.24.4, база TicTacToe).
-- Репозиторий выполняет UPDATE Games ... WHERE Id = 1 без кавычек,
-- поэтому имена в нижнем регистре, а строка с Id = 1 должна существовать.

SET client_min_messages = warning;

CREATE TABLE IF NOT EXISTS games (
    id         integer PRIMARY KEY,
    boardstate varchar(9) NOT NULL DEFAULT '         ',
    isxturn    boolean    NOT NULL DEFAULT true
);

INSERT INTO games (id, boardstate, isxturn)
VALUES (1, '         ', true)
ON CONFLICT (id) DO NOTHING;
