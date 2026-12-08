#!/bin/sh
set -eu

if [ -f /pg_converted/nro_acc2.pg.sql ]; then
  echo "Loading nro_acc2.pg.sql into nro_9sao_acc..."
  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "nro_9sao_acc" -f /pg_converted/nro_acc2.pg.sql
fi

if [ -f /pg_converted/nro_data2.pg.sql ]; then
  echo "Loading nro_data2.pg.sql into nro_9sao_data..."
  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "nro_9sao_data" -f /pg_converted/nro_data2.pg.sql
fi
