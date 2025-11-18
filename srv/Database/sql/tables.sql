CREATE TABLE device_type (
  id SERIAL PRIMARY KEY,
  name VARCHAR NOT NULL
);

CREATE TABLE os (
  id SERIAL PRIMARY KEY,
  name VARCHAR NOT NULL
);

CREATE TABLE driver (
  id SERIAL PRIMARY KEY,
  name VARCHAR NOT NULL,
  url VARCHAR NOT NULL
);

CREATE TABLE application_type (
  id SERIAL PRIMARY KEY,
  name VARCHAR NOT NULL
);

CREATE TABLE credential (
  id SERIAL PRIMARY KEY,
  username VARCHAR NOT NULL,
  password VARCHAR NOT NULL
);

CREATE TABLE remote_protocol (
  id SERIAL PRIMARY KEY,
  name VARCHAR NOT NULL,
  port INT NOT NULL
);

CREATE TABLE device (
  id SERIAL PRIMARY KEY,
  hostname VARCHAR NOT NULL,
  ip VARCHAR,
  is_serial BOOLEAN  NOT NULL,
  specification TEXT,
  description TEXT,
  id_device_type INT NOT NULL,
  id_os INT NOT NULL,
  FOREIGN KEY (id_device_type) REFERENCES device_type(id),
  FOREIGN KEY (id_os) REFERENCES os(id)
);

CREATE TABLE device_application_type (
    id SERIAL,
    id_device INT NOT NULL,
    id_application_type INT NOT NULL,
    name VARCHAR NOT NULL,
    url VARCHAR,
    username VARCHAR,
    password VARCHAR,
    PRIMARY KEY (id, id_device, id_application_type),
    FOREIGN KEY (id_device) REFERENCES device(id) ON DELETE CASCADE,
    FOREIGN KEY (id_application_type) REFERENCES application_type(id)
);

CREATE TABLE device_remote_protocol (
    id SERIAL,
    id_device INT NOT NULL,
    id_remote_protocol INT NOT NULL,
    username VARCHAR,
    password VARCHAR,
    PRIMARY KEY (id, id_device, id_remote_protocol),
    FOREIGN KEY (id_device) REFERENCES device(id) ON DELETE CASCADE,
    FOREIGN KEY (id_remote_protocol) REFERENCES remote_protocol(id)
);
