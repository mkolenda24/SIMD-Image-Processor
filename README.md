# High-Performance SIMD Image Processor

![Language](https://img.shields.io/badge/Language-C%23%20%7C%20C%2B%2B%20%7C%20Assembly-blue)
![Platform](https://img.shields.io/badge/Platform-Windows%20(x64)-lightgrey)
![Technology](https://img.shields.io/badge/Tech-SIMD%20(AVX%2FSSE)-orange)
![Framework](https://img.shields.io/badge/Framework-.NET%2010.0-purple)

## 📌 Project Overview

This project is a high-performance image processing application designed to modify color saturation in real-time. The core objective is to demonstrate the power of **low-level hardware optimization** using **Assembly (x64)** and **SIMD vector instructions** compared to a standard C++ implementation.

The solution operates on a **Hybrid Architecture**:

1. **C# (.NET 10.0):** Manages the UI, multithreading, and memory locking.
2. **C++ (MSVC):** Implements the reference algorithm (floating-point RGB ↔ HSL conversion).
3. **Assembly (MASM):** Implements the highly optimized version using **SIMD registers (XMM)** for parallel pixel processing.

## 🚀 Key Features

- **Vectorization (SIMD):** Direct usage of assembly instructions to process multiple pixels in a single CPU cycle.
- **Multithreading:** Custom chunk-based decomposition using C# `Parallel.For` to utilize all logical CPU cores.
- **Interop (P/Invoke):** Efficient communication between managed (.NET) and unmanaged (Native) memory.
- **Modern Project Format:** Utilizes the new `.slnx` solution format for improved performance and readability.

## ⚙️ Architecture

The application is split into three distinct modules:

| Module | Language | Role |
|--------|----------|------|
| **SaturationModifier** | C# (WinForms) | Host Application. Handles Image I/O, Thread Pool, and Benchmarking. |
| **SaturationCpp** | C++ | Reference Library. Standard implementation of the saturation algorithm. |
| **SaturationAsm** | Assembly x64 | Optimized Library. Critical path optimization using SIMD. |

### Data Flow Diagram

```mermaid
graph TD
    UI[User Interface] -->|Load Image| Manager[Thread Manager C#]
    Manager -->|Lock Bits| RAM[System Memory]
    Manager -->|Split Tasks| Core1[Core 1]
    Manager -->|Split Tasks| Core2[Core 2]
    Manager -->|Split Tasks| CoreN[Core N]
    
    Core1 -->|Call DLL| ASM[Assembly / SIMD Engine]
    Core2 -->|Call DLL| ASM
    CoreN -->|Call DLL| ASM
    
    ASM -->|Write Pixels| RAM
    RAM -->|Unlock Bits| UI
```

## 📊 Performance Benchmark

**Test environment:** Intel Core i5, 4K Resolution Image (3840x2160)

| Engine | Execution Time | Speedup |
|--------|---|---|
| C++ (Standard FPU) | ~145 ms | 1.0x (Baseline) |
| Assembly (SIMD) | ~72 ms | ~2.0x Faster |

> **Note:** Performance gains depend on the specific CPU architecture and instruction set support.

## 🛠️ Build Instructions

To compile this project, you need the latest Visual Studio (supporting .slnx format) with "Desktop development with C++" workload.

### Clone the repository

```bash
git clone https://github.com/mkolenda24/SIMD-Image-Processor.git
```

### Open the Solution

1. Launch `SaturationModifier.slnx` in Visual Studio.

### Enable MASM (Critical)

1. Right-click on the `SaturationAsm` project.
2. Select **Build Dependencies** → **Build Customizations**.
3. Ensure `masm` is checked.

### Configuration

1. Set platform to **x64** (Required for Assembly code).
2. Set configuration to **Release**.

### Build

- Press **Ctrl + Shift + B** to build the solution.

## 📝 Usage

1. Launch the application.
2. Load an image file.
3. Adjust the saturation slider.
4. Compare performance metrics between implementations.

## 🔧 Technologies Used

- **C#:** Windows Forms UI and threading orchestration
- **C++:** Cross-platform reference implementation
- **Assembly (x64/MASM):** SIMD optimization with AVX/SSE instructions
- **.NET 10.0:** Modern runtime environment

## 📜 License

This project is provided as-is for educational and demonstration purposes.
