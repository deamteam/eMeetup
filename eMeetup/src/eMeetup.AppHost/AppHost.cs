using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var keycloak = builder.AddKeycloak("keycloak", 6001)
    .WithDataVolume("keycloak-data")
    .WithExternalHttpEndpoints()
    .WithArgs("--features", "account-api");

#pragma warning disable ASPIRECERTIFICATES001
var redis = builder.AddRedis("redis", 6379)
    .WithoutHttpsCertificate();
#pragma warning restore ASPIRECERTIFICATES001

var seq = builder.AddSeq("seq", 5341)
                 .ExcludeFromManifest()
                 .WithLifetime(ContainerLifetime.Persistent)
                 .WithEnvironment("ACCEPT_EULA", "Y")
                 .WithDataVolume();

var username = builder.AddParameter("username", "postgres", publishValueAsDefault: false, secret: true);
var password = builder.AddParameter("password", "postgres", publishValueAsDefault: false, secret: true);

var postgres = builder.AddPostgres(name: "postgres", userName: username, password: password, port: 5435)
    .WithImage("postgis/postgis")
    .WithImageTag("latest")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume(isReadOnly: false)
    .WithPgWeb();

var meetupDb = postgres.AddDatabase("meetupDb");

var migrationService = builder.AddDotnetProject(
        "migrations",
        @"..\..\tools\MigrationService\MigrationService.csproj")
    .WithReference(meetupDb)
    .WaitFor(postgres);

builder
    .AddDotnetProject(
        "api",
        @"..\API\eMeetup.Api\eMeetup.Api.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithReference(seq)
    .WaitFor(seq)
    .WithExternalHttpEndpoints()
    .WithReference(meetupDb)
    .WaitForCompletion(migrationService)
    .WithReference(keycloak);

//Для локальной оркестрации (то, что вы делаете сейчас) AddDotnetProject с путём — это правильно и современно. Если позже понадобится aspire publish, либо переключитесь на AddProject<T
//>
// с 
//ProjectReference
//, либо добавьте PublishAsDockerFile().

builder.Build().Run();
