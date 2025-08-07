# 🖥️ NetScanner – Network Device Detection & Management Tool

NetScanner is a desktop application developed using C# WinForms and SQLite that allows users to scan IP subnets, detect online/offline devices in a network, and perform basic actions such as Wake-on-LAN, ping test, and offline device tracking. It is designed to facilitate network management across different company locations.

---

## 📌 Features

- 🔍 **Subnet Scanning** – Pings all IP addresses in a selected subnet to detect active hosts.
- 🌐 **Location-Based Network Organization** – Supports multiple physical locations and subnet groupings.
- 🟢 **Live Device Monitoring** – Shows device status (Online/Offline), last seen time, MAC address, hostname, and additional notes.
- 💾 **Local SQLite Database** – Stores devices, locations, subnets, and history of activity locally.
- 📡 **Wake-on-LAN Support** – Sends WOL packets to remotely wake up offline machines.
- 🔒 **Login Screen** – Basic username/password protection (static credentials for demo).
- 🧑‍💻 **Manually Add Devices** – Ability to add custom devices with or without scanning.
- ⚠️ **Offline Device Highlighting** – Highlights devices that have been offline for more than 3 hours, 6 hours etc.
- 🟣 **User-Friendly Interface** – Clean design with color-coded statuses and intuitive navigation.

---

## 🖼️ Screenshots

### 🔐 Login Screen
<img width="1165" height="807" alt="3" src="https://github.com/user-attachments/assets/0b1211f2-21f4-4b20-826e-6bddb0cc5791" />

### 📋 Location & Subnet Management
<img width="1670" height="901" alt="2" src="https://github.com/user-attachments/assets/85a05634-bcc7-4d1a-96b6-c7d70e114560" />


### 📊 Live Device Status
<img width="1918" height="1020" alt="1" src="https://github.com/user-attachments/assets/940fd941-5cb3-4eac-9d07-ef5ad9192026" />

---

## 🗃️ Technologies Used

| Layer            | Technology                     |
|------------------|--------------------------------|
| UI               | C# WinForms                    |
| Backend Logic    | C#                             |
| Database         | SQLite                         |
| Network          | Ping, ARP, Wake-on-LAN (UDP)   |
| UI Styling       | Custom colors and rounded buttons using GDI32.dll |
| Data Structure   | Relational tables: Locations, Subnets, Devices |

---

## 📂 Folder Structure

```bash
NetScanner/
│
├── /bin/               # Compiled outputs
├── /obj/               # Build cache
├── /screenshots/       # UI screenshots (for README)
├── LoginForm.cs        # Login screen logic
├── Form1.cs            # Main form and interface
├── netscanner.db # Clean sample DB (no real IPs)
├── README.md           # This file
└── .gitignore
