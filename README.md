# Employee-Salary
A simple C# console application that manages employee data and calculates overtime pay and total salaries based on working hours.
//==============================================================================================================================================
```mermaid
flowchart TD
    Start([Main Program Entry]) --> Header[Print Header Banner]
    Header --> GetCount[/Read Employee Count/]
    GetCount --> InitArrays[Initialize Names, Salaries & Hours Arrays]
    
    InitArrays --> ReadLoop[Loop: Read Each Employee Data]
    
    subgraph ReadLoopSection [Data Input Process]
        ReadLoop --> ReadName[/Read Name/]
        ReadName --> ReadSalary[/Read Base Salary/]
        ReadSalary --> ReadHours[/Read Hours Worked/]
    end

    ReadLoopSection --> ProcessLoop[Loop: Process & Display Each Employee]

    subgraph ProcessLoopSection [Calculation & Output Process]
        ProcessLoop --> CheckOvertime{Hours Worked > 40?}
        CheckOvertime -- Yes --> CalcOvertime[Calculate Overtime Pay: Overtime Hours * Hourly Rate * 1.5]
        CheckOvertime -- No --> ZeroOvertime[Overtime Pay = 0]
        
        CalcOvertime --> CalcTotal[Total Salary = Base Salary + Overtime Pay]
        ZeroOvertime --> CalcTotal
        
        CalcTotal --> PrintDetails[/Print Name, Salary, Hours, Overtime & Total/]
    end

    ProcessLoopSection --> End([End Program Execution])
```
