# 1.27 Project

Unity project stored in this repository.  
The goal is to make it easy for anyone to clone the project, open it in Unity, continue development, or build a release.

---

## 🔧 Tech Stack

- **Engine:** Unity (check exact version in `ProjectSettings/ProjectVersion.txt`)
- **Language:** C#
- **Target platforms:** Windows / macOS / Linux (adjust as needed)

---

## 📂 Project Structure

Main folders in the repo:

- `Assets/` – scenes, prefabs, scripts, models, materials, etc.
- `Packages/` – Unity Package Manager dependencies.
- `ProjectSettings/` – project settings (input, quality, tags, layers, etc.).
- `.gitignore` – ignores Unity-generated and temporary files.

Folders like `Library/`, `Temp/`, `Obj/`, `Build/` / `Builds/` **are not stored** in Git and will be recreated by Unity on first open.

---

## 🚀 How to Run the Project Locally

1. Install the Unity version specified in `ProjectSettings/ProjectVersion.txt`.
2. Clone the repository:

   ```bash
   git clone https://github.com/k1ck0ut/1.27-Project.git
   cd 1.27-Project
