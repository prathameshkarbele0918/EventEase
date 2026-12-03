# EventEase
A learning starter for a Blazor WebAssembly event management application using .NET 8 and C#.

## Run locally
Install a supported .NET 8 SDK, open this folder in VS Code, and run `dotnet restore`, `dotnet build`, then `dotnet run`. Open the localhost URL printed in the terminal. The package versions are baseline versions; update both ASP.NET Core packages to a supported .NET 8 servicing release before production use.

## Features
- Reusable EventCard with two-way binding of name, date and location.
- Routes for home, events, registration by integer ID and attendance; invalid event and unknown route handling.
- Registration with required fields, email validation and duplicate checks.
- Scoped in-memory session state via dependency injection; attendance checkboxes and counts.
- Responsive CSS, keyed component lists and no external media or redundant API requests.

## Limitations
This is a client-side demonstration, not an authenticated multi-user system. State resets on full browser reload. Do not use real personal data. No measured performance improvement is claimed. Build and browser testing are required; the source was generated in an environment without the .NET SDK.

## Manual test checklist
1. Open each navigation link and verify unknown routes show a fallback.
2. Edit event fields and verify the card changes.
3. Open /register/1; submit empty and invalid email inputs, then valid sample data.
4. Submit the same email twice for one event; verify duplicate rejection.
5. Navigate to attendance, check and uncheck a record, and verify the count.
6. Open /register/999 and /register/abc; verify fallback messages.
7. Resize the browser and verify layout and keyboard navigation.

## Copilot activity log (complete yourself)
Use Microsoft Copilot as required by the course. Record the prompts you actually used and the changes you reviewed for component generation, routing/debugging, validation/performance and advanced features. This starter was generated with ChatGPT, not Copilot; do not represent it as Copilot-generated work. Customize and test it according to your course rules before submission.

## Submission
Create a public repository named EventEase, upload the source files (not bin/obj), commit, and copy the actual repository URL into Coursera. GitHub Pages deployment is not required by the supplied rubric.
