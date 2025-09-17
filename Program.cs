using System;
using System.Collections.Generic;   
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

public class Program
{
    static readonly HttpClient httpClient = new HttpClient();

    static async Task Main(string[] args)
    {
        httpClient.BaseAddress = new Uri("http://localhost:5081/api/Student/\r\n");
        await GetAllStudents();

        await GetPassedStudents();

        await GetAverageGrade();

        await GetStudentByID(0);

        await GetStudentByID(1);

        Student S = new Student();
        S.Name = "Soso";
        S.Age = 22;
        S.Grade = 85;

        
        await AddStudent(S);

        await DeleteStudent(1);

        Student S2 = new Student();
        S2.Name="Updated Name";
        S2.Id=2;
        S2.Age=30;
        S2.Grade=90;

        await UpdateStudent(2, S2);
        Console.ReadKey();
    }
    static async Task GetAllStudents()
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine("Getting all students");

            var response = await httpClient.GetAsync("All");
            if (response.IsSuccessStatusCode)
            {

                var students = await httpClient.GetFromJsonAsync<List<Student>>("All");
                if (students != null)
                {
                    foreach (var s in students)
                    {
                        Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    static async Task GetPassedStudents()
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine($"Passed Students");

            var response = await httpClient.GetAsync("Passed");
            if (response.IsSuccessStatusCode)
            {


                var student = await httpClient.GetFromJsonAsync<List<Student>>("Passed");
                if (student != null)
                {
                    foreach (var s in student)
                    {
                        Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
                    }
                }
                else
                {
                    Console.WriteLine("Students not found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    static async Task GetAverageGrade()
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine($"Average Grade of Students");
            
            var response = await httpClient.GetAsync("AverageGrade");
            if (response.IsSuccessStatusCode)
            {
                var averageGrade = await httpClient.GetFromJsonAsync<double>("AverageGrade");
                Console.WriteLine($"Average Grade: {averageGrade}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    static async Task GetStudentByID(int id)
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine($"Getting student with ID: {id}");
            var response = await httpClient.GetAsync($"{id}");

            if (response.IsSuccessStatusCode)
            {
                // Deserialize success response
                var student = await response.Content.ReadFromJsonAsync<Student>();
                Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}");
            }
            else
            {
                // Read error message from response
                var errorMessage = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Server responded with {response.StatusCode}: {errorMessage}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    static async Task AddStudent(Student newStudent)
    {
        try
        {
            Console.WriteLine("\n_____________________________");
            Console.WriteLine("\nAdding a new student...\n");

            var response = await httpClient.PostAsJsonAsync("", newStudent);

            if (response.IsSuccessStatusCode)
            {
                var addedStudent = await response.Content.ReadFromJsonAsync<Student>();
                Console.WriteLine($"Added Student - ID: {addedStudent.Id}, Name: {addedStudent.Name}, Age: {addedStudent.Age}, Grade: {addedStudent.Grade}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                Console.WriteLine("Bad Request: Invalid student data.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
    static async Task DeleteStudent(int ID)
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine($"Deleting student with ID: {ID}");


            var response = await httpClient.DeleteAsync($"{ID}");


            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Student with ID: {ID} deleted successfully.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                Console.WriteLine($"Bad Request: Not Accepted ID {ID}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Not Found: Student with ID {ID} does not exist.");
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");

        }
    }
    static async Task UpdateStudent(int ID, Student updatedStudent)
    {
        try
        {
            Console.WriteLine("\n--------------------------------------------");
            Console.WriteLine($"Updating student with ID: {ID}");
            var response = await httpClient.PutAsJsonAsync($"{ID}", updatedStudent);
            if (response.IsSuccessStatusCode)
            {
                var student = await response.Content.ReadFromJsonAsync<Student>();
                Console.WriteLine($"Updated Student - ID: {student.Id}, Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                Console.WriteLine("Bad Request: Invalid student data.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Not Found: Student with ID {ID} does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public int Grade { get; set; }
    }
}