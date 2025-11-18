#!/bin/bash

psql -h localhost -U postgres -c 'DROP DATABASE "device-warden";'
psql -h localhost -U postgres -c 'CREATE DATABASE "device-warden";'
psql -h localhost -U postgres -d device-warden -f sql/users.sql;
psql -h localhost -U postgres -c 'ALTER DATABASE "device-warden" OWNER TO superuser;'

psql -U superuser -d device-warden -f sql/tables.sql
psql -U superuser -d device-warden -f sql/data.sql
