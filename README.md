# 千禧转码器

在 **@jadespart** 的抖音连载《千禧网络怪谈》第十三期「要么怎么说润康是狠人呢」里，QQ 聊天框出现了一串生僻字和黑菱形问号。画面一旁的「转码器」把这些乱码还原成能读的句子。这个 Windows 小工具是对剧中转码器的同人复刻。

![转码器运行截图](assets/preview.png)

## 下载

[下载 Transcoder.exe](https://github.com/Lobor-a/Rules-Transcoder/releases/latest/download/Transcoder.exe)，双击运行。程序无需安装，离线使用。

## 使用

在上框打字或粘贴，下框会自动显示结果。把转出的乱码贴回上框，即可还原。以 `14:53:53` 这类时间结尾的聊天行会原样保留。

内置的 3755 字码表参考了剧中画面的用字，配对由本项目独立编制。`�` 用来模拟画面里的乱码效果。

## 编译

在 Windows PowerShell 中，从仓库根目录运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

生成的程序位于 `dist/Transcoder.exe`。
