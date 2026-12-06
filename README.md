# 💼 Employee-Salary

<p align="center"><strong>A C# console application for employee salary calculations, including overtime pay.</strong></p>

<p align="center">
<img src="https://img.shields.io/badge/C%23-Programming-239120?style=for-the-badge&logo=csharp&logoColor=white" />
<img src="https://img.shields.io/badge/Type-Console%20App-333333?style=for-the-badge" />
<img src="https://img.shields.io/badge/Focus-Arrays%20%26%20Loops-0A7EA4?style=for-the-badge" />
</p>

## ✨ Features
- Read the number of employees.
- Collect each employee's name, base salary, and hours worked.
- Detect overtime when hours exceed 40.
- Calculate overtime pay using the hourly rate multiplied by 1.5.
- Display base salary, hours, overtime pay, and total salary.

## 🧮 Calculation flow
```mermaid
flowchart TD
 A([Start]) --> B[Read employee data]
 B --> C{Hours worked > 40?}
 C -->|Yes| D[Calculate overtime hours]
 C -->|No| E[Overtime = 0]
 D --> F[Calculate total salary]
 E --> F
 F --> G[Display employee summary]
 G --> H([Next employee / End])
```

## 🧠 Concepts practiced
- Arrays and loops
- Conditional logic
- Input and output
- Arithmetic calculations
- Breaking a problem into steps

## ▶️ Run
Open the project in Visual Studio and run it, or execute `dotnet run` from its project directory.

## 👨‍💻 Author
**Abdullah Mandour** · [GitHub](https://github.com/AbdullahMandour)
