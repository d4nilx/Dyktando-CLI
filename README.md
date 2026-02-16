# ✍️ Dyktando-CLI

> **Your personal Polish lector inside the terminal. For learners and those who want to practice writing skills.**

![Platform](https://img.shields.io/badge/platform-macOS-lightgrey) ![Tech](https://img.shields.io/badge/tech-.NET%209-purple)

**Dyktando-CLI** is a lightweight automation tool designed to replace the need for a human lector. By integrating with macOS's native 'Zosia' voice, it reads text files in logical chunks with adjustable pauses, allowing medical students and language learners to practice writing efficiently.

## ✨ Key Features
* **Native TTS Integration:** Leverages the macOS `say` command for high-quality, natural-sounding voice synthesis (configured for Polish voice 'Zosia').
* **Smart Chunking:** Splits complex sentences into logical chunks (default: 2 words) to mimic a real teacher's pacing.
* **Visual Feedback:** Highlights the currently dictated phrase in the console so the user can follow along if needed.
* **Automated Pacing:** Inserts intelligent pauses between chunks to give the student enough time to write.

## 🛠️ Technical Details
This is a pure **.NET Console Application** demonstrating:
* **Process Interop:** Using `System.Diagnostics.Process` to interact with the underlying macOS shell.
* **LINQ:** Efficient text processing (Skip/Take logic) for splitting streams of text.
* **File I/O:** Robust file reading with error handling for missing resources.

## 🚀 How to Run

### Prerequisites
* macOS (due to dependence on the `say` command).
* .NET SDK installed.

### Usage
1.  Clone the repository:
    ```bash
    git clone [https://github.com/d4nilx/Dyktando.git](https://github.com/d4nilx/Dyktando.git)
    ```
2.  Prepare your text file:
    Create a `text.txt` file in the project directory with the content you want to practice.
3.  Run the application:
    ```bash
    dotnet run
    ```

*Note: You can adjust the speed and voice in `Program.cs` variables:*
* `int wordsPerChunk = 2;`
* `int pauseTime = 1000;` (1 second = 1000 milliseconds)

---
*Created by Daniil Zhdanov* 
*(https://github.com/d4nilx)*
