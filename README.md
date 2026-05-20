 C# UI Manager in Unity

A Unity project demonstrating UI text updates, image switching, and button interactions using C# scripting.


✨ Features

- Display UI text using TextMeshPro
- Show battery/oxygen status using images
- Change UI image dynamically
- Button click interaction
- Update information text in real time
- Debug messages in Unity Console


🧠 Key Concepts

- 'TextMeshProUGUI' for UI text display
- 'Image' for sprite-based UI graphics
- 'Sprite' swapping in runtime
- Button 'OnClick()' interaction
- 'Start()' for initial UI setup
- 'Debug.Log()' for console output


 ⚙️ How It Works

'UIManager.cs'

- Sets initial battery image to **Low**
- Waits for button click ('KlikRecharge()')
- Changes text to **"Oksigen Penuh"**
- Changes battery image from **Low → Full**
- Displays recharge success message in Console


 ▶️ How to Run

1. Open Unity Hub and create/open a project
2. Create a folder named **Jobsheet 9**
3. Add the script into the **Assets** folder
4. Prepare UI components:
   - TextMeshPro Text
   - UI Image
   - UI Button
5. Assign:
   - 'textInformasi'
   - 'batteryLow'
   - 'batteryFull'
6. Connect Button **OnClick()** to 'KlikRecharge()'
7. Press **Play**


 🛠 Tech Stack

- C#
- Unity Engine
- TextMeshPro
- Unity UI


💻 Example Output

Recharge berhasil!

=Text changes:
Oksigen Penuh

=Image changes:
Battery Low → Battery Full

📂 Project Structure
text
Assets/
 ├── UIManager.cs         # UI controller script
 ├── batteryLow.png      # Low battery image
 ├── batteryFull.png     # Full battery image
