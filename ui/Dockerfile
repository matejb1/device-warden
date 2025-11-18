FROM node:22.12-alpine AS build
WORKDIR /app
COPY . ./
RUN npm install && \
    npm run build

FROM nginx:1.27.4-alpine-slim AS final
COPY --from=build /app/dist/ui/browser /usr/share/nginx/html
COPY entrypoint.sh /usr/local/bin/entrypoint.sh
COPY nginx.conf /etc/nginx/nginx.conf
RUN apk add jq && \
    chmod +x /usr/local/bin/entrypoint.sh
CMD /usr/local/bin/entrypoint.sh && nginx -g 'daemon off;' # Run server
EXPOSE 80
