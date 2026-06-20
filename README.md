# Burette

A reusable interactive burette prefab for Unity. The module includes the burette model, liquid visuals, valve controls, volume display, refill button, drag interaction, and dispensing logic.

The repository does **not** include a beaker model or beaker prefab. It includes only a small `BeakerFillController` receiver script because the burette uses that component to deliver liquid to any compatible container.

## Tested environment

- Unity `6000.4.7f1`
- Universal Render Pipeline (URP)
- ProBuilder
- Unity Input System
- Unity UI and TextMesh Pro

Other recent Unity versions may work, but the version above is the one used to create and verify the prefab.

## Repository contents

- `Assets/Burette/Prefabs/Burette.prefab` — reusable burette prefab
- `Assets/Burette/Scripts/BuretteScript.cs` — volume, valve, stream, and dispensing behavior
- `Assets/Burette/Scripts/BuretteDragController.cs` — mouse dragging behavior
- `Assets/Burette/Scripts/SliderValue.cs` — valve slider value display
- `Assets/Burette/Scripts/BeakerFillController.cs` — generic liquid receiver used by containers
- `Assets/Burette/Materials/` — burette materials
- `Assets/Scenes/Materials/Knob_51042_mat.mat` — knob material referenced by the prefab

Keep every `.meta` file when copying or cloning the module. Unity uses these files to preserve prefab, script, and material references.

## Installation

1. Clone or download this repository.
2. Copy the included `Assets` folder into the root of your Unity project. Merge it with the existing `Assets` folder; do not remove the `.meta` files.
3. In Unity, open **Window > Package Manager** and install:
   - ProBuilder
   - Input System
   - Universal RP, if the project is not already using URP
4. Ensure Unity UI/TextMesh Pro is available. If TMP resources are missing, use **Window > TextMeshPro > Import TMP Essential Resources**.
5. Wait for Unity to finish importing and compiling.

## Add the burette to a scene

1. Open `Assets/Burette/Prefabs` in the Project window.
2. Drag `Burette.prefab` into the scene.
3. Ensure the scene has a Camera tagged `MainCamera`. The drag controller finds it automatically when its `Drag Camera` field is empty.
4. Ensure the scene has an `EventSystem` with an Input System UI Input Module so the slider and refill button receive input.
5. Place the burette above the intended receiving container.

## Create a receiving container

The repository deliberately does not provide a beaker. You can use your own beaker, flask, cup, or other container.

### Automatic setup

1. Give the container or one of its parents a name containing `beaker` (case-insensitive), such as `Beaker_50ml`.
2. Add a Collider to the container.
3. Place the collider below the burette outlet and within the configured receiver detection distance.
4. Leave `Auto Configure Named Beakers` enabled on `BuretteController`.

When dispensing begins, the burette detects the collider, adds a `BeakerFillController`, and creates an `Auto Liquid` cylinder at runtime. The default capacity and liquid material come from the burette settings.

### Manual setup

For full control over the receiver:

1. Add `BeakerFillController` to your container.
2. Add or select a child object that represents its liquid.
3. Assign that child Transform to `Liquid Visual`.
4. Set `Capacity ML` and `Starting Volume ML`.
5. Optionally assign a TextMesh Pro label to `Volume Text`.
6. Ensure the container has a Collider positioned beneath the burette outlet.

The liquid visual should be modeled at its full-volume size. `BeakerFillController` scales it vertically according to the current volume.

## Using the burette

1. Enter Play mode.
2. Drag the burette by clicking its body and moving the mouse.
3. Position its outlet above a compatible receiving collider.
4. Move the on-screen slider above `1%` to open the valve.
5. Liquid is dispensed while a valid, non-full receiver is detected beneath the outlet.
6. Return the slider to zero to close the valve.
7. Press **ReFill** to restore the burette to its full capacity.

The reading displays the liquid remaining in the burette in millilitres.

## Main settings

### BuretteController

| Setting | Default | Purpose |
| --- | ---: | --- |
| Burette Capacity ML | 50 | Maximum liquid volume in the burette |
| Drip Threshold | 1 | Slider value above which dispensing can begin |
| Max Flow Rate ML Per Second | 8 | Dispensing speed at a fully open valve |
| Receiver Detection Distance | 1.25 | Maximum downward raycast distance from the outlet |
| Receiver Layers | Everything | Layers that can be detected as receivers |
| Auto Configure Named Beakers | Enabled | Automatically prepares colliders whose hierarchy contains `beaker` |
| Default Beaker Capacity ML | 50 | Capacity assigned during automatic receiver setup |
| Receiver Liquid Material | Included material | Material used for automatically created liquid |

### BuretteDragController

| Setting | Default | Purpose |
| --- | ---: | --- |
| Drag Camera | Automatic | Uses `Camera.main` when unassigned |
| Max Click Distance | 10 | Maximum camera raycast distance for starting a drag |
| Lock Depth | Enabled | Keeps the burette on its current Z plane |
| Constrain Movement | Enabled | Restricts movement to configured horizontal and vertical limits |
| Horizontal Limits | -1.2 to 1.2 | Allowed world-space X range |
| Vertical Limits | -0.15 to 0.5 | Allowed world-space Y range |

Adjust the movement limits to suit your camera framing and scene scale.

## Troubleshooting

### Scripts do not compile

- Install ProBuilder and the Unity Input System through Package Manager.
- Ensure TextMesh Pro and Unity UI are installed.
- Confirm all `.meta` files were copied with their corresponding assets.

### The burette does not drag

- Confirm a Camera is tagged `MainCamera`, or assign it to `Drag Camera` manually.
- Confirm the Input System is enabled in **Project Settings > Player > Active Input Handling**.
- Check that the burette collider is enabled and within `Max Click Distance`.
- Increase or disable the movement constraints if the prefab appears stuck at a limit.

### Liquid does not dispense

- Open the slider beyond the drip threshold.
- Put a Collider directly below the outlet.
- Ensure the receiver is within `Receiver Detection Distance` and its layer is included in `Receiver Layers`.
- For automatic setup, ensure `beaker` appears in the collider object's name or one of its parent names.
- For manual setup, ensure `BeakerFillController` is attached to the collider or one of its parents.
- Confirm the receiver is not already full and the burette is not empty.

### Materials appear pink

The included materials target URP. Configure the project to use the Universal Render Pipeline or convert the materials to the render pipeline used by your project.

### UI does not respond

- Add an `EventSystem` to the scene.
- When using the Input System, add an `InputSystemUIInputModule` to the EventSystem.
- Check that no other UI panel is blocking pointer events.
