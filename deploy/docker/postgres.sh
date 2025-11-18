#!/bin/bash

docker run -d \
--restart always \
--name postgres \
-e POSTGRES_PASSWORD=yourStrongPassword \
-v /path/to/pg-data:/var/lib/postgresql/data \
-v /path/to/install-sql-scripts:/SQL \
--network host \
postgres:17.2-alpine3.21
