#!/bin/bash

REGISTRY=192.168.111.43:5000

docker tag device-warden-srv $REGISTRY/device-warden-srv:latest
docker tag device-warden-ui $REGISTRY/device-warden-ui:latest

docker push $REGISTRY/device-warden-srv:latest
docker push $REGISTRY/device-warden-ui:latest
