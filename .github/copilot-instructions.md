## Project Setup Checklist

1. **Verify copilot-instructions.md exists**
	- Prerequisite: Workspace is open in VS Code.
	- Acceptance: File '.github/copilot-instructions.md' exists. If missing, create it and commit; if creation fails, output 'copilot-instructions.md missing: <reason>' and stop.

2. **Clarify Project Requirements**
	- Проектът е VB.NET WinForms приложение за изчисляване на трудов стаж по българското законодателство с интерфейс на български език.
	- Target framework: .NET Framework 4.8; VB.NET language version: Visual Basic 15.9; Supported OS: Windows 10 и 11.
	- Include a requirements subsection listing the exact legal rules and sample inputs/expected outputs (поне 5 представителни случая), които калкулаторът трябва да покрива.

3. **Install Required Extensions**
	- In VS Code, install these extensions by exact Marketplace ID and minimum version: 'ms-dotnettools.csharp@1.23.0' (или подходящи за VB.NET/WinForms). Ако не са нужни, посочете 'No VS Code extensions required' и обосновете.
	- Acceptance: Extensions installed. If an extension ID or version is unavailable, report the missing ID and the closest compatible version found, and proceed only after explicit confirmation.

4. **Scaffold the Project**
	- Create a VB.NET WinForms project using the Visual Studio template 'Windows Forms App (.NET Framework)' targeting .NET Framework 4.8, project name 'WorkHistoryCalculator', output folder './src/WorkHistoryCalculator'. Use Visual Studio 2019/2022 or the equivalent MSBuild template; commit the generated project files.
	- Acceptance: Solution at './src/WorkHistoryCalculator'.

5. **Customize the Project**
	- Implement Bulgarian-language labels, add input fields for start/end dates and work categories, and implement the Bulgarian labour-tenure calculation rules described in section X (see requirements). Apply UI mockup: [описание или HTML/text mockup].
	- Acceptance: Feature X implemented and covered by test Y.

6. **Compile the Project**
	- Run MSBuild to build the solution in 'Release' configuration targeting x86 (или x64) и да се получат бинарни файлове в './bin/Release'.
	- Command: 'msbuild ./src/WorkHistoryCalculator.sln /p:Configuration=Release /p:Platform=x86'.
	- Acceptance: Build completes with exit code 0 and produces './src/WorkHistoryCalculator/bin/Release/WorkHistoryCalculator.exe.' If compilation fails, capture and attach the full MSBuild log and return a non-zero status. List the first three distinct compiler errors and suggest fixes.

7. **Create and Run Task**
	- Add a VS Code task in '.vscode/tasks.json' named 'build' that runs the MSBuild command 'msbuild ./src/WorkHistoryCalculator.sln /p:Configuration=Release'. Document how to run it via 'Terminal > Run Task'. Execute the task and attach the task output.
	- Acceptance: 'Run Task' completes.

8. **Launch the Project**
	- Add a VS Code debug launch configuration in '.vscode/launch.json' to start the compiled executable (path './src/WorkHistoryCalculator/bin/Release/WorkHistoryCalculator.exe') without attaching a debugger. Provide steps to start the app and verify the main form appears.
	- Acceptance: Main form opens.

9. **Ensure Documentation is Complete**
	- Include README.md with purpose, setup steps, build/run instructions, dependencies, target framework, license, and a short examples section in Bulgarian. Add CHANGELOG.md with initial entry. Verify docs open in the repository root.
	- Acceptance: Docs exist and are complete.

Semantic coverage is limited. This prompt may produce inconsistent results for edge cases.
