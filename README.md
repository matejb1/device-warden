# Device warden

Device Warden is an application designed to store and manage information about various devices. It is especially useful when working with a large number of computers and other equipment such as IP cameras, PLCs, IoT devices, servers, laptops, and desktops.

The goal of the app is to make maintenance easier by keeping all essential details in one place — for example:

* which device has which IP address,
* how to log into it,
* what access protocols it uses,
* its specifications,
* comments about whether it works correctly or if there are any issues,
* and which applications run on specific devices (including their own separate login credentials such as different usernames, passwords, or ports).

The project uses .NET, Angular, PostgreSQL, and Keycloak. It functions as a kind of password/device manager, although it is not fully finished. It’s a personal project created out of passion for programming; some parts currently act as mock implementations and would be properly developed later.

The version available here is an older one — newer versions are stored in my private self-hosted repository (not on GitHub).

## Tools
- SRV: **Dotnet 9.0**
- DB: **Postgres 17.2**
- Swagger url: [http://localhost:5000/swagger](http://localhost:5000/swagger)
- UI: Angular 19.1.3, Node: v22.12.0, NPM: 10.9.0
- UI url: [http://localhost:4200](http://localhost:4200)

### Database Docker setup

```bash
docker run -d \
--restart always \
--name postgres \
-e POSTGRES_PASSWORD=yourStrongPassword \
-v /path/to/pg-data:/var/lib/postgresql/data \
-v /path/to/install-sql-scripts:/SQL \
--network host \
postgres:17.2-alpine3.21

# Shell into container
docker exec -it postgres bash 

# Go to SQL folder
cd /SQL 

# Run migration 
./install.sh 
```