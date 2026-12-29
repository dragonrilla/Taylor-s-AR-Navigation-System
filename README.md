# **Taylor's Navigation System**<br />
An Augmented Reality (AR) indoor navigation application developed using Unity, designed to explore indoor navigation within Taylor's University, specifically Block D Level 2.

## **Project Overview**<br />
Taylor's Navigation System is an AR-based indoor navigation prototype that uses a manually modelled 3D representation of Taylor's University Block D to provide users with a visual navigation experience. The mobile application explores the use of Augmented Reality (AR) and Bluetooth Low Energy (BLE) beacon-based positioning as complementary technologies for indoor navigation, where conventional GPS positioning may be less reliable.

## **Project Background**<br />
This project was developed as part of the **MMD60204 Experiential Design** assessment during the April Semester 2026.
It serves as an academic exploration of Augmented Reality (AR) experiences, focusing on the use of Unity and Vuforia technologies to create interactive AR environments and enable spatial tracking of the surrounding environment.

## **Supported Navigation Areas**<br />
The current prototype supports navigation within Block D, Level 2 of Taylor's University.
The manually modelled 3D environment covers the following locations:
- **Classrooms:** D2.01, D2.02, D2.03, D2.04 and D2.05.
- **Lecture Theatre**: LT26.
- **Faculty of Innovation and Technology (FIT).**
- **Faculty of Social Sciences and Leisure Management (FSLM).**

Navigation is currently limited to these selected areas and does not cover the entirety of Block D or other floors and buildings.

## **Features and Implementation**<br />
**1. Augmented Reality Navigation**<br />
- Utilises AR technology to provide an interactive indoor navigation experience.
- Incorporates a manually modelled 3D representation of Taylor's University Block D.
- Allows users to navigate selected locations within Level 2 through an AR interface.

**2. Bluetooth Low Energy (BLE) Beacon Positioning**<br />
- Includes a preliminary BLE beacon-based positioning implementation.
- Explores the use of Bluetooth beacon signals and received signal strength to estimate the user's proximity to different locations.
- Designed to supplement AR tracking and assist with user location recovery when AR tracking is disrupted.

**Implementation Status:** The BLE functionality has been implemented at the code and scene-configuration level, but has not yet undergone real-world testing and validation. Its practical reliability and positioning accuracy remain unverified.

## **Technologies Used**<br />
- **Unity** – Application development and scene management.
- **C#** – Application logic, navigation systems and BLE-related scripts.
- **Vuforia Engine** – Augmented Reality functionality.
- **Bluetooth Low Energy (BLE)** – Supplementary indoor positioning implementation.
- **Google ARCore** – Supported Android AR platform.

## **Limitations**<br />
- Navigation is currently restricted to selected locations within Block D, Level 2.
- Other floors, buildings and university facilities are not included.
- BLE beacon-based positioning has not been validated through real-world testing.
- AR tracking performance may be affected by environmental conditions, including lighting, visual obstructions and changes in the surroundings.
- The application requires an ARCore-compatible Android device.

## **Installation and Device Compatibility**<br />
An Android APK is provided under the GitHub Releases section.

### **Installation Instructions**<br />
1. Download the APK from the latest release.
2. Ensure that your Android device supports Google ARCore.
3. Install or update Google Play Services for AR if required.
4. Install the downloaded APK.
5. Launch the application.
   
### **AR Device Compatibility**<br />
This application requires an ARCore-compatible Android smartphone to support its Augmented Reality features.
Not all Android devices support ARCore. Before installing the application, you can check whether your device is listed on Google's official supported devices list:
- Google ARCore – Supported Devices: https://developers.google.com/ar/devices
- Google Play Services for AR: https://play.google.com/store/apps/details?id=com.google.ar.core

## **Application Screenshots**<br />
<img width="200" height="auto" alt="SearchInLandingPage" src="https://github.com/user-attachments/assets/7479679b-f2cd-4a6f-9a99-f8a9ac9d8914" />
<img width="200" height="auto" alt="2DView" src="https://github.com/user-attachments/assets/559cb026-88f9-4cef-a50f-04b7a138a662" />
<img width="200" height="auto" alt="3DView" src="https://github.com/user-attachments/assets/60301903-917e-4b71-8f18-5ed899cff2b3" />
<img width="200" height="auto" alt="AR View" src="https://github.com/user-attachments/assets/1107864c-9b4c-48c4-bcaf-13bbe9d7489d" />


_Developed for academic and portfolio purposes. This project represents an early prototype and is not intended to be used as a fully validated indoor navigation system._
