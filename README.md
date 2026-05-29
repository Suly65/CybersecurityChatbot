# Cybersecurity Awareness Chatbot — Part 2

A WPF desktop application that extends the Part 1 console chatbot with a graphical user interface, keyword recognition, random responses, conversation memory, and sentiment detection.

\---

## Student Information

* **Name:** Sulayman 
* **Student Number:** ST10490465
* **Module:** PROG6221 — Programming 2A

\---

## Features Implemented

|Feature|Description|
|-|-|
|WPF GUI|Dark-themed graphical interface with ASCII art header, scrollable chat panel, and styled input controls|
|Voice Greeting|Plays `greeting.wav` on startup using `System.Media.SoundPlayer`|
|Keyword Recognition|Detects 18+ cybersecurity keywords (password, phishing, privacy, scam, malware, ransomware, and more)|
|Random Responses|Each keyword maps to a list of responses — a different one is selected each time|
|Conversation Flow|Follow-up phrases like "tell me more" continue the current topic without resetting|
|Memory and Recall|Remembers the user's name and favourite topic; uses both to personalise later responses|
|Sentiment Detection|Detects worried, curious, frustrated, and happy tones; automatically provides a tip without requiring re-input|
|Error Handling|Gracefully handles empty input, unrecognised keywords, and missing audio files|
|Code Structure|Logic split across `ChatBot.cs`, `KeywordResponder.cs`, `SentimentDetector.cs`, and `MemoryStore.cs`|

\---

## Prerequisites

* Windows 10 or 11
* Visual Studio 2022 (Community or higher)
* .NET 8.0 SDK — [download here](https://dotnet.microsoft.com/download/dotnet/8.0)

\---

## How to Run

1. Clone the repository:

```
   git clone https://github.com/YourUsername/CybersecurityChatbot.git
   ```

2. Open `CybersecurityChatbot.sln` in Visual Studio 2022.
3. Set `CybersecurityChatbot` as the startup project if it is not already.
4. Press **F5** or click **Start** to build and run.

### Voice Greeting

Place `greeting.wav` directly inside the `CybersecurityChatbot/` project folder (alongside `App.xaml`). The project file is already configured to copy it to the output directory automatically.

If the file is not present, the application starts normally without audio.

\---

## Project Structure

```
CybersecurityChatbot.sln
CybersecurityChatbot/
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml          ← GUI layout
├── MainWindow.xaml.cs       ← UI event handlers only
├── ChatBot.cs               ← Central routing logic
├── KeywordResponder.cs      ← Keyword dictionary and random responses
├── SentimentDetector.cs     ← Mood detection and empathetic openers
├── MemoryStore.cs           ← User name and topic memory
├── CybersecurityChatbot.csproj
└── greeting.wav             ← Place here (not committed to repo)
.github/
└── workflows/
    └── build.yml            ← GitHub Actions CI
```

\---

## GitHub Actions

The CI workflow builds the project automatically on every push to `main`. A green tick in the Actions tab confirms the build passes.

<!-- Add a screenshot of the green CI tick here -->

\---

## Screenshot

<!-- Add a screenshot of the running GUI here -->

\---

## Video Presentation

[YouTube Link — Unlisted](https://youtu.be/YOUR_VIDEO_ID)

\---

## Commit History

This repository contains a minimum of six meaningful commits reflecting the development of each major feature. See the [commit history](../../commits/main) for details.

