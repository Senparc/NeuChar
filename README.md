<img src="https://sdk.weixin.senparc.com/images/senparc-logo-500.jpg" />

# NeuChar

Senparc.NeuChar is a cross-platform interaction standard for message platforms. It
allows one message and application model to be shared across multiple platforms.
The Chinese documentation is preserved in [README.cn.md](README.cn.md).

[![Build status](https://mysenparc.visualstudio.com/Senparc%20SDK/_apis/build/status/NeuChar/Senparc.NeuCHar-%20CI)](https://mysenparc.visualstudio.com/Senparc%20SDK/_build/latest?definitionId=14)
[![NuGet](https://img.shields.io/nuget/dt/Senparc.NeuChar.svg)](https://www.nuget.org/packages/Senparc.NeuChar)
[![license](https://img.shields.io/github/license/Senparc/NeuChar.svg)](http://www.apache.org/licenses/LICENSE-2.0)

| Package | Assembly | NuGet | Supported targets |
|---------|----------|-------|-------------------|
| NeuChar | Senparc.NeuChar.dll | [NuGet](https://www.nuget.org/packages/Senparc.NeuChar) | .NET Framework 4.6.2, .NET Standard 2.0/2.1, .NET 10 |
| NeuChar.App | Senparc.NeuChar.App.dll | [NuGet](https://www.nuget.org/packages/Senparc.NeuChar.App) | .NET Framework 4.6.2, .NET Standard 2.0/2.1, .NET 10 |
| NeuChar.AspNet | Senparc.NeuChar.AspNet.dll | [NuGet](https://www.nuget.org/packages/Senparc.NeuChar.AspNet) | .NET Framework 4.6.2, .NET Standard 2.0/2.1, .NET 10 |

## JSON and Native AOT compatibility

The net10.0 asset uses `System.Text.Json` and does not depend on Newtonsoft.Json.
Use `JsonSerializerContext`/`JsonTypeInfo` overloads in Native AOT applications.
The .NET Standard assets retain the legacy Newtonsoft.Json compatibility surface
for existing applications and compiled callers.

Message context cache serialization preserves runtime request and response message
types, including derived message fields. Legacy cache payloads remain readable.
Unknown runtime types must be registered with source-generated metadata or restored
through an explicit application converter; arbitrary type activation is intentionally
not supported.

## Installation

```powershell
PM> Install-Package Senparc.NeuChar
```

## NuGet publishing

The [GitHub Actions workflow](.github/workflows/nuget-publish.yml) builds on pushes
and pull requests to `master`, runs the existing `CO2NET4Migration` tests on
.NET 8 and independent core release tests on .NET 10, and packs all three
NeuChar packages. The package IDs, versions, framework assemblies, symbols and
downloaded artifact checksums are checked before publishing.

The full .NET 10 WeiXin integration tests depend on newer WeiXin packages that
must be published after NeuChar. They are intentionally not part of this release
gate. Once those packages are available, restore and run the complete
`Senparc.NeuChar.Tests` project for both target frameworks. Test results and
packages are retained as artifacts.

Before enabling OIDC publishing:

1. Configure a [nuget.org trusted publishing policy](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
   for the account or organization owning the packages: repository owner
   `Senparc`, repository `NeuChar`, workflow file `nuget-publish.yml`, and
   environment `nuget-publish`. Its scopes must permit publishing
   `Senparc.NeuChar`, `Senparc.NeuChar.App`, and `Senparc.NeuChar.AspNet`.
2. Create the GitHub environment `nuget-publish`, restrict deployments to
   `master` and add approvals as appropriate, and set the `NUGET_USER` secret to
   the nuget.org username (not email address).
3. Disable the Azure DevOps NuGet push or its automatic trigger to avoid
   concurrent publishers. Revoke its long-lived API key after confirming that
   a manual GitHub publish succeeds.

Publishing is disabled by default. Run the workflow manually on `master` and
select `publish`, or set the repository variable `ENABLE_GITHUB_NUGET_PUBLISH`
to `true` to publish on pushes to `master`. Publishing uses short-lived OIDC
credentials, skips existing versions, and retains per-package logs and a summary.
Symbol packages are retained as artifacts and handled by `dotnet nuget push` as
in the Azure DevOps pipeline.

## Online SaaS integration

NeuChar-based services are available at <https://www.neuchar.com>.

## Request message types

| Message type | WeChat Official Account | DingTalk | QQ Official Account | Toutiao | Facebook |
|--------------|-------------------------|----------|---------------------|---------|----------|
| Text | Y | Y | Y | - | Y |
| Location | Y | N | Y | - | - |
| Image | Y | Y | - | - | Y |
| Voice | Y | Y | N | - | - |
| Video | Y | N | N | - | - |
| Link | Y | Y | N | - | - |
| ShortVideo | Y | N | N | - | - |
| Event | Y | N | Y | - | - |
| File | Y | Y | N | - | - |
| OA | N | Y | N | - | - |

`Y` means supported, `N` means unsupported, and `-` means not yet confirmed.
