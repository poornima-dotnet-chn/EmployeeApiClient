using EmployeeApiClient;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace EmployeeClient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5235/api/Employees";
            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching details from the API...");
                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);
                if (employees != null && employees.Count > 0)
                {
                    Console.WriteLine("List of Employees:");
                    foreach (var emp in employees)
                    {
                        Console.WriteLine($"Employee ID: {emp.Id}, Name: {emp.Name}, Department: {emp.Department}, Mobile: {emp.MobileNo}, Email: {emp.Email}");
                    }
                }
                else
                {
                    Console.WriteLine("No employees found.");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("HTTP Request Exception: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unexpected Exception: " + e.Message);
            }
        }
    }
}