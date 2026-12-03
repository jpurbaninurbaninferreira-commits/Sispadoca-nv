-- Banco SQLite do SisPadoca.
-- O programa cria o arquivo sispadoca.db e esta tabela sozinho na primeira vez que abre.
CREATE TABLE IF NOT EXISTS clientes (
  cpf       TEXT PRIMARY KEY,   -- 11 dígitos, só números
  nome      TEXT NOT NULL,
  sexo      TEXT,
  data_nasc TEXT,               -- formato AAAA-MM-DD
  celular   TEXT NOT NULL,
  email     TEXT NOT NULL,
  cep       TEXT NOT NULL,
  cidade    TEXT,
  estado    TEXT
);
