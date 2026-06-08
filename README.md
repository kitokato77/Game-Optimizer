# 🚀 GameOptimizer

**GameOptimizer** is a super-lightweight, zero-bloatware Windows utility built with C# WinForms. It automatically maximizes your gaming performance by dynamically lowering the CPU priority of resource-hungry background applications whenever your favorite game is running. 

Inspired by the simplicity of vibranceGUI, it runs silently in the System Tray and ensures your games get the maximum CPU timeslices they deserve, eliminating micro-stutters and 1% low drops without relying on heavy, gimmick-filled "Game Booster" software.

---

## ✨ Features

* **🎯 Auto-Optimization:** Checks every 5 seconds. If a registered game is running, massive lists of background apps are instantly dropped to `Idle` priority.
* **🔄 Smart Auto-Restore:** The moment you close your game, GameOptimizer intelligently restores all affected background apps back to their `Normal` priority.
* **🔍 Smart App Picker:** Add games by selecting from currently running processes (with native `.exe` icon extraction!) or by browsing manually.
* **👻 Stealth Mode:** Sits quietly in your System Tray. No annoying pop-ups, no heavy animated UIs.
* **⚙️ Windows Startup Ready:** Set it and forget it. It can automatically start with Windows in the background.
* **🪶 Ultra Lightweight:** The executable is roughly ~100KB. No background telemetry, no RAM hogging.

---

## 🛠️ How It Works

Windows Scheduler normally treats background apps with `Normal` priority. This can cause brief CPU interruptions (like Discord updates, Chrome hardware acceleration, or RGB peripheral syncs) while you are gaming. 

GameOptimizer listens for your specific game executables (e.g., `deathstranding`, `frostpunk`, `cs2`, `valorant`). When detected, it forces dozens of known CPU-hungry background apps into `Idle/Low` priority, including:

* 🌐 **Web Browsers:** Chrome, Edge, Firefox, Brave, Opera, etc.
* 🎮 **Game Launchers:** Steam, Epic Games, Battle.net, EA Desktop, Riot Client, etc.
* 💬 **Chat & VoIP:** Discord, Teams, Slack, WhatsApp, Telegram, etc.
* 🎵 **Media & Recording:** Spotify, OBS, VLC, iTunes, etc.
* 🖱️ **Peripheral Utilities:** Logitech G Hub, Razer Synapse, Corsair iCUE, Armoury Crate, etc.
* ☁️ **Cloud Sync:** OneDrive, Google Drive, Dropbox, etc.
* 💻 **Dev Tools:** VS Code, Notion, GitHub Desktop, Office Suite, etc.

Once your game closes, GameOptimizer detects the state change and **automatically restores** all background apps to their normal behavior instantly.

---

## 🚀 Installation & Usage

1. **Download the Executable:** Grab the latest `GameOptimizer.exe` from the Releases tab.
2. **Run as Administrator:** *Highly Recommended!* Launchers like Steam and Battle.net are protected processes. GameOptimizer needs Admin rights to change their priority.
3. **Add Your Games:** 
   * Click **Add Running App** to easily select a game that is currently open.
   * Or click **Browse (.exe)** to add it manually.
4. **Play:** Leave the app running or minimize it to the System Tray. Enable "Run in background on Windows startup" for a seamless experience.

> **Note:** The app will automatically generate a `games.txt` file in the same folder as the `.exe` to remember your list. Keep them in the same directory!

---

## 💻 Build It Yourself

Want to compile it from the source? Make sure you have the .NET 8 SDK installed.

Clone the repository and run the following command in your terminal to build a self-contained, lightweight executable:

```bash
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false
```

The compiled `.exe` will be located in the `bin\Release\net8.0-windows\win-x64\publish\` directory.

---

## 📜 License & Copyright

**© 2026 kitokato77 - All Rights Reserved.**

Built with efficiency in mind. If you find this tool helpful, feel free to share it with your teammates or contribute to the repository!

and yes I use AI for this README :D

feel free to tell me if you want to add another app to get onto the list.