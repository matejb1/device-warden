DROP USER IF EXISTS superuser;
CREATE USER superuser WITH PASSWORD 'SuperPass123';
GRANT ALL PRIVILEGES ON DATABASE "device-warden" TO superuser;
