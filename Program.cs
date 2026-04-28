

using System;
using System.Collections.Generic;


namespace HMS_OOP_version
{
    internal class Program
    {
        static List<Patient> patients = new List<Patient>();
        static List<Doctor> doctors = new List<Doctor>();

        static void seedData()
        {
            patients.Add(new Patient("Ali", "Flu", "General", "A+"));
            patients.Add(new Patient("Sara", "Fracture", "Ortho", "O-"));

            doctors.Add(new Doctor("Dr. Noor", 5));
        }
        static public void displayMenu()
        {

            Console.WriteLine("===== Healthcare Management System =====");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1.  Register New Patient");
            Console.WriteLine("2.  Admit Patient");
            Console.WriteLine("3.  Discharge Patient");
            Console.WriteLine("4.  Search Patient");
            Console.WriteLine("5.  List All Admitted Patients");
            Console.WriteLine("6.  Transfer Patient to Another Doctor");
            Console.WriteLine("7.  View Most Visited Patients");
            Console.WriteLine("8.  Search Patients by Department");
            Console.WriteLine("9.  Billing Report");
            Console.WriteLine("10. Add Doctor");
            Console.WriteLine("11. Doctor Salary Report");
            Console.WriteLine("12. Exit");


        }

        public static void RegisterPatient()
        {
            Console.WriteLine("Enter patient name: ");
            string name = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the diagnose: ");
            string diagnose = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the department: ");
            string department = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the blood type: ");
            string blood = Console.ReadLine().ToUpper();


            patients.Add(new Patient(name, diagnose, department, blood));




        }

        public static Patient SearchPatient(string name)
        {

            for (int i = 0; i < patients.Count(); i++)
            {
                if (patients[i].Name == name)
                {
                    return patients[i];
                }

            }

            return null;
        }

        static void TransferPatientDoctor()
        {
            Console.Write("Enter current doctor name: ");
            string currentDoctor = (Console.ReadLine() ?? "").Trim();

            Console.Write("Enter new doctor name: ");
            string newDoctor = (Console.ReadLine() ?? "").Trim();

            if (currentDoctor.Equals(newDoctor, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("New doctor must be different from current doctor");
                return;
            }

            // search for new doctor
            int newDoctorIndex = -1;

            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].Equals(newDoctor, StringComparison.OrdinalIgnoreCase))
                {
                    newDoctorIndex = i;
                    break;
                }
            }

            if (newDoctorIndex == -1)
            {
                Console.WriteLine("New doctor not found in system");
                return;
            }

            bool found = false;

            for (int i = 0; i < name.Count; i++)
            {
                if (Admitted[i] &&
                    AssignedDoctors[i].Equals(currentDoctor, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;

                    // update slots
                    if (AvailableSlots[newDoctorIndex] <= 0)
                    {
                        Console.WriteLine("No available slots for new doctor");
                        return;
                    }

                    AssignedDoctor[i] = doctors[newDoctorIndex];

                    AvailableSlots[newDoctorIndex]--;
                    VisitCount[newDoctorIndex]++;

                    Console.WriteLine("Patient: " + patients[i]);
                    Console.WriteLine("Transferred to: " + doctors[newDoctorIndex]);

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("No admitted patients found under this doctor");
            }
        }
        public static void PrintPatientInformation(Patient p)
        {
            p.PrintInformation();
            //  patients[0].PrintInformation();
        }


        public static void AdmittPatient()
        {


            Console.WriteLine("enter patient Name:");
            string AdmittedName = Console.ReadLine();
            Patient AdmittedResult = SearchPatient(AdmittedName);

            if (AdmittedResult == null)
            {
                Console.WriteLine("patient not found");
            }
            else
            {
                Console.WriteLine("Enter doctor name:");
                string dname = Console.ReadLine();

                AdmittedResult.Admit(dname);
                Console.WriteLine("admitt successfully.");

            }




        }
        public static void dischargePatient()
        {


            Console.WriteLine("enter patient Name:");
            string dischagredName = Console.ReadLine();
            Patient DischargeResult = SearchPatient(dischagredName);

            if (DischargeResult == null)
            {
                Console.WriteLine("patient not found");
            }
            else
            {

                DischargeResult.Discharge(doctors);
                Console.WriteLine("Discharge successfully.");
            }




        }
        static void ListAdmittedPatients()
        {
            Console.WriteLine("=== Admitted Patients ===");

            bool found = false;

            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].IsAdmitted)
                {
                    Console.WriteLine("Name: " + patients[i].Name +
                                      " | ID: " + patients[i].Id +
                                      " | Diagnosis: " + patients[i].Diagnosis +
                                      " | Doctor: " + patients[i].AssignedDoctor);

                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No admitted patients");
        }

        static void ViewMostVisitedPatients()
        {
            Console.WriteLine("Most Visited Patients:");
            Console.WriteLine("----------------------------------------");

            bool found = false;

            int[] tempVisits = new int[100];

            for (int i = 0; i < patients.Count; i++)
            {
                tempVisits[i] = visitCount[i];
            }

            for (int pass = 0; pass < patients.Count; pass++)
            {
                int maxIndex = -1;
                int maxValue = -1;

                for (int i = 0; i < patients.Count; i++)
                {
                    if (tempVisits[i] > maxValue)
                    {
                        maxValue = tempVisits[i];
                        maxIndex = i;
                    }
                }

                if (maxIndex == -1 || maxValue == -1)
                    break;

                Console.WriteLine(
                    "ID: " + id[maxIndex] +
                    " | Name: " + patients[maxIndex] +
                    " | Visits: " + tempVisits[maxIndex]
                );

                tempVisits[maxIndex] = -1;
                found = true;
            }

            if (!found)
            {
                Console.WriteLine("No visit data available");
            }
        }
        static void SearchByDepartment()
        {
            Console.Write("Enter department name: ");
            string searchDept = Console.ReadLine() ?? "".Trim();

            bool found = false;

            Console.WriteLine("Patients in department:");
            Console.WriteLine("----------------------------------------");

            for (int i = 0; i < patients.Count; i++)
            {
                if (Department[i].IndexOf(searchDept, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found = true;

                    string status = IsAdmitted[i] ? "Admitted" : "Not Admitted";

                    string diagDisplay = Diagnosis[i].Length > 15
                        ? Diagnosis[i].Substring(0, 15) + "..."
                        : diagnoses[i];

                    Console.WriteLine("ID: " + patientIDs[i] + " | Name: " + patients[i] + " | Diagnoses: " + diagnoses[i] +
                                       " | Status: " + status + " | Blood Type: " + BloodType[i]);




                }
            }

            if (!found)
            {
                Console.WriteLine("No patients found in this department");
            }
        }

        static void BillingReport()
        {
            Console.WriteLine("1. System-wide total, min, max");
            Console.WriteLine("2. Individual patient");
            Console.Write("Choose: ");

            int option;

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            // 🔹 Part 1: System-Wide Report
            if (option == 1)
            {
                if (billingAmounts.Count == 0)
                {
                    Console.WriteLine("No billing data available");
                    return;
                }

                double total = 0;
                double min = 0;
                double max = 0;
                bool firstValidMin = true;

                for (int i = 0; i < patients.Count; i++)
                {
                    double bill = billingAmounts[i];

                    total += bill;

                    if (bill > max)
                    {
                        max = bill;
                    }

                    if (bill != 0)
                    {
                        if (firstValidMin)
                        {
                            min = bill;
                            firstValidMin = false;
                        }
                        else if (bill < min)
                        {
                            min = bill;
                        }
                    }
                }

                Console.WriteLine("===== System-wide Report =====");
                Console.WriteLine("Total billing: " + total);
                Console.WriteLine("Minimum billing: " + min);
                Console.WriteLine("Maximum billing: " + max);
            }

            // 🔹 Part 2: Individual Patient
            else if (option == 2)
            {
                Console.WriteLine("===== Individual Patient Report =====");

                Console.Write("Enter Patient ID or Name: ");
                string input = (Console.ReadLine() ?? "").Trim();

                int index = SearchPatient(input);

                if (index == -1)
                {
                    Console.WriteLine("Not found");
                    return;
                }

                if (index >= billingAmounts.Count)
                {
                    Console.WriteLine("No billing data for this patient");
                    return;
                }

                Console.WriteLine("Billing: " + billingAmounts[index]);

                // Random discount
                Random rng = new Random();
                int discountPct = rng.Next(5, 21);

                double discounted = billingAmounts[index] * (1 - discountPct / 100.0);
                discounted = Math.Round(discounted, 2);

                Console.WriteLine("Discount applied: " + discountPct + "%");
                Console.WriteLine("Amount after discount: " + discounted + " OMR");
            }
        }

        static void AddDoctor()
        {
            Console.Write("Enter doctor full name: ");
            string name = (Console.ReadLine() ?? "").Trim();

            if (name == "")
            {
                Console.WriteLine("Invalid name. Doctor not registered.");
                return;
            }

            Console.Write("Enter available slots: ");
            string slotInput = (Console.ReadLine() ?? "").Trim();

            int slots;

            if (!int.TryParse(slotInput, out slots) || slots < 1)
            {
                Console.WriteLine("Invalid slot count. Doctor not registered.");
                return;
            }


            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].ToLower == name.ToLower)
                {
                    Console.WriteLine("Doctor already exists in the system.");
                    return;
                }
            }

            static void DoctorSalaryReport()
            {
                if (doctors.Count == 0)
                {
                    Console.WriteLine("No doctors registered in the system.");
                    return;
                }

                Console.WriteLine("Doctor Salary Report:");
                Console.WriteLine("----------------------------------------");

                double highestSalary = 0;
                int highestIndex = -1;

                for (int i = 0; i < doctors.Count; i++)
                {
                    double salary = 300 + (doctorVisitCount[i] * 15);
                    salary = Math.Round(salary, 2);

                    if (salary > highestSalary)
                    {
                        highestSalary = salary;
                        highestIndex = i;
                    }

                    Console.WriteLine($"Salary: {salary:F2} OMR");

                    Console.WriteLine(doctors[i] + "  Visits: " + doctorVisitCount[i] +
                        "  Available Slots: " + AvailableSlots[i] + "  Salary: " + salary + " OMR");



                }

                Console.WriteLine("----------------------------------------");

                Console.WriteLine("Highest earning doctor: " + doctors[highestIndex] + " — " + Convert.ToString(highestSalary) + "OMR");





            }


            static bool ExitSystem()
            {
                Console.WriteLine("Are you sure you want to exit? (true/false)");
                string confirm = Console.ReadLine() ?? "".Trim();

                if (confirm.ToLower() == "true")
                {
                    Console.WriteLine("Exiting system...");
                    return true;
                }

                Console.WriteLine("Returning to menu...");
                return false;
            }

            static void Main(string[] args)
            {
                seedData();

                bool exit = false;

                while (exit == false)
                {

                    displayMenu();


                    Console.WriteLine("choose option");
                    int choice = 0;

                    try
                    {
                        choice = int.Parse((Console.ReadLine() ?? "").Trim());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input. Please enter a number.");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            RegisterPatient();
                            break;

                        case 2:
                            AdmittPatient();
                            break;
                        case 3:
                            dischargePatient();
                            break;

                        case 4://search patient

                            Console.WriteLine("enter patient Name:");
                            string searchName = Console.ReadLine();
                            Patient searchResult = SearchPatient(searchName);

                            if (searchResult == null)
                            {
                                Console.WriteLine("patient not found");
                            }
                            else
                            {
                                PrintPatientInformation(searchResult);


                            }

                            break;
                        case 5:
                            ListAdmittedPatients();
                            break;

                        case 6://Transfer Patient to Another Doctor
                            TransferPatientDoctor();
                            break;

                        case 7:
                            ViewMostVisitedPatients();
                            break;

                        case 8:
                            SearchByDepartment();
                            break;

                        case 9:
                            BillingReport();
                            break;

                        case 10:
                            AddDoctor();
                            break;

                        case 11:
                            DoctorSalaryReport();
                            break;

                        case 12:
                            bool exiting = ExitSystem();

                            if (exit)
                            {
                                return;
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }





    }







    //Patient Class
    class Patient
    {
        public string Id;
        public string Name;
        public string Diagnosis;
        public string Department;
        public string BloodType;
        public bool IsAdmitted;
        public string AssignedDoctor;
        public string doctorVisitCount;
        public double billingAmounts;
        public DateTime lastVisitDate;
        public DateTime lastDischargeDate;
        public int daysInHospital;

        private static int patientCount = 1;


        public Patient()
        {

        }
        public Patient(string name, string diagnosis, string department, string bloodType)
        {
            Id = "P" + patientCount.ToString("D3");
            patientCount++;

            Name = name;
            Diagnosis = diagnosis;
            Department = department;
            BloodType = bloodType;

            IsAdmitted = false;
        }

        public void Admit(string dname)
        {
            IsAdmitted = true;
            AssignedDoctor = dname;
        }


        public void Discharge(List<Doctor> doctors)
        {
            IsAdmitted = false;
            AssignedDoctor = null;
        }

        public void PrintInformation()
        {

            Console.WriteLine("Name :" + Name);

            Console.WriteLine("Id :" + Id);

            Console.WriteLine("diagnose :" + Diagnosis);

            Console.WriteLine("department :" + Department);

            Console.WriteLine("assigned Doctor :" + AssignedDoctor);


        }
    }



    // Doctor Class
    class Doctor
    {
        public string Dname;
        public int AvailableSlots;
        public int doctorVisitCount;


        public Doctor()
        {
        }
        public Doctor(string name, int slots)
        {
            Dname = name;
            AvailableSlots = slots;
            doctorVisitCount = 0;
        }

    }
}