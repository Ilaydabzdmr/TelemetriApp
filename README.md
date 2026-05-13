<div align="center">

  # 🚗 TelemetriApp
### Real-Time Wireless Telemetry System for Electric Race Vehicles

[![Platform](https://img.shields.io/badge/Platform-Windows%20Forms-blue?style=flat-square&logo=windows)](https://github.com/Ilaydabzdmr/TelemetriApp)
[![Hardware](https://img.shields.io/badge/Hardware-MCP2515%20%2B%20LoRa%20E22-informational?style=flat-square)](https://github.com/Ilaydabzdmr/TelemetriApp)
[![Protocol](https://img.shields.io/badge/Protocol-CAN%20Bus%20%2F%20UART%20%2F%20LoRa%20RF-9cf?style=flat-square)](https://github.com/Ilaydabzdmr/TelemetriApp)
[![Competition](https://img.shields.io/badge/Teknofest-International%20Efficiency%20Challenge%202024-red?style=flat-square)](https://www.teknofest.org)
[![Team](https://img.shields.io/badge/Team-TeamEfe-orange?style=flat-square)](https://github.com/Ilaydabzdmr/TelemetriApp)

</div>

---

## 📡 About The Project

**TelemetriApp** is a real-time telemetry monitoring application developed for the **International Efficiency Challenge** competition at **Teknofest 2024** by **TeamEfe**.

The system reads live vehicle data from the **MCP2515 CAN Bus module** mounted on the electric race car. This data is then transmitted wirelessly via **LoRa E22 RF modules** from the vehicle to the pit area receiver, where TelemetriApp visualizes and logs everything instantly.

> *Built under competition pressure, designed to perform on race day.*

---

## 🖥️ Screenshots

<table>
  <tr>
    <td align="center"><b>🏠 Home — Live Dashboard</b></td>
    <td align="center"><b>📊 Graphics — Data Visualization</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/Home.png" width="420"/></td>
    <td><img src="screenshots/Graphic.png" width="420"/></td>
  </tr>
  <tr>
    <td align="center"><b>🔌 Port Selection — Connection Screen</b></td>
    <td align="center"><b>ℹ️ About — Project Info</b></td>
  </tr>
  <tr>
   <td><img src="screenshots/Port.png" width="420"/></td>
   <td><img src="screenshots/About.png" width="420"/></td>
  </tr>
</table>

---

## ⚙️ Features

| Feature | Description |
|---|---|
| 📡 Wireless Data | Real-time acquisition via LoRa E22 RF module |
| 🔌 CAN Bus | Direct vehicle data access through MCP2515 |
| 🏎️ Speed | Real-time speed monitoring (km/h) |
| ⚡ Voltage | Battery voltage tracking with circular gauge |
| 🌡️ Temperature | Motor/system temperature monitoring |
| 🔋 Energy | Remaining battery percentage display |
| 💾 CSV Logging | Automatic data recording — `Time; Speed; Voltage; Temperature; Energy` |
| 📈 Graphics | Historical data chart visualization |
| 🖥️ Multi-Screen | Home · Graphics · About · Contacts |

---

## 🔧 Technical Stack

```
Platform   →  Windows Forms (.NET / C#)
Hardware   →  MCP2515 CAN Bus Controller
           →  LoRa E22 (433 / 868 MHz) RF Modules
Protocol   →  CAN Bus → UART → LoRa RF → Serial Port (COM)
Data Log   →  CSV  (Time ; Speed ; Voltage ; Temperature ; Energy)
UI         →  Circular Progress Bars · Live Charts · Multi-Form Navigation
```

---

## 📁 Data Logging Format

Every session is automatically saved as a `.txt / .csv` file:

```
Time ; Speed ; Voltage ; Temperature ; Remaining Energy
250  ;  65   ;   4.9   ;     28      ;        80
500  ;  67   ;   4.8   ;     29      ;        79
...
```

---

## 🏁 Competition

| | |
|---|---|
| **Event** | International Efficiency Challenge |
| **Organization** | Teknofest 2024 |
| **Team** | TeamEfe |
| **Vehicle** | Electric Race Car |
| **Category** | Efficiency & Telemetry |

---

## 📬 Contact

<div align="center">

[![LinkedIn](https://img.shields.io/badge/LinkedIn-Ilayda%20Bozdemir-blue?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/ilayda-b-a68708296/)
[![GitHub](https://img.shields.io/badge/GitHub-Ilaydabzdmr-black?style=for-the-badge&logo=github)](https://github.com/Ilaydabzdmr)

</div>

---

<div align="center">

*Developed with ❤️ for TeamEfe — Teknofest 2024*

</div>
