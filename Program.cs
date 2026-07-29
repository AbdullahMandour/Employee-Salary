// See https://aka.ms/new-console-template for more information

//using System.Reflection.Metadata.Ecma335;

//printM("Welcome to MUST");

//void printM(string msg)
//{
//    Console.WriteLine("================================");
//    Console.WriteLine(msg);
//    Console.WriteLine("================================");
//}

//int madNumber;
//Console.WriteLine("number of mads:");
//madNumber = Convert.ToInt32(Console.ReadLine());

//int total = 0;

//for (int i = 1; i <= madNumber; i++)
//{
//    Console.WriteLine($"Enter mad {i} :");
//    int mad = Convert.ToInt32(Console.ReadLine());
//    total += mad;
//}

//Console.WriteLine($"Summation of mads = {total}");

//double avg = total / (double)madNumber;
//Console.WriteLine($"Average of mads = {avg}");









//-------------------------------------------------
//-all-student-subject-avarage
//    int studentcount, subjectCount;
//Console.WriteLine("Enter the number of students:");
//studentCount=Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter the number of subjects:");
//subjectCount=Convert.ToInt32(Console.ReadLine());

//for(int i=1;i<= studentCount; i++)
//{
//    Console.WriteLine("Plese enter Studentname :----> ");
//    string StudentName=Console.ReadLine();

//    double totalMarks = 0;
//    for(int j=1;j<= subjectCount;j++)
//    {
//               Console.WriteLine($"Enter marks for Subject {j} of {StudentName}:");
//        double marks = Convert.ToDouble(Console.ReadLine());
//        totalMarks += marks;    
//    }
//    double averageMarks = totalMarks / subjectCount;
//    Console.WriteLine($"Average marks for {StudentName}: {averageMarks}");
//    if( averageMarks > 50 )
//        {
//        Console.WriteLine($"Congratulations! {StudentName} passed the exam with an average score of {averageMarks}%.");
//    }
//    else
//    {
//        Console.WriteLine($"Sorry, {StudentName} failed the exam with an average score of {averageMarks}%.");
//    }
//}

//==================================================

////--------------------
//Console.WriteLine("Hello, World!");

////mad1
//int mad1, mad2, mad3;

////read
//Console.WriteLine("Enter first Mad1:");
//mad1 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter second Mad2:");
//mad2 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter third Mad3:");
//mad3 = Convert.ToInt32(Console.ReadLine());

//double AVG = ((mad1 + mad2 + mad3) / 3.0);

//if (AVG > 50)
//{
//    Console.WriteLine("Congratulations! You passed the exam with an average score of " + AVG + "%.");
//}
//else
//{
//    Console.WriteLine("Sorry, you failed the exam with an average score of " + AVG + "%.");
//}




//--------------------------------------------ك


////Employee - Salary - Example
//int employeeCount=0;
//Console.WriteLine("Enter the number of employees:");
//employeeCount = Convert.ToInt32(Console.ReadLine());
//printM("Welcome to Employee Salary Calculator");
//readnNmbnerAndSalary();
//readHours();

//void printM(string msg)
//{
//    Console.WriteLine("================================");
//    Console.WriteLine(msg);
//    Console.WriteLine("================================");
//}   
//void readnNmbnerAndSalary()
//{
//    for (int i = 1; i <= employeeCount; i++)
//    {
//        Console.WriteLine($"Enter Employee {i} Name:");
//        string employeeName = Console.ReadLine();
//        Console.WriteLine($"Enter Employee {i} Salary:");
//        double salary = Convert.ToDouble(Console.ReadLine());


//    }

//}

//double[] readHours()
//{
//    double[] hoursWorkedArray = new double[employeeCount];//مصفوفة فيها عدد خانات = عدد الموظفين
//    for (int i = 1; i <= employeeCount; i++)
//    {
//        Console.WriteLine("Enter the number of hours worked:");
//        hoursWorkedArray[i - 1] = Convert.ToDouble(Console.ReadLine());
//    }
//        return hoursWorkedArray;
// }
////chick if the employee worked more than 40 hours and calculate overtime pay
//double calculateOvertimePay(double hoursWorked, double salary)
//{
//    double overtimePay = 0;
//    if (hoursWorked > 40)
//    {
//        double overtimeHours = hoursWorked - 40;
//        overtimePay = overtimeHours * (salary / 40) * 1.5; // Assuming overtime pay is 1.5 times the regular hourly rate
//    }

//    return overtimePay;
//}
//=================================================
//بالمثود
int employeeCount;

printM("Employee Salary System");

employeeCount = readEmployeeCount();

string[] names = new string[employeeCount];
double[] salaries = new double[employeeCount];
double[] hours = new double[employeeCount];

// read data
readEmployees(names, salaries, hours);

// process + print
printEmployees(names, salaries, hours);


void printM(string msg)
{
    Console.WriteLine("================================");
    Console.WriteLine(msg);
    Console.WriteLine("================================");
}

int readEmployeeCount()
{
    Console.WriteLine("Enter number of employees:");
    return Convert.ToInt32(Console.ReadLine());
}

void readEmployees(string[] names, double[] salaries, double[] hours)
{
    for (int i = 0; i < names.Length; i++)
    {
        Console.WriteLine($"Employee {i + 1} Name:");
        names[i] = Console.ReadLine();

        Console.WriteLine($"Employee {i + 1} Salary:");
        salaries[i] = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Employee {i + 1} Hours:");
        hours[i] = Convert.ToDouble(Console.ReadLine());
    }
}

void printEmployees(string[] names, double[] salaries, double[] hours)
{
    for (int i = 0; i < names.Length; i++)
    {
        double overtime = calculateOvertimePay(hours[i], salaries[i]);
        double totalSalary = salaries[i] + overtime;

        Console.WriteLine("================================");
        Console.WriteLine($"Name: {names[i]}");
        Console.WriteLine($"Salary: {salaries[i]}");
        Console.WriteLine($"Hours: {hours[i]}");
        Console.WriteLine($"Overtime: {overtime}");
        Console.WriteLine($"Total Salary: {totalSalary}");
    }
}

double calculateOvertimePay(double hoursWorked, double salary)
{
    if (hoursWorked > 40)
    {
        double overtimeHours = hoursWorked - 40;
        return overtimeHours * (salary / 40) * 1.5;
    }

    return 0;
}