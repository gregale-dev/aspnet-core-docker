# ASP.NET Core .NET 10 on Gregale

A stateless minimal API with a Linux/amd64 Dockerfile and a `/ready` application route. No database or secrets needed.

```sh
docker build --platform linux/amd64 -t aspnet-greeting .
docker run --rm -p 8080:8080 -e PORT=8080 aspnet-greeting
```

`curl -fsS http://localhost:8080/greet/world` should return `{"message":"Hello, world!"}`. To deploy, sign in and run `gregale deploy --path . --name aspnet-greeting` with a fresh app name.
