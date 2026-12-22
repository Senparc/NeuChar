<img src="https://sdk.weixin.senparc.com/images/senparc-logo-500.jpg" />

# NeuChar

Senparc.NeuChar 跨平台信息交互标准。使用 NeuChar 标准可以跨平台兼容不同平台的交互信息设置，一次设置，多平台共享。

[![Build status](https://mysenparc.visualstudio.com/Senparc%20SDK/_apis/build/status/NeuChar/Senparc.NeuCHar-%20CI)](https://mysenparc.visualstudio.com/Senparc%20SDK/_build/latest?definitionId=14)
[![NuGet](https://img.shields.io/nuget/dt/Senparc.NeuChar.svg)](https://www.nuget.org/packages/Senparc.NeuChar)
[![license](https://img.shields.io/github/license/Senparc/NeuChar.svg)](http://www.apache.org/licenses/LICENSE-2.0)


| 名称    |        DLL          |  Nuget                                                                                | 支持 .NET 版本 
|---------|---------------------|---------------------------------------------------------------------------------------|--------------------------------------
| NeuChar | Senparc.NeuChar.dll   | [![Senparc.NeuChar][1.1]][1.2]    [![Senparc.NeuChar][nuget-img-base]][nuget-url-base]  |   ![.NET 4.6.2][net462Y]    ![.NET Core][coreY]  ![.NET 8][net8Y]  ![.NET 10][net10Y]
| NeuChar.App | Senparc.NeuChar.App.dll   | [![Senparc.NeuChar.App][2.1]][2.2]    [![Senparc.NeuChar.App][nuget-img-base-app]][nuget-url-base-app]  |   ![.NET 4.6.2][net462Y]  ![.NET Core][coreY]  ![.NET 8][net8Y]
| NeuChar.AspNet | Senparc.NeuChar.AspNet.dll   | [![Senparc.NeuChar.AspNet.App][2.1]][2.2]    [![Senparc.NeuChar.App][nuget-img-base-app]][nuget-url-base-app]  |  ![.NET 4.6.2][net462Y]    ![.NET Core][coreY]  ![.NET 8][net8Y]


[1.1]: https://img.shields.io/nuget/v/Senparc.NeuChar.svg?style=flat
[1.2]: https://www.nuget.org/packages/Senparc.NeuChar
[2.1]: https://img.shields.io/nuget/v/Senparc.NeuChar.App.svg?style=flat
[2.2]: https://www.nuget.org/packages/Senparc.NeuChar.App


[net462Y]: https://img.shields.io/badge/4.6.2-Y-brightgreen.svg
[net462N]: https://img.shields.io/badge/4.6.2-N-lightgrey.svg
[coreY]: https://img.shields.io/badge/.NET%20Core-Y-brightgreen.svg
[coreN]: https://img.shields.io/badge/.NET%20Core-N-lightgrey.svg
[coreN-]: https://img.shields.io/badge/.NET%20Core----lightgrey.svg
[net8Y]: https://img.shields.io/badge/.NET%208.0-Y-brightgreen.svg
[net8N]: https://img.shields.io/badge/.NET%208.0-N-lightgrey.svg
[net10Y]: https://img.shields.io/badge/.NET%2010-Y-brightgreen.svg

[nuget-img-base]: https://img.shields.io/nuget/dt/Senparc.NeuChar.svg
[nuget-url-base]: https://www.nuget.org/packages/Senparc.NeuChar

[nuget-img-base-app]: https://img.shields.io/nuget/dt/Senparc.NeuChar.App.svg
[nuget-url-base-app]: https://www.nuget.org/packages/Senparc.NeuChar.App

## 线上 SaaS 集成服务

官网：<a href="https://www.neuchar.com" target="_blank">https://www.neuchar.com</a>

> https://www.neuchar.com 提供了一整套基于 Senparc.NeuChar 标准的服务平台，同时服务于开发者（提供 App）以及运营者（订阅 App）。<br>
> 开发者提供的一个 App，即可同时被多个平台的运营人员使用；运营人员维护一次信息，即可同时同步到多个平台。



## 如何使用 Nuget 安装？

* NeuChar Nuget 地址：https://www.nuget.org/packages/Senparc.NeuChar
* 命令：
```
PM> Install-Package Senparc.NeuChar
```

## NuGet 自动发布

GitHub Actions 的 [NuGet 工作流](.github/workflows/nuget-publish.yml) 在 `master` 推送和针对 `master` 的 PR 上构建，在 .NET 8 运行现有 `CO2NET4Migration` 测试，在 .NET 10 运行不依赖 WeiXin 的核心测试，并打包三个 NeuChar 项目。发布前检查包 ID、版本、各目标框架的程序集、符号文件和下载产物校验和；测试结果与包保留为工作流产物。

完整的 .NET 10 WeiXin 集成测试依赖需要在 NeuChar 之后发布的新版本 WeiXin 包，因此暂不作为发布门禁。新包发布后，应还原并运行 `Senparc.NeuChar.Tests` 的两个目标框架上的完整测试。

启用 OIDC 发布前：

1. 在 nuget.org 的 [Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) 中，为拥有这三个包的账户或组织配置策略：Repository Owner 为 `Senparc`，Repository 为 `NeuChar`，Workflow File 为 `nuget-publish.yml`，Environment 为 `nuget-publish`。策略范围须允许发布 `Senparc.NeuChar`、`Senparc.NeuChar.App` 和 `Senparc.NeuChar.AspNet`。
2. 在 GitHub 仓库创建 `nuget-publish` 环境，按需设置审批和仅允许 `master` 部署，并配置 secret `NUGET_USER` 为上述 nuget.org 账户的用户名（不是邮箱）。
3. 先禁用 Azure DevOps 的 NuGet 推送或其自动触发，避免两套流水线同时发布；确认 GitHub 手动发布成功后，再撤销 ADO 使用的长期 API Key。

工作流默认只构建，不自动发布。可在 `master` 手动运行并勾选 `publish`；如需每次推送 `master` 自动发布，将仓库变量 `ENABLE_GITHUB_NUGET_PUBLISH` 设为 `true`。发布使用短期 OIDC 凭据、跳过已存在版本，并保存各包推送日志和运行摘要；`.snupkg` 随构建产物保存，并由 `dotnet nuget push` 按默认行为处理，与原 ADO 流程一致。

## RequestMsgType 支持（存在）情况

| 枚举类型        |   微信<br>公众号   |    钉钉    |    QQ公众号  |  头条第三方   |  Facebook  |   
|----------------|-------------------|------------|-------------|--------------|------------|
|  Text          |    Y              |      Y     |       Y     |       -      |      Y     |
|  Location      |    Y              |      N     |       Y     |       -      |      -     |
|  Image         |    Y              |      Y     |       -     |       -      |      Y     |
|  Voice         |    Y              |      Y     |       N     |       -      |      -     |
|  Video         |    Y              |      N     |       N     |       -      |      -     |
|  Link          |    Y              |      Y     |       N     |       -      |      -     |
|  ShortVideo    |    Y              |      N     |       N     |       -      |      -     |
|  Event         |    Y              |      N     |       Y     |       -      |      -     |
|  File          |    Y              |      Y     |       N     |       -      |      -     |
|  OA            |    N              |      Y     |       N     |       -      |      -     |

Y：支持，N：不支持，-：待确定（较为可能不支持）

> 微信消息文档：https://mp.weixin.qq.com/wiki?t=resource/res_main&id=mp1421140453<br>
> 钉钉消息文档：https://open-doc.dingtalk.com/microapp/serverapi2/al5qyp<br>


## QQ 技术交流群

<img src="https://sdk.weixin.senparc.com/images/QQ_Group_Avatar/NeuChar/QQ-Group.jpg" width="380" />

