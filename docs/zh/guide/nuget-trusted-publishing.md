# GitHub Actions 发布 NuGet 包

发布工作流是 [nuget-publish.yml](../../../.github/workflows/nuget-publish.yml)。`master` 有新提交时自动运行，也可以从 Actions 手动运行；手动运行必须选择 `master`。它构建 `src` 中启用 `GeneratePackageOnBuild` 的 `.net10.csproj`、单独打包 CLI 和 MCP Server，并执行现有 API 兼容性检查。两个工具目前是预览版，也会被自动发布。

每个包必须生成对应的 `.snupkg` 和 PDB；发布使用 portable PDB，主包和符号包分别推送。已存在的版本使用 `--skip-duplicate`，其他推送错误会使工作流失败。包版本依然由各项目文件管理；重新运行不会覆盖已发布的版本。打包结果暂存为工作流 artifact，保留 7 天。

## 切换前准备

1. 在 NuGet.org 检查所有现有包（包括 `Senparc.WebSocket`）的 Owners，确认一个 NuGet 用户或组织拥有所有要更新的包。若分属不同 owner，需先统一所有权，或另行设计多个独立的登录及发布流程；单个 `NUGET_USER` 不能凭空获得其他 owner 的权限。首次发布的新包还受 NuGet 包 ID/前缀权限限制。CLI 和 MCP Server 若尚未发布，首次运行可能创建这些预览包。
2. 在 GitHub 仓库 **Settings → Environments** 创建 `nuget-publish`，在部署分支规则中只允许 `master`；根据仓库计划和安全要求配置审批。启用审批后不再是无需人工干预的自动发布。保护 `master` 和工作流文件，限制谁可以修改它们：NuGet 信任策略信任的是整个工作流，而非某一次提交。
3. 在仓库 **Settings → Secrets and variables → Actions** 添加 repository secret `NUGET_USER`，值为 NuGet.org 的用户名（profile name，不是邮箱或 API key）。该用户应能代表第 1 步选定的 owner 发布全部包。也可在 `nuget-publish` environment 中创建同名 environment secret。
4. 登录 [NuGet.org](https://www.nuget.org/) 并打开账号菜单中的 **Trusted Publishing**。添加 GitHub 可信发布策略，选择上述包 owner，并填写：

   | 字段 | 值 |
   | --- | --- |
   | Repository Owner | `JeffreySu` |
   | Repository | `WeiXinMPSDK` |
   | Workflow File | `nuget-publish.yml`（仅文件名） |
   | Environment | `nuget-publish` |

   在 **Policy Scopes** 中允许发布已有包的新版本，并在 CLI 或 MCP Server 等包尚未发布时允许发布新包；配置的包 ID glob 必须覆盖 `Senparc.Weixin`、`Senparc.Weixin.*` 和 `Senparc.WebSocket`（根据实际产生的包 ID 核对，也包括新增项目）。优先使用最小必要的范围，而不是所有包。

   组织 owner 的策略需要相应组织权限；创建者被移出组织后策略会失效。策略归属于所选 owner，权限还受上述 scopes 和 glob 限制；不要误授予该 owner 的其他包。若策略显示临时生效 7 天，应在期限内成功完成一次 NuGet 登录；过期后可在页面重新激活。
5. 在 Azure DevOps 禁用原发布 pipeline（包括 UI 中可能覆盖 YAML 的触发器），再将本次更改合并至 `master`。仓库中的 Azure YAML 也关闭了自动触发和旧推送步骤，作为双重防护；保留原设置便于排查或回滚。在 GitHub 新流程验证成功前不要删除原 API key 或变量组。

## 验证和日常发布

在 GitHub **Actions → Publish NuGet packages** 查看合并后自动运行的结果；也可选择 **Run workflow → master** 手动重试。构建、API 兼容性检查和登录必须全部成功。检查日志中的每个主包和 `.snupkg` 推送结果，并在 NuGet.org 检查新版本以及符号处理状态。已有版本被跳过并不能证明新包或符号成功上传；需要至少一个新的有效版本来验证完整发布链路。发布可能部分成功：修复问题后重新运行会跳过已存在的版本并继续处理。

工作流使用 GitHub OIDC 换取 NuGet.org 有效期约一小时的临时 API key，不需要在 GitHub 保存长期 NuGet API key。确认新版本和符号发布成功后，再撤销旧 NuGet API key 并删除 Azure 中相应机密。调试时可将 `https://symbols.nuget.org/download/symbols` 添加为 Visual Studio 符号源。

参考：[NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)、[NuGet 符号包](https://learn.microsoft.com/en-us/nuget/create-packages/symbol-packages-snupkg)。
