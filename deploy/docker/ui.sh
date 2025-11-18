#!/bin/bash

docker run -itd \
--name ui \
-p 4200:80 \
-e API_URL="http://192.168.0.42:5000/api" \
-e KEYCLOAK_LOGIN_URL="http://192.168.0.42:8080/realms/vs/protocol/openid-connect/token" \
device-warden-ui
