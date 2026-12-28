# Car Mechanic Simulator 3D

Android-oriented 3D car mechanic and driving simulator prototype built with Unity 6. The repository contains the Unity project source; it is not a prebuilt APK.

## Current prototype features

### Driving
- Four-wheel vehicle physics based on Rigidbody and WheelCollider.
- Detailed procedural exterior trim, workshop service bay, tool storage, overhead lights, safety markings and test-track lane markings.
- Touch controls for throttle, brake, steering, handbrake and clutch.
- Manual transmission with reverse, neutral and six forward ratios.
- Automatic transmission with basic upshift/downshift logic.
- Workshop tuning menu with selectable Standard, Sport and Economy engine configurations, plus Street, Sport and Short-Ratio gearbox setups. Each setup changes engine output, rev limit, fuel use or gear ratios and is saved locally.
- Engine RPM, speed, selected gear, temperature and fuel dashboard with overheating and low-fuel warnings. High temperature accelerates engine wear; overheating reduces torque and eventually shuts the engine down. Engine wear also lowers the effective rev limit and power, while critical engine damage prevents restarting until repaired.
- Engine start/stop control; the engine shuts down when fuel is exhausted.
- 55-litre fuel tank with consumption based on engine load, persistent fuel level and paid refuelling in the workshop.
- Clutch pedal input; shifting without using the clutch increases clutch and gearbox wear. A worn clutch slips under throttle and reduces torque transfer; a critically worn gearbox can reject shifts under load and increases shift delay as condition falls. Unsafe reverse/forward engagement while rolling is blocked, and over-revving downshifts are rejected while recording gearbox and clutch damage.
- Gear ratio, engine condition, clutch wear, gearbox wear and component health affect delivered wheel torque. A worn fuel system reduces fuel delivery and torque while increasing consumption; worn lubrication accelerates internal engine wear and heat, and a critically failed lubrication system stops the engine; exhaust restriction reduces delivered torque. A rev limiter reduces torque near redline; critical overheating shuts the engine down.
- Brake wear reduces braking force; repeated hard braking heats each brake corner independently and causes brake fade until the discs cool. The dashboard and technical report show brake overheating. Suspension wear reduces steering response and tire grip; tire condition below the critical threshold sharply reduces grip.
- Each wheel has its own tire, brake and suspension condition: a damaged or removed component affects that corner's grip, steering stability or braking force instead of applying one averaged value to the whole car.
- Technical inspection hides removed parts without disabling their GameObjects, so installing a replacement while the inspection view is open refreshes its visibility immediately; internal parts remain hidden in normal driving view.

### Workshop and service
- Separate test area and workshop service bay.
- Hydraulic lift control; workshop transfer and lifting are blocked while the car is moving, with status feedback on the HUD.
- Technical inspection mode: hide exterior body and wheel visuals and reveal engine components.
- Visible engine, clutch, gearbox, driveshaft, differential, radiator, oil, fuel, battery, four tire assemblies, four brake assemblies and four suspension assemblies; animated pistons, crankshaft, driveshaft and drive pulley.
- Tap individual visible mechanical, brake, suspension and electrical parts to inspect condition, symptoms and a condition-based written behavior analysis with driving recommendations; route repairs through the paid workshop service menu.
- Scrollable workshop parts list supports the expanded component catalogue.
- Battery condition can prevent engine starting when it becomes critically low.
- Four brake discs/calipers, four suspension struts/control arms and four individual tires have separate condition values. Tire wear accumulates at speed and during cornering; worn or removed tires reduce available grip and make handling less stable.
- Service menu with repair, removal, installation/replacement actions, credits, paid refuelling and lift requirement for component removal/installation.
- Every serviceable component can be upgraded from Standard to Sport or Heavy Duty quality. Sport parts improve performance but wear faster; Heavy Duty parts provide a smaller performance gain and last longer. Quality affects engine/drivetrain output, braking, tire grip or suspension handling as appropriate.
- Removed components are visibly hidden in technical view and disable or weaken their related vehicle systems; missing critical engine/fuel parts stop the engine, while missing brakes or suspension remove their corresponding performance.
- Repair contracts: accept an order for the most worn component, restore it to at least 95% condition and claim a credit reward. Active contract progress is saved.
- Part condition, replacement history, drivetrain wear, fuel, transmission mode, active repair contract and service credits are saved locally with PlayerPrefs.

### Diagnostics and simulation
- The technical report includes a four-corner inspection summary with separate tire, brake and suspension condition, highlighting worn and critical values.
- Technical report with drivetrain and component condition, including dedicated warnings for critical fuel delivery, lubrication, cooling, electrical, exhaust, clutch and gearbox faults. The report also shows brake-disc temperature and brake fade.
- Diagnostics panel with paid-workshop routing; there is no free repair-all shortcut.
- Pause, slow motion, normal speed and fast-forward controls.
- Wear increases under high RPM, engine lugging (high throttle at low RPM), braking, speed, cornering, clutch slip and other simulated loads. Engine and cooling components accumulate additional heat-related wear; engine output and rev limit fall as the engine degrades. Repeated hard braking heats each brake corner independently and causes brake fade until the discs cool. Component wear changes power delivery, grip, steering, cooling and braking.

## Open in Unity

1. Download the repository as a ZIP or clone it.
2. Open the project folder in Unity Hub.
3. Use Unity 6.0 (the editor version is recorded in ProjectSettings/ProjectVersion.txt).
4. Wait for package import and script compilation.
5. The editor setup script creates Assets/Scenes/Main.unity and adds it to Build Settings if it does not exist.
6. Open Assets/Scenes/Main.unity and press Play.
7. Project setup can also be run from Car Mechanic Simulator 3D → Prepare Project.

The project uses Unity UI (uGUI). The editor setup configures landscape orientation, the Android application identifier, ARM64 architecture, IL2CPP and Android API 26 minimum.

## Android build preparation

Install Android Build Support, Android SDK & NDK Tools and OpenJDK from Unity Hub. Then switch the Unity build target to Android and build an APK from File → Build Profiles (or Build Settings, depending on editor layout).

Before distributing an APK, the project must be opened and compiled in the actual Unity Editor, tested on a physical Android device, and checked for UI layout, touch input, physics stability, frame rate, memory use and device compatibility.

## Known prototype limitations

This is still a development prototype, not a finished commercial game. The car, engine, workshop and environment are assembled from Unity primitive meshes. The installation/replacement action restores the selected component's condition and records replacement history, but does not yet swap a detailed 3D part model. Driving physics and automatic shifting are simplified. There are no production vehicle models, detailed disassembly animations, a full multi-car parts catalogue, story campaign, sound design or final visual effects yet. Workshop repair contracts are a first repeatable job loop, not a complete career campaign. The current source has not yet been compiled or play-tested in Unity; those checks are intentionally deferred until the gameplay implementation is complete.

No APK is published from this repository yet.
