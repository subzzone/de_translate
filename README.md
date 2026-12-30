<div align="center">

<h1><img src="docs/images/logo.svg" alt="" width="110" align="absmiddle"> de_translate</h1>

**Translate the texts inside Counter-Strike 2 community maps, without touching the maps.**

[![Tests](https://img.shields.io/github/actions/workflow/status/subzzone/de_translate/tests.yml?branch=master&style=for-the-badge&label=Tests&labelColor=3a4632&logo=githubactions&logoColor=white)](https://github.com/subzzone/de_translate/actions/workflows/tests.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-a9c867?style=for-the-badge&labelColor=3a4632&color=a9c867&logo=dotnet&logoColor=white)
![Platform: Windows and Linux](https://img.shields.io/badge/Platform-Windows_%7C_Linux-c8641a?style=for-the-badge&labelColor=3a4632&color=c8641a&logo=linux&logoColor=white)
![Output: StripperCS2](https://img.shields.io/badge/Output-StripperCS2-c8641a?style=for-the-badge&labelColor=3a4632&color=c8641a&logo=counterstrike&logoColor=white)

**[See it in game](#see-it-in-game)** &nbsp;•&nbsp; **[Getting started](#getting-started)** &nbsp;•&nbsp; **[Commands](#commands)** &nbsp;•&nbsp; **[Configuration](#configuration)** &nbsp;•&nbsp; **[How it works](#how-it-works)**

</div>

---

Many community maps tell players what to do in a language they cannot read. `de_translate` reads the `.vpk`, finds those texts, translates them and writes the rules that [StripperCS2](https://github.com/Source2ZE/StripperCS2) applies when the server loads the map.

Players download nothing, and the original map is never modified.

## See it in game

Signs of `ze_p_v_z`, translated from Chinese to Spanish with Gemini.

<p align="center">
  <img src="docs/images/sign-original.png" alt="Signs with their original Chinese text" width="760"><br>
  <sub><b>Before</b>: the original map</sub>
</p>

<p align="center">
  <img src="docs/images/sign-translated.png" alt="Signs translated into Spanish" width="760"><br>
  <sub><b>After</b>: another button of the same map, translated</sub>
</p>

The same map, in the other places where it shows text:

| Where | Original | Translation |
|---|---|---|
| Chat | `>>一只僵尸找到了一张报纸<<` | `>>Un zombi ha encontrado un periódico<<` |
| Chat, with a countdown | `>>锄头将会在45秒后被抬走<<` | `>>El azadón será retirado en 45 s<<` |
| Hint on the screen | `[报纸]：可阻挡子弹，报纸被破坏后增加移速` | `[Periódico]：bloquea balas y aumenta la velocidad al romperse` |

### Signs that do not fit

A translation is often longer than the original. When it does not fit on its sign, the letters are made smaller instead of cutting the text.

<p align="center">
  <img src="docs/images/sign-cut.png" alt="Text cut off at the edge of the wall" width="760"><br>
  <sub><b>Without the adjustment</b>: the same sign, cut off at the edge of the wall</sub>
</p>

## Features

| Feature | What it does |
|---|---|
| **Chat, signs and hints** | `say` commands, `point_worldtext` and `env_hudhint` |
| **AI with context** | Gemini or Claude receive the texts in large groups and share a list of names, so a character or an item is called the same everywhere |
| **Checked numbers** | If the AI changes a number or a time, it is asked for again |
| **Intact commands** | In `say Run!;some_command`, only `Run!` is translated |
| **Works on its own** | `watch` waits for each map to finish downloading and then translates it |
| **Spending limit** | A maximum of characters per day for the paid services |

## Getting started

You need a server with [StripperCS2](https://github.com/Source2ZE/StripperCS2) to use the translations.

**1. Download it** from [Releases](https://github.com/subzzone/de_translate/releases) and extract it. It runs without installing .NET.

| System | File |
|---|---|
| Windows | `de_translate-win-x64.zip` |
| Linux | `de_translate-linux-x64.tar.gz` |

**2. Configure it.** Copy the two examples that come with the program:

| Example | Copy it as |
|---|---|
| `config_example.json` | `config.json` |
| `.env_example` | `.env` |

Write your two folders in `config.json` and the key of your translator in `.env`.

**3. Run it** from its own folder, because that is where it looks for both files:

```bash
./de_translate scan
./de_translate translate-all
```

`scan` is free: it shows how much text each map has before you spend anything.

```
Found 1 maps in PATH_TO_VPK_FOLDER
ze_p_v_z                                   356 messages    6595 characters   pending
Pending: 6595 characters per language
```

### Build it from source

With the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or newer:

```bash
git clone https://github.com/subzzone/de_translate.git
cd de_translate
dotnet publish de_translate/de_translate.csproj -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -p:InvariantGlobalization=true -o publish
```

On Windows, use `win-x64`. The examples are in the `de_translate` folder.

## Commands

| Command | What it does |
|---|---|
| `scan` | Lists the maps, their characters and which ones are pending |
| `translate-all` | Translates all the pending maps |
| `translate-map <map>` | Translates one map, by its path or its Workshop ID |
| `watch` | Keeps running and translates new or updated maps |

<details>
<summary><b>Options</b></summary>

<br>

| Option | What it does | `scan` | `translate-*` | `watch` |
|---|---|:-:|:-:|:-:|
| `--maps-folder <path>` | Folder with the `.vpk` files | ✓ | ✓ | ✓ |
| `--json-folder <path>` | Folder for the translations | ✓ | ✓ | ✓ |
| `--format <name>` | Output format (`stripper`) | ✓ | ✓ | ✓ |
| `--language <code>` | Target language | | ✓ | ✓ |
| `--translator <name>` | `gemini`, `claude`, `google` or `libre` | | ✓ | ✓ |
| `--model <name>` | Another model of the AI | | ✓ | ✓ |
| `--no-translate` | Writes the original texts, to translate them by hand | | ✓ | ✓ |
| `--force` | Overwrites existing translations | | ✓ | |
| `--interval <seconds>` | Time between checks (30) | | | ✓ |

An option always wins over `config.json`.

</details>

```bash
./de_translate translate-map 3274462953 --language fr
./de_translate translate-map 3274462953 --translator claude --force
./de_translate watch --interval 60
```

**As a Linux service.** `de_translate.service`, included in the download, keeps `watch` running after a restart. The steps are inside the file.

## Configuration

**`config.json`**

| Setting | Meaning | Default |
|---|---|---|
| `WatchFolder` | Folder with the maps. Subfolders are included | |
| `OutputFolder` | Folder for the translations | |
| `Language` | Target language | `es` |
| `Translator` | Translation service | `google` |
| `Model` | Model of the AI. Empty uses the default one | |
| `Format` | Output format | `stripper` |
| `MaxCharactersPerDay` | Daily limit for `gemini`, `claude` and `google`. `0` is no limit | `50000` |

On Windows, write the paths with `\\`.

**Translators**

| Name | Service | Needs |
|---|---|---|
| `gemini` | Google Gemini | `GEMINI_API_KEY`, from [Google AI Studio](https://aistudio.google.com/apikey) |
| `claude` | Anthropic Claude | `ANTHROPIC_API_KEY`, from the [Claude Console](https://platform.claude.com) |
| `google` | Google Cloud Translation | `GOOGLE_API_KEY`, from [Google Cloud](https://console.cloud.google.com/apis/credentials) |
| `libre` | [LibreTranslate](https://github.com/LibreTranslate/LibreTranslate), on your own machine | `LIBRETRANSLATE_URL`, if it is not `http://localhost:5000` |

The AIs give the best result, because they understand the context. Except with `libre`, the texts of the map are sent to that service, which may charge for it.

**Languages.** The AIs have specific instructions for `es`, `es-419`, `en`, `pt`, `pt-BR`, `fr`, `de`, `it`, `pl`, `ru`, `tr`, `zh-CN`, `ja` and `ko`. Other codes work with general instructions.

## Output

One folder per map, with its real name, and one file for each entity lump that has texts:

```
ze_p_v_z/
├── default_ents.jsonc
├── 554#entityLumpName.jsonc
└── 578#entityLumpName.jsonc
```

```json
{
  "modify": [
    {
      "match": { "io": [{ "overrideparam": "say >>一只僵尸找到了一张报纸<<" }] },
      "replace": { "io": { "overrideparam": "say >>Un zombi ha encontrado un periódico<<" } }
    }
  ]
}
```

Put the map folders in `csgo/addons/StripperCS2/maps`, or use that folder directly as `OutputFolder`. You can edit any translation by hand: it is applied the next time the map loads.

> [!WARNING]
> `--force` overwrites what you edited by hand, and so does `watch` when the map is updated.

## How it works

```mermaid
flowchart LR
    A[".vpk"] --> B["Read<br>entity lumps"]
    B --> C["Find<br>chat, signs, hints"]
    C --> D["Translate"]
    D --> E["Check<br>numbers, commands, size"]
    E --> F[".jsonc"]
    F --> G["StripperCS2"]

    classDef step fill:#3a4632,stroke:#a9c867,color:#f4f6ef
    classDef file fill:#a9c867,stroke:#1b2218,color:#1b2218
    classDef game fill:#ff9d2e,stroke:#1b2218,color:#1b2218
    class B,C,D,E step
    class A,F file
    class G game
```

| Folder | Responsibility |
|---|---|
| `Commands` | The commands and their options |
| `Core` | Translating, scanning and watching |
| `Maps` | Reading the `.vpk` and finding the texts |
| `Translation` | The translators, the daily limit and the checks |
| `Output` | Writing the rules |

A new translator is one line in `TranslatorFactory`, and a new format is one line in `WriterFactory`.

Run the tests with the .NET 11 SDK:

```bash
dotnet test
```

## What it cannot translate

- The loading screen: each player reads it from their own copy of the map.
- Messages written by map scripts or by server plugins.
- Text painted on textures.

## Troubleshooting

| Message | What to do |
|---|---|
| `config.json is not valid` | On Windows, write the paths with `\\` |
| `The key is missing` | Write the key in `.env` and run the program from its folder |
| `Maps folder does not exist` | Check `WatchFolder` in `config.json` |
| `Daily limit ... reached` | Raise `MaxCharactersPerDay` or continue tomorrow |
| `429` or `503` | The service is busy or you reached its limit. Try again later or use another `--model` |
| `[WARN]` | Review that sentence in the `.jsonc` |

## Built with

[ValveResourceFormat](https://github.com/ValveResourceFormat/ValveResourceFormat) to read the maps and [StripperCS2](https://github.com/Source2ZE/StripperCS2) to apply the translations.

## License

Open source under the [MIT license](LICENSE): use it, change it and share it, keeping the name of the author and the license. The libraries it includes are listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

This project is not affiliated with Valve. The maps and their texts belong to their authors.
