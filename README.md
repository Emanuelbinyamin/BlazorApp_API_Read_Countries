<div align="center">

<!-- Animated Gradient Wave Header -->
<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=225&color=0:0f172a,48:0f766e,100:06b6d4&text=BlazorApp%20API%20Read%20Countries&fontColor=ffffff&fontSize=40&fontAlignY=37&desc=.NET%207%20%E2%80%A2%20Blazor%20Server%20%E2%80%A2%20REST%20Countries%20API%20%E2%80%A2%20Explorer%20and%20Quiz%20Game&descAlignY=60&descSize=16&animation=fadeIn" alt="BlazorApp API Read Countries Banner" />
<!-- Animated Typing Subtitle -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=19&duration=2800&pause=900&color=22D3EE&center=true&vCenter=true&width=780&lines=.NET+7.0+Blazor+Server+Countries+Explorer+%26+Game;Live+Data+from+REST+Countries+v2+External+API;Searchable+Country+Table+%2B+Flag+%26+Translation+Models;Zero+Database+%E2%80%A2+Pure+C%23%2C+Razor+%26+HttpClient" alt="Typing animation" />
<br />

<!-- Primary Tech Stack Badges -->
<img src="https://img.shields.io/badge/.NET-7.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 7.0" />
<img src="https://img.shields.io/badge/C%23-Blazor_Server-239120?style=for-the-badge" alt="C#" />
<img src="https://img.shields.io/badge/Blazor-Server-0F766E?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor Server" />
<img src="https://img.shields.io/badge/REST_API-restcountries.com%2Fv2-0284C7?style=for-the-badge" alt="REST Countries API" />
<img src="https://img.shields.io/badge/CSS3-Custom_Styling-1572B6?style=for-the-badge" alt="CSS3" />

<br />

<!-- Compact Project Meta Pills -->
<img src="https://img.shields.io/badge/Solution-1_Project-6366F1?style=flat-square" alt="1 Project" />
<img src="https://img.shields.io/badge/Data_Source-External_REST_API-06B6D4?style=flat-square" alt="External API" />
<img src="https://img.shields.io/badge/Database-None-10B981?style=flat-square" alt="No Database" />
<img src="https://img.shields.io/badge/Models-4_Classes-F59E0B?style=flat-square" alt="4 Model Classes" />
<img src="https://img.shields.io/badge/IDE-Visual_Studio_2022-8B5CF6?style=flat-square" alt="Visual Studio 2022" />
<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/Author-Emanuelbinyamin-0F172A?style=flat-square&logo=github&logoColor=white" alt="GitHub Author" /></a>

<br /><br />

<!-- Quick Navigation Bar -->
<a href="#overview"><img src="https://img.shields.io/badge/✨_Overview-0F172A?style=flat-square" alt="Overview" /></a>
<a href="#architecture"><img src="https://img.shields.io/badge/🏗️_Architecture-0F766E?style=flat-square" alt="Architecture" /></a>
<a href="#file-system"><img src="https://img.shields.io/badge/🗂️_File_System-4F46E5?style=flat-square" alt="File System" /></a>
<a href="#external-api"><img src="https://img.shields.io/badge/🌍_External_API-0284C7?style=flat-square" alt="External API" /></a>
<a href="#features"><img src="https://img.shields.io/badge/🎮_Pages_&_Features-D97706?style=flat-square" alt="Pages and Features" /></a>
<a href="#quick-start"><img src="https://img.shields.io/badge/🚀_Quick_Start-059669?style=flat-square" alt="Quick Start" /></a>
<a href="#notes"><img src="https://img.shields.io/badge/🛠️_Known_Notes-DC2626?style=flat-square" alt="Known Notes" /></a>

</div>

---

<a id="overview"></a>
## ✨ Overview

**`BlazorApp_API_Read_Countries`** is a **single-project .NET 7 Blazor Server web application** that consumes live world country data from the public **`restcountries.com/v2/all`** endpoint. It combines an interactive **countries table viewer** (with flags, translations, and filtering) and a **country guessing/quiz game** inside a clean C# + Razor architecture — no database required.

<table>
  <tr>
    <td width="33%" valign="top" align="center">
      <h3>🌍 External API Layer</h3>
      <img src="https://img.shields.io/badge/Services%2FCountryService.cs-0284C7?style=flat-square" alt="CountryService" />
      <p align="left">
        Fetches and deserializes live country JSON data directly from <code>https://restcountries.com/v2/all</code> into strongly typed C# models.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>📊 Country Table View</h3>
      <img src="https://img.shields.io/badge/Pages%2FDisplays__Table.razor-0F766E?style=flat-square" alt="Displays Table" />
      <p align="left">
        Renders fetched countries in a structured table including Japanese translations (<code>Translations.Ja</code>), flag data, and filter/reset controls.
      </p>
    </td>
    <td width="33%" valign="top" align="center">
      <h3>🎮 Country Quiz Game</h3>
      <img src="https://img.shields.io/badge/Pages%2FIndex.razor-F59E0B?style=flat-square" alt="Index Game" />
      <p align="left">
        Main interactive game page scoring user guesses across <code>numberOfTables</code> rounds with win/loss feedback and custom animated UI routines.
      </p>
    </td>
  </tr>
</table>

> [!NOTE]
> Because this app fetches directly from **`https://restcountries.com/v2/all`**, an **active internet connection** is required when running it. There is no local database or offline mock dataset bundled in the project.

---

<a id="architecture"></a>
## 🏗️ Architecture & Interactive Flows

### 1. System & Data Flow Architecture

```mermaid
flowchart TB
    subgraph Browser ["🌐 Client Browser"]
        USER["👤 End User<br/>Web Browser"]
    end

    subgraph App ["⚡ BlazorApp_API_Read_Countries  •  net7.0"]
        HOST["📄 Pages/_Host.cshtml<br/>Root HTML + blazor.server.js"]
        IDX["🎮 Pages/Index.razor<br/>Main Game Page (/)<br/>isWinner() • RotateQueen • my_msg"]
        TBL["📊 Pages/Displays_Table.razor<br/>Country Table &amp; Filter View<br/>filter_ToClean"]
        SVC["🔌 Services/CountryService.cs<br/>HTTP Client &amp; JSON Mapping"]
        MOD["📦 Model/<br/>Country.cs • Flags.cs<br/>Translations.cs • (Country_Game.cs unused)"]
        CSS["🎨 wwwroot/css/<br/>Country_Table.css • Fit_as_AboutMe.css • site.css"]
    end

    subgraph External ["☁️ External API"]
        API["🌍 REST Countries v2<br/>GET [https://restcountries.com/v2/all](https://restcountries.com/v2/all)"]
    end

    USER <-->|"SignalR / DOM Events"| HOST
    HOST --> IDX
    HOST --> TBL
    IDX --> SVC
    TBL --> SVC
    SVC <-->|"HTTPS GET JSON"| API
    SVC -.->|"Deserializes into"| MOD
    CSS -.->|"Styles"| IDX
    CSS -.->|"Styles"| TBL

    classDef userStyle fill:#0c4a6e,stroke:#38bdf8,stroke-width:2px,color:#f8fafc
    classDef hostStyle fill:#1e293b,stroke:#94a3b8,stroke-width:2px,color:#f8fafc
    classDef uiStyle fill:#134e4a,stroke:#2dd4bf,stroke-width:2px,color:#f8fafc
    classDef svcStyle fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef modStyle fill:#451a03,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    classDef apiStyle fill:#3b0764,stroke:#c084fc,stroke-width:2px,color:#f8fafc

    class USER userStyle
    class HOST,CSS hostStyle
    class IDX,TBL uiStyle
    class SVC svcStyle
    class MOD modStyle
    class API apiStyle
```

### 2. Data Loading & Game Evaluation Flow

```mermaid
sequenceDiagram
    autonumber
    actor U as 👤 User
    participant UI as 🎮 Index.razor / Displays_Table.razor
    participant S as 🔌 CountryService
    participant API as 🌍 [restcountries.com/v2/all](https://restcountries.com/v2/all)

    rect rgba(6, 182, 212, 0.14)
        Note over U,API: 🔵 Live Country Data Fetch
        U->>UI: Open app in browser
        UI->>S: Request countries list
        S->>API: HTTPS GET /v2/all
        API-->>S: 200 OK JSON array
        S-->>UI: List&lt;Country&gt; (with Flags &amp; Translations)
    end

    rect rgba(15, 118, 110, 0.16)
        Note over U,API: 🟢 Round Evaluation (Index.razor)
        U->>UI: Submit guesses across numberOfTables (7)
        UI->>UI: Compare countTrue vs threshold
        Note right of UI: ⚠️ Heading checks >= 4 (isWinner)<br/>Right panel checks >= 5
        UI-->>U: Display Winner / Loss message + animations
    end
```

---

<a id="file-system"></a>
## 🗂️ Repository File System

The solution file sits cleanly at the repository root — **22 tracked files** (including `README.md`), with `.vs/`, `bin/`, `obj/`, and `*.user` excluded via `.gitignore` (60 IDE/build files filtered out).

```text
BlazorApp_API_Read_Countries/                      # Repository root (22 tracked files incl. README)
├── .gitignore                                     # Excludes .vs/, bin/, obj/, *.user, *.suo, *.mdf, *.ldf
├── README.md                                      # This documentation
├── BlazorApp_API_Read_Countries.sln               # ⭐ Visual Studio Solution
├── BlazorApp_API_Read_Countries.csproj            # Project file (net7.0)
├── Program.cs                                     # App startup & Blazor Server pipeline
├── App.razor                                      # Blazor router & NotFound shell
├── MainLayout.razor                               # Base layout wrapper
├── _Imports.razor                                 # Shared Razor @using directives
├── appsettings.json                               # Base logging & AllowedHosts
├── appsettings.Development.json                   # Development logging overrides
│
├── Properties/
│   └── launchSettings.json                        # Local launch profiles & ports
│
├── Model/
│   ├── Country.cs                                 # Core country entity
│   ├── Flags.cs                                   # Country flag URLs model
│   ├── Translations.cs                            # Localized country names (incl. Ja)
│   └── Country_Game.cs                            # ⚠️ Unused game helper class
│
├── Services/
│   └── CountryService.cs                          # 🌐 HTTP client calling [restcountries.com/v2/all](https://restcountries.com/v2/all)
│
├── Pages/
│   ├── _Host.cshtml                               # Root HTML host page & _framework/blazor.server.js
│   ├── Index.razor                                # 🎮 Primary game page (route: /)
│   └── Displays_Table.razor                       # 📊 Country table & filter display component
│
└── wwwroot/css/
    ├── Country_Table.css                          # Table styling (note uppercase 'C' and 'T')
    ├── Fit_as_AboutMe.css                         # Layout/profile styling (note uppercase letters)
    └── site.css                                   # Default Blazor Server base styles
```

<details>
<summary><b>📋 Click to expand: Key File Responsibility Matrix</b></summary>

| Layer | File | Core Responsibility |
| :--- | :--- | :--- |
| ![Service](https://img.shields.io/badge/Service-0284C7?style=flat-square) | `Services/CountryService.cs` | Fetches JSON from `https://restcountries.com/v2/all` and deserializes into `Country` objects. |
| ![Model](https://img.shields.io/badge/Model-F59E0B?style=flat-square) | `Model/Country.cs` | Core country data model linked to `Flags` and `Translations`. |
| ![Model](https://img.shields.io/badge/Model-F59E0B?style=flat-square) | `Model/Flags.cs` & `Translations.cs` | Nested models representing flag assets and translated country names (e.g., `Translations.Ja`). |
| ![Unused](https://img.shields.io/badge/Unused-64748B?style=flat-square) | `Model/Country_Game.cs` | Unused helper class containing `GetNextCountry()`. |
| ![UI](https://img.shields.io/badge/Page-0F766E?style=flat-square) | `Pages/Index.razor` | Primary interactive game UI with `isWinner()`, `RotateQueen`, and `my_msg`. |
| ![UI](https://img.shields.io/badge/Page-0F766E?style=flat-square) | `Pages/Displays_Table.razor` | Tabular country display with translations and `filter_ToClean` action. |
| ![Style](https://img.shields.io/badge/CSS-1572B6?style=flat-square) | `wwwroot/css/Country_Table.css` & `Fit_as_AboutMe.css` | Custom table and layout stylesheets (referenced in lowercase in Razor). |

</details>

---

<a id="external-api"></a>
## 🌍 External API Integration

| Property | Value |
| :--- | :--- |
| **Endpoint** | `GET https://restcountries.com/v2/all` |
| **Consumer** | `Services/CountryService.cs` |
| **Mapped Models** | `Country` • `Flags` • `Translations` |
| **Offline Mode** | Not included — requires live network access |

---

<a id="features"></a>
## 🎮 Pages & Key Features

| Component | Highlights |
| :--- | :--- |
| **`Pages/Index.razor`** | Tracks `countTrue` against `numberOfTables`, evaluates win/loss state via `isWinner()`, and runs custom visual routines (`RotateQueen`, `my_msg`). |
| **`Pages/Displays_Table.razor`** | Displays country rows including Japanese translations (`@cutCountry.Translations.Ja`) and includes filter-clearing logic (`filter_ToClean`). |
| **Custom Styling** | Styled with `Country_Table.css`, `Fit_as_AboutMe.css`, and Blazor's `site.css`. |

---

<a id="quick-start"></a>
## 🚀 Quick Start

### Prerequisites
- **.NET 7.0 SDK** (`net7.0` target framework)
- **Active internet connection** *(required to fetch from `https://restcountries.com/v2/all`)*
- **Visual Studio 2022** *(optional — recommended on Windows)* or **.NET CLI**
- Trusted local HTTPS dev certificate: `dotnet dev-certs https --trust` *(first run only)*

### Option A — Visual Studio 2022
1. Open **`BlazorApp_API_Read_Countries.sln`**.
2. Select the **`https`** (or `IIS Express`) launch profile.
3. Press <kbd>F5</kbd> (or <kbd>Ctrl</kbd>+<kbd>F5</kbd>) to build and launch in your browser.

### Option B — Command Line

```bash
# 1️⃣ Clone the repository
git clone [https://github.com/Emanuelbinyamin/BlazorApp_API_Read_Countries.git](https://github.com/Emanuelbinyamin/BlazorApp_API_Read_Countries.git)
cd BlazorApp_API_Read_Countries

# 2️⃣ Run the Blazor Server app (check terminal output for the localhost URL)
dotnet run --launch-profile https
```

---

<a id="notes"></a>
## 🛠️ Known Limitations & Cleanup Checklist

> [!WARNING]
> This is an **educational / portfolio project** preserved in its original implementation. Keep these known items in mind if running on Linux or extending the codebase.

| Area | Severity | Details |
| :--- | :---: | :--- |
| **Win / Loss Condition Mismatch** | 🔴 Logic Bug | In `Pages/Index.razor`, the heading calls `isWinner()` (`countTrue >= numberOfTables - 3`, i.e., `4/7`+), while the right-side menu checks `countTrue >= numberOfTables - 2` (`5/7`+) — so a score of **`4/7`** displays **`Winner`** in the heading and **`losserr!`** in the right panel. |
| **Markup & Event Binding** | 🔴 UI Bug | In `Pages/Displays_Table.razor`, there is a stray quote in `<td>@cutCountry.Translations.Ja"</td>`, standard HTML `onclick="@(filter_ToClean)"` instead of Blazor `@onclick="filter_ToClean"`, and an unused variable `count_Countrys`. |
| **Blocking Recursive Animations** | 🟠 Stability | `RotateQueen` and `my_msg` use `Thread.Sleep` with infinite recursion inside `async void` methods. |
| **CSS Case Sensitivity** | 🟠 Linux | References `css/country_table.css` and `css/fit_as_aboutme.css` (lowercase), whereas the files are `Country_Table.css` and `Fit_as_AboutMe.css` (works on Windows; 404s on Linux/macOS). |
| **Unused Model Class** | 🟡 Bug / Cleanup | `Model/Country_Game.cs` is unused, and its `GetNextCountry()` method shuffles before calling `AddRange` if `allCountries` becomes empty. |
| **External API Dependency** | 🟡 Runtime | Directly depends on `https://restcountries.com/v2/all` being online and returning the v2 schema. |
| **UI Typos** | 🟡 Polish | Minor text typos in the UI: `Countrys`, `Losserrr!`, `Wane`, `milion`, and `beggining`. |

---

## 🗺️ Possible Future Upgrades

- [ ] Align the **`isWinner()`** threshold so the heading and right-hand panel always agree
- [ ] Fix **`Displays_Table.razor`** stray quote (`Ja"`) and switch `onclick` to **`@onclick="filter_ToClean"`**
- [ ] Replace `Thread.Sleep` + `async void` recursion in `RotateQueen` / `my_msg` with **CSS `@keyframes`**
- [ ] Fix **CSS filename casing** (`Country_Table.css` / `Fit_as_AboutMe.css`) for Linux compatibility
- [ ] Remove or fix unused **`Country_Game.cs`**, clean up UI typos, and cache API responses locally as a fallback

---

<div align="center">

### 👨‍💻 Built by **Emanuel Binyamin**

<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/GitHub-Emanuelbinyamin-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" /></a>
<a href="https://github.com/Emanuelbinyamin/BlazorApp_API_Read_Countries"><img src="https://img.shields.io/badge/Source-BlazorApp__API__Read__Countries-0F766E?style=for-the-badge&logo=github&logoColor=white" alt="Repository" /></a>

<br /><br />

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=115&section=footer&color=0:06b6d4,50:0f766e,100:0f172a&animation=fadeIn" alt="Footer Banner" />

</div>
