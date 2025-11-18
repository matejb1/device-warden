#!/bin/sh

config="/usr/share/nginx/html/config.json"
tmp="/usr/share/nginx/html/tmp.json"

keys=$(cat $config | jq -r 'keys[]')

for key in $keys; do
    value=$(eval echo \$$key)
    if [[ -n "$value" ]]; then
      cat $config | jq --arg key "$key" --arg value "$value" '.[$key]= $value' > $tmp
      mv $tmp $config
    fi
done


