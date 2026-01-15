# Craft Silicon – Client Details UI

A Blazor Server UI that emulates a rich desktop client screen for managing corporate client details, built for Craft Silicon with a focus on **modern, glassy UI** and **clean UX** using MudBlazor.

---

## 1. Overview

This project is a **front‑end–focused** prototype for a client onboarding / maintenance screen. It models the look and feel of a professional bank back‑office system:

- Desktop‑style layout with **top app bar** and **left mini navigation drawer**.
- Multi‑tab form for **Corporate**, **Address**, **Special Offers**, and **Directors**.
- Live **client‑side validation** with visual feedback.
- Intuitive **search icons**, **Previous/Next tab navigation**, and **status snackbars**.
- Hooks ready for future **backend integration** without changing the UI.

> At the moment, no data is persisted; the UI validates and shows feedback, and is ready for you to plug in your own services/repositories.

---

## 2. Tech Stack

- **Framework**: ASP.NET Core **Blazor Server** (.NET 6)
- **UI Library**: [MudBlazor](https://mudblazor.com/)
- **Language**: C# (server and components) + Razor
- **Styling**:
  - Custom CSS in `wwwroot/css/site.css` for the desktop‑like layout and glassmorphism look.
  - MudBlazor theming and components (app bar, drawer, buttons, alerts, snackbars).

Project file layout (main app):

- `Craf_Sillicon/Craf_Sillicon.csproj` – main project
- `Craf_Sillicon/Program.cs` – Blazor Server bootstrap
- `Craf_Sillicon/App.razor` – top‑level router
- `Craf_Sillicon/Shared/MainLayout.razor` – app shell (app bar + drawer + body)
- `Craf_Sillicon/Pages/Index.razor` – client screen (header + tabs host)
- `Craf_Sillicon/Shared/*.razor` – tab components and helpers (see below)
- `Craf_Sillicon/Models/*.cs` – simple view models and validation attributes
- `Craf_Sillicon/wwwroot/css/site.css` – custom styles

---

## 3. UI Structure

### 3.1 Main Layout

File: `Shared/MainLayout.razor`

Provides the global chrome for the app:

- **Page title** set to *Craft Silicon*.
- **MudThemeProvider**, **MudDialogProvider**, **MudSnackbarProvider** set up once at the root.
- **MudAppBar** across the top:
  - Craft Silicon avatar (`CS`) and title.
  - Custom “window control” buttons (minimize, maximize, close) simulated with Blazor state.
- **MudDrawer** on the left (mini variant) with placeholder menu items (`Dashboard`, `Menu 1`, `Menu 2`, `Menu 3`).
- **MudMainContent** renders the page body (`@Body`) with top padding so content sits cleanly below the app bar.

The layout gives the impression of a native desktop application running inside the browser.

### 3.2 Client Screen (Index)

File: `Pages/Index.razor`

Hosts the high‑level “Client Details” screen:

- **Header section** (`.client-header`)
  - Two columns of fields:
    - **Left**: `Client ID`, `Application ID`, `Client Name`, `Base ID` (with search icons on the ID fields).
    - **Right**: `Client Type`, `Segment Type`, `Client Classification`, `Sub-Segment Type`.
  - Simple client‑side validation flags for the ID fields; invalid inputs highlight in red.

- **Tabbed main area** (`.client-main`)
  - Tab strip with four tabs: `Corporate`, `Address`, `SpecialOffers`, `Directors' Details`.
  - Active tab content is rendered via dedicated components:
    - `<CorporateTab />`
    - `<AddressTab />`
    - `<SpecialOffersTab />`
    - `<DirectorsTab />`
  - `Previous` / `Next` navigation buttons inside each tab (via MudBlazor buttons) switch the active tab.

Tab navigation logic is kept in the code‑behind of `Index.razor` (simple string `activeTab` and helper methods).

---

## 4. Tab Components

Each tab is implemented as a separate Razor component under `Shared/` and uses its own model and validation context.

### 4.1 CorporateTab

File: `Shared/CorporateTab.razor`
Model: `Models/CorporateModel.cs`

- `EditForm` bound via `EditContext` to `CorporateModel`.
- Fields include:
  - Company name, line of business (+ free‑text more info), nature of business.
  - Identification type, registration number, date of registration, registered office/at.
  - Business started year, number of employees/members.
  - Comments, website, opened by/on, relationship manager, TIN number.
- **Behind The Scene** section:
  - Audit‑like metadata: status, open/closed dates, created/modified/supervised by & on.
- **Validation**:
  - Data annotations on `CorporateModel` drive required fields.
  - `IsInvalid` helper highlights invalid fields with red borders and error styling.
- **Actions**:
  - `Add`: validates; on success shows a **MudSnackbar**:
    > Corporate details validated. Records will be saved once backend is implemented.
  - `View`: shows a snackbar:
    > No corporate records found yet.
  - `Edit`, `Close`, `Save`: rendered but disabled (future backend integration points).
  - `Cancel`: resets the form to a fresh `CorporateModel` (clears state & validation).

### 4.2 AddressTab

File: `Shared/AddressTab.razor`
Model: `Models/AddressModel.cs`

- Captures mailing and contact information:
  - Residential, business, office, mailing, home country addresses.
  - Address line 2, street, region text, zip code.
  - Country, region, ward, district (with required selects).
  - Phone (work/home), fax, mobile, landmark, email.
- Behind‑the‑scenes: same audit fields pattern as Corporate.
- `Add` button validates and then shows snackbar:
  > Address details validated. Records will be saved once backend is implemented.
- `View` button shows snackbar:
  > No address records found yet.

### 4.3 SpecialOffersTab

File: `Shared/SpecialOffersTab.razor`
Model: `Models/SpecialOffersModel.cs`

- Simple preferences / opt‑in flags:
  - Can send greetings, associate special offers, our special offers, statement online, mobile alerts.
- Behind‑the‑scenes audit section similar to other tabs.
- `Add` triggers validation and snackbar:
  > Special offers updated. Records will be saved once backend is implemented.
- `View` shows snackbar:
  > No special offer records found yet.

### 4.4 DirectorsTab

File: `Shared/DirectorsTab.razor`
Models: `Models/DirectorsModel.cs`, `Models/BehindTheSceneModel.cs`

---

## 4. Build & Run

### 4.1 Prerequisites

- .NET 6 SDK.
- Git (if cloning from GitHub).

### 4.2 Clone the Repository

```bash
git clone https://github.com/OBASAKILLI/Craft-Sillicon.git
cd Craft-Sillicon
```

### 4.3 Run with Visual Studio

1. Open `Craf_Sillicon.sln`.
2. Set `Craf_Sillicon` as the startup project (if not already).
3. Press **F5** (debug) or **Ctrl+F5** (run without debugging).
4. Visual Studio will launch your browser at the app URL (e.g. `https://localhost:xxxx/`).

### 4.4 Run with .NET CLI

```bash
cd Craf_Sillicon
dotnet run
```

Then browse to the URL printed in the console.

> If you rebuild or restart the server while the page is open and see `Cannot send data if the connection is not in the 'Connected' State` in the browser console, just refresh the page to re‑establish the Blazor Server connection.

---

## 5. Configuration & Environment

- `appsettings.json` / `appsettings.Development.json` – standard ASP.NET Core configuration files (currently mostly defaults).
- `Properties/launchSettings.json` – IIS Express/Kestrel profiles and base URLs for local development.

No external services (databases, queues, third‑party APIs) are configured in this project by default.

{
    await _corporateService.SaveAsync(Model);
    Snackbar.Add("Corporate details saved successfully.", Severity.Success);
}
```

### 8.2 Loading Existing Records

- Wire up `View` buttons to call backend APIs instead of static snackbars.
- Populate each tab’s model(s) with the returned data.
- For Directors, map a list of DTOs into the `Directors` list used by the table.

### 8.3 Authentication & Authorization

- Add ASP.NET Core Identity or integrate with an external identity provider.
- Use `[Authorize]` on pages/components and hide/disable certain tabs based on user roles.

---

## 9. Known Limitations / Notes

- No data is persisted: all models live in memory within each tab component.
- The Directors tab adds rows but does not yet support editing/saving to a backend.
- Some async methods are intentionally simple and do not `await` any I/O yet (compiler warnings are expected until real async calls are added).
- Some navigation links in the side drawer are placeholders (`Menu 1`, `Menu 2`, `Menu 3`).

---

## 10. Summary

This project gives you a **production‑style Blazor UI shell** for Craft Silicon’s E‑Citizen client details screen:

- Structured and validated forms split into logical tabs.
- Strong visual identity with a desktop‑inspired, modern design using MudBlazor.
- Clear feedback via search icons, validation, snackbars, and navigation.
- Clean separation between **UI** and future **business logic / persistence**, so backend work can be added with minimal disruption.

Use this as a solid foundation to plug in real services, APIs, and business rules as your next step.
