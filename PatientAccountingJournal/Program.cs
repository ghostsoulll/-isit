using System;
using System.Collections.Generic;


class Rooms
{
    public int Id;
    public int Number;      
}


class Doctors
{
    public int Id;
    public string FullName;
    public string Specialization;   
}


class Patients
{
    public int Id;
    public string Name;
    public int RoomId;       
    public int DoctorId;     
}


class PatState
{
    public int Id;
    public int PatientId;
    public double Temperature;   
    public string Pressure;      
    public string Diagnosis;     
    public DateTime Date;        
}

class Program
{
    static void Main()
    {
        List<Rooms> roomsList = new List<Rooms>();
        List<Doctors> doctorsList = new List<Doctors>();
        List<Patients> patientsList = new List<Patients>();
        List<PatState> statesList = new List<PatState>();

        int nextRoomId = 1;
        int nextDoctorId = 1;
        int nextPatientId = 1;
        int nextStateId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("ЖУРНАЛ УЧЁТА БОЛЬНЫХ");
            Console.WriteLine("1. Добавить палату");
            Console.WriteLine("2. Добавить врача");
            Console.WriteLine("3. Добавить больного");
            Console.WriteLine("4. Добавить состояние больного");
            Console.WriteLine("5. Вывести параметры состояния заданного больного");
            Console.WriteLine("6. Подсчитать количество больных в заданной палате");
            Console.WriteLine("7. Подсчитать количество больных у заданного врача");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                Rooms newRoom = new Rooms();
                newRoom.Id = nextRoomId++;
                Console.Write("Номер палаты: ");
                newRoom.Number = int.Parse(Console.ReadLine());
                roomsList.Add(newRoom);
                Console.WriteLine("Палата добавлена!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                Doctors newDoctor = new Doctors();
                newDoctor.Id = nextDoctorId++;
                Console.Write("ФИО врача: ");
                newDoctor.FullName = Console.ReadLine();
                Console.Write("Специализация: ");
                newDoctor.Specialization = Console.ReadLine();
                doctorsList.Add(newDoctor);
                Console.WriteLine("Врач добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                
                if (roomsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте хотя бы одну палату!");
                    Console.ReadKey();
                    continue;
                }
                if (doctorsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте хотя бы одного врача!");
                    Console.ReadKey();
                    continue;
                }

                Patients newPatient = new Patients();
                newPatient.Id = nextPatientId++;
                Console.Write("ФИО больного: ");
                newPatient.Name = Console.ReadLine();

                
                Console.WriteLine("\nСписок палат:");
                foreach (Rooms r in roomsList)
                {
                    Console.WriteLine($"ID: {r.Id} | Номер палаты: {r.Number}");
                }
                Console.Write("Введите ID палаты: ");
                int roomId = int.Parse(Console.ReadLine());

                bool roomExists = false;
                foreach (Rooms r in roomsList)
                {
                    if (r.Id == roomId)
                    {
                        roomExists = true;
                        break;
                    }
                }
                if (!roomExists)
                {
                    Console.WriteLine("Палата с таким ID не найдена!");
                    Console.ReadKey();
                    continue;
                }
                newPatient.RoomId = roomId;

                
                Console.WriteLine("\nСписок врачей:");
                foreach (Doctors d in doctorsList)
                {
                    Console.WriteLine($"ID: {d.Id} | {d.FullName} ({d.Specialization})");
                }
                Console.Write("Введите ID врача: ");
                int doctorId = int.Parse(Console.ReadLine());

                bool doctorExists = false;
                foreach (Doctors d in doctorsList)
                {
                    if (d.Id == doctorId)
                    {
                        doctorExists = true;
                        break;
                    }
                }
                if (!doctorExists)
                {
                    Console.WriteLine("Врач с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }
                newPatient.DoctorId = doctorId;

                patientsList.Add(newPatient);
                Console.WriteLine("Больной добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "4")
            {
                if (patientsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте больных!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок больных:");
                foreach (Patients p in patientsList)
                {
                    Console.WriteLine($"ID: {p.Id} | ФИО: {p.Name}");
                }

                Console.Write("\nВведите ID больного: ");
                int patientId = int.Parse(Console.ReadLine());

                bool patientExists = false;
                foreach (Patients p in patientsList)
                {
                    if (p.Id == patientId)
                    {
                        patientExists = true;
                        break;
                    }
                }
                if (!patientExists)
                {
                    Console.WriteLine("Больной с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                PatState newState = new PatState();
                newState.Id = nextStateId++;
                newState.PatientId = patientId;

                Console.Write("Температура (°C): ");
                newState.Temperature = double.Parse(Console.ReadLine());

                Console.Write("Давление (например, 120/80): ");
                newState.Pressure = Console.ReadLine();

                Console.Write("Диагноз: ");
                newState.Diagnosis = Console.ReadLine();

                newState.Date = DateTime.Now;

                statesList.Add(newState);
                Console.WriteLine("Состояние добавлено!");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (patientsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных больных!");
                    Console.ReadKey();
                    continue;
                }
                if (statesList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных состояний!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок больных:");
                foreach (Patients p in patientsList)
                {
                    Console.WriteLine($"ID: {p.Id} | ФИО: {p.Name}");
                }

                Console.Write("\nВведите ID больного: ");
                int patientId = int.Parse(Console.ReadLine());

                string patientName = "";
                bool patientExists = false;
                foreach (Patients p in patientsList)
                {
                    if (p.Id == patientId)
                    {
                        patientExists = true;
                        patientName = p.Name;
                        break;
                    }
                }
                if (!patientExists)
                {
                    Console.WriteLine("Больной с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                PatState lastState = null;
                foreach (PatState s in statesList)
                {
                    if (s.PatientId == patientId)
                    {
                        if (lastState == null || s.Date > lastState.Date)
                            lastState = s;
                    }
                }

                if (lastState == null)
                {
                    Console.WriteLine($"У больного {patientName} нет записей состояния!");
                }
                else
                {
                    Console.WriteLine($"\nПараметры состояния больного {patientName}:");
                    Console.WriteLine($"Дата осмотра: {lastState.Date}");
                    Console.WriteLine($"Температура: {lastState.Temperature}°C");
                    Console.WriteLine($"Давление: {lastState.Pressure}");
                    Console.WriteLine($"Диагноз: {lastState.Diagnosis}");
                }
                Console.ReadKey();
            }

            
            if (choice == "6")
            {
                if (roomsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных палат!");
                    Console.ReadKey();
                    continue;
                }
                if (patientsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных больных!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок палат:");
                foreach (Rooms r in roomsList)
                {
                    Console.WriteLine($"ID: {r.Id} | Номер палаты: {r.Number}");
                }

                Console.Write("\nВведите ID палаты: ");
                int roomId = int.Parse(Console.ReadLine());

                string roomNumber = "";
                bool roomExists = false;
                foreach (Rooms r in roomsList)
                {
                    if (r.Id == roomId)
                    {
                        roomExists = true;
                        roomNumber = r.Number.ToString();
                        break;
                    }
                }
                if (!roomExists)
                {
                    Console.WriteLine("Палата с таким ID не найдена!");
                    Console.ReadKey();
                    continue;
                }

                int count = 0;
                foreach (Patients p in patientsList)
                {
                    if (p.RoomId == roomId)
                        count++;
                }

                Console.WriteLine($"В палате №{roomNumber} находится {count} больных.");
                Console.ReadKey();
            }

            
            if (choice == "7")
            {
                if (doctorsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных врачей!");
                    Console.ReadKey();
                    continue;
                }
                if (patientsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных больных!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок врачей:");
                foreach (Doctors d in doctorsList)
                {
                    Console.WriteLine($"ID: {d.Id} | {d.FullName} ({d.Specialization})");
                }

                Console.Write("\nВведите ID врача: ");
                int doctorId = int.Parse(Console.ReadLine());

                string doctorName = "";
                bool doctorExists = false;
                foreach (Doctors d in doctorsList)
                {
                    if (d.Id == doctorId)
                    {
                        doctorExists = true;
                        doctorName = d.FullName;
                        break;
                    }
                }
                if (!doctorExists)
                {
                    Console.WriteLine("Врач с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                int count = 0;
                foreach (Patients p in patientsList)
                {
                    if (p.DoctorId == doctorId)
                        count++;
                }

                Console.WriteLine($"У врача {doctorName} лечится {count} больных.");
                Console.ReadKey();
            }
        }
    }
}