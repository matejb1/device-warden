#!/bin/bash

docker run -d \
-p 8080:8080 \
--name keycloak \
-e KEYCLOAK_ADMIN=admin \
-e KEYCLOAK_ADMIN_PASSWORD=admin \
-v /home/<user>/keycloak:/opt/keycloak/data \
--restart always \
quay.io/keycloak/keycloak:26.1.2 start-dev
