CREATE ROLE fifteen_dev LOGIN;
CREATE DATABASE fifteen_ado OWNER fifteen_dev;

\connect fifteen_ado fifteen_dev
\i /opt/fifteen/fifteen-empty.sql

\connect postgres fifteen_admin
CREATE DATABASE fifteen_ef OWNER fifteen_dev TEMPLATE fifteen_ado;
CREATE DATABASE fifteen_server OWNER fifteen_dev TEMPLATE fifteen_ado;
CREATE DATABASE fifteen_ado_test OWNER fifteen_dev TEMPLATE fifteen_ado;
CREATE DATABASE fifteen_ef_test OWNER fifteen_dev TEMPLATE fifteen_ado;
CREATE DATABASE fifteen_server_test OWNER fifteen_dev TEMPLATE fifteen_ado;
