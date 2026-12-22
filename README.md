# Chatbot assignment part 1
# Cybersecurity Chatbot (Assignment Part 1)

A C# console chatbot that answers basic cybersecurity questions, showing its replies on screen and reading them aloud with Windows text-to-speech.

## Features

- ASCII art logo at startup
- Personalised greeting and farewell using your name
- Spoken responses through `System.Speech.Synthesis`
- A list of suggested questions
- Questions are not case-sensitive

## Requirements

- Windows
- .NET Framework 4.7.2
- Visual Studio 2022 with the **.NET desktop development** workload
- Speakers or headphones

## How to run

1. Clone or download this repository.
2. Open `Chatbot assignment part 1.sln` in Visual Studio.
3. Press **F5** to build and run.
4. Enter your name, then type a question.

## Questions you can ask

- How are you?
- What is phishing?
- What is malware?
- What is ransomware?
- What is two-factor authentication?
- What is a firewall?

Type `exit` to close the chatbot.

## How it works

The chatbot converts your input to lowercase and checks whether it contains one of the known phrases. If none match, it asks you to rephrase.

## Project structure

| File | Purpose |
|---|---|
| `Program.cs` | Chatbot logic, speech and console interaction |
| `Properties/AssemblyInfo.cs` | Assembly metadata |
| `App.config` | Target runtime configuration |
| `Chatbot assignment part 1.csproj` | Project settings |

## Author

Kago
