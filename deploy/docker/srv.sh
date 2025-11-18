#!/bin/bash

docker run -itd \
--name srv \
-p 5000:8080 \
-v /path/to/private.pem:/home/private.pem \
-v /path/to/public.pem:/home/public.pem \
device-warden-srv -e "ConnectionStrings:DB_CONNECTION"="Host=postgres;Port=5432;Database=device-warden;Username=superuser;Password=SuperPass123;Trust Server Certificate=false;" \
-e "KEYCLOAK:METADATA_ADDRESS"="http://192.168.0.42:8080/realms/vs/.well-known/openid-configuration" \
-e "KEYCLOAK:VALID_ISSUER"="http://192.168.0.42:8080/realms/vs" \
-e "KEYCLOAK:AUDIENCE"="device-warden" \
-e "KEYCLOAK:DOCKER_RELAM_URL"="http://host.docker.internal:8080/realms/vs" \
-e "CERTIFICATES:PRIVATE_KEY"="/path/to/private.pem" \
-e "CERTIFICATES:PUBLIC_KEY"="/path/to/public.pem"

