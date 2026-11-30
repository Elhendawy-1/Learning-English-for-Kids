# EngKids 2D

Open the project with Unity 6000.6.7f1. Open Assets/Scenes/Main.unity and press Play.

## Edit the scene

- MainCamera and EventSystem are saved in Main.
- In GameCanvas > Backdrop, select the forest artwork or readability gradient to change its texture.
- In GameCanvas > Screens, each menu, lesson, and the parent dashboard has its own editable hierarchy. Select GameController and use the Scene Preview buttons in the Inspector to show any screen while editing. Expand that screen in the Hierarchy and edit its RectTransforms, text, images, or buttons. Play always starts on Home.
- Use the Game tab at a 16:9 aspect ratio to preview the finished layout. The Windows player launches fullscreen at the display's native resolution.

## Project files

- Assets/Scenes/Main.unity — camera, Canvas, screen objects and button wiring.
- Assets/EngKids/Art, Audio and Fonts — source artwork, recordings and font.
- Assets/EngKids/Data/EnglishCourse.asset — ordered letters, vocabulary, clues and audio references.
- Assets/EngKids/UI — shared button sprites, replay icon and backdrop gradient.
- Assets/EngKids/Scripts — game behavior and view bindings.
- Assets/EngKids/Rendering — URP 2D renderer and rendering settings.
- If a Windows build is included, launch Builds/Windows/EngKids.exe next to its EngKids_Data folder.

The existing English course uses short single-word spelling entries. If you add a spelling entry, allow one key per letter plus two decoys in SpellItQuiz.
