# VersionOne .NET SDK
The .NET SDK provides access to the Core API without concern for the underlying RESTful API or the HTTP/XML plumbing. Through the SDK, developers can query for simple or complex sets of information, update the information, and execute system-defined operations. The SDK is best suited for course-grained and bulk access.

## How to get the library as a precompiled package

_Do this if you only want to use the functionality, but are not interested in compiling from source or in contributing code to the project._

Use the NuGet package manager from Visual Studio or nuget.exe. Search for `VersionOne.SDK.APIClient` to find the precompiled package. Packages installed via NuGet have been tested by VersionOne against the product release version specified in the description of the package. You can learn more about NuGet here: [http://docs.nuget.org/docs/start-here/overview](http://docs.nuget.org/docs/start-here/overview).

## How to obtain the source code

_You should obtain the source code if you:_

1. Want to compile it yourself, perhaps to the better understand it or debug it.
2. Would like to contribute code to the project to improve it.

You can obtain it in two ways:

### How to download the source code as a zip file from GitHub

_Do this if you are not planning to contribute code back to the project._

1. Navigate to [http://github.com/versionone/VersionOne.SDK.NET.APIClient](http://github.com/versionone/VersionOne.SDK.NET.APIClient).
2. Click the ZIP button near the top. This downloads all the code as a single zip file.

### How to clone the source code repository from GitHub

_Do this if you want to contribute code to the project._

1. Install _Git for Windows_ from [http://msysgit.github.com/](http://msysgit.github.com/).
2. Run Git Bash from the start menu
3. Type `git clone git@github.com:versionone/VersionOne.SDK.NET.APIClient.git`

## How to build the library from source

The library targets .NET Framework 4.7.1, .NET Standard 2.0 and .NET 11. Building every target needs the
[.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (included with Visual Studio 2026); it builds the
.NET Framework target on any operating system, from NuGet reference assemblies.

    dotnet build APIClient -c Release

Packages are restored automatically on build. To produce the NuGet package, pass the release version:

    dotnet pack APIClient -c Release -p:Version=X.Y.Z

## How to upgrade NuGet packages

Dependencies are `PackageReference` items in each project file. Change them with the `dotnet` CLI, for example
`dotnet add APIClient package Newtonsoft.Json --version 13.0.3`, and list outdated or vulnerable ones with
`dotnet list package --outdated` or `dotnet list package --vulnerable`.

## How to run the unit tests

VersionOne.SDK.APIClient.Tests run without a VersionOne installation, on .NET 11 on any operating system and on
.NET Framework 4.7.1 on Windows:

    dotnet test APIClient.Tests -f net11.0
    dotnet test APIClient.Tests -f net471

They also run from Visual Studio's Test Explorer.

## How to run the integration tests

The integration, legacy integration and documentation test projects run against a live instance and create and change
data there, so point them at a test instance, never production. They target .NET 11 and .NET Framework 4.7.1 like the
unit tests.

The `V1_URL` and `V1_ACCESS_TOKEN` environment variables set the instance and access token; without them, the tests use
`V1Url` and `V1AccessToken` from each project's `App.config`, which point at the shared `v1sdktesting` instance.
Username and password, and everything the obsolete `EnvironmentContext` API reads, come from `App.config` only.

    dotnet test APIClient.IntegrationTests -f net11.0
    dotnet test APIClient.LegacyIntegrationTests -f net11.0
    dotnet test APIClient.DocumentationTests -f net11.0

## How to run the examples

`Examples` runs every example in turn and `Example/GettingStarted` walks through querying and updating with the SDK.
Both create or change data, take the instance and access token from `V1_URL` and `V1_ACCESS_TOKEN`, and run on
.NET 11 or .NET Framework 4.7.1:

    dotnet run --project Examples -f net11.0
    dotnet run --project Example/GettingStarted/src -f net11.0

Some examples expect data from the instance they were written against (such as `Scope:1015`) and fail elsewhere.

## Getting Help
While we strive to make the SDK as easy to use as possible, you may still occasionally need some help, and there are a few different ways you can get it:  

- [Code Samples](https://community.versionone.com/Developers/Developer-Library/Sample_Code): A growing list of recipes for working with the VersionOne API. Check here first to see if an answer already exists.  
- [StackOverflow](http://stackoverflow.com/questions/tagged/versionone): For asking question of the VersionOne Developer Community.  
- [Support](): Our support team is well versed in the VersionOne API, including accessing it via the SDK.  
- [Professional Services](https://digital.ai/product-consulting-and-implementation/professional-services/): A paid support offering, this team provides API training, development pairing, and complete custom development services.  